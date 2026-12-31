using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using Majin.MajinCode.Powers;

namespace Majin.MajinCode.Cards;

public sealed class ChantEntry {
    public ChantEntry(ChantCard card, decimal reservedMagic,
        Dictionary<string, decimal> valueSnapshot,
        IReadOnlyList<ChantStep> sequence,
        int additionalFinalCommandsRemoved) {
        Card = card;
        ReservedMagic = reservedMagic;
        ValueSnapshot = valueSnapshot;
        Sequence = sequence;
        AdditionalFinalCommandsRemoved = additionalFinalCommandsRemoved;
        Progress = 0;
        ActivationCount = 1;
    }

    public ChantCard Card { get; }
    public decimal ReservedMagic { get; }
    public IReadOnlyDictionary<string, decimal> ValueSnapshot { get; }
    public IReadOnlyList<ChantStep> Sequence { get; set; }
    public int AdditionalFinalCommandsRemoved { get; }
    public int Progress { get; set; }
    public int ActivationCount { get; set; }
    public InTopFormPower? InTopFormPowerToRemove { get; set; }
}

public static class ChantTracker {
    private const double ActivationDelaySeconds = 0.5;
    private static SpireField<Creature, ChantEntry> Active = new (() => null);
    private static SpireField<Creature, ChantEntry> Pending = new (() => null);
    private static SpireField<Creature, ChantEntry> Executing = new (() => null);
    private static readonly Dictionary<ChantCard, ChantEntry> EntriesByCard =
        new(ReferenceEqualityComparer.Instance);
    private static readonly Dictionary<CardModel, int> ProgressCountsBySource =
        new(ReferenceEqualityComparer.Instance);
    private static readonly IReadOnlyList<ChantStep> EmptySequence = [];

    public const int MaximumSequenceLength = 5;
    public static event Action? Changed;

    public static IReadOnlyList<ChantStep> DisplayedSequence(Creature creature) =>
        Active[creature]?.Sequence ?? EmptySequence;

    public static int DisplayedProgress(Creature creature) =>
        Active[creature]?.Progress ?? 0;
    public static bool HasActiveChant(Creature creature) => Active[creature] is not null;
    public static bool IsNextStep(ChantStep step, Creature creature) {
        var entry = Active[creature];
        return entry is not null &&
            entry.Progress < entry.Sequence.Count &&
            entry.Sequence[entry.Progress] == step;
    }

    public static int GetProgressCount(CardModel card) =>
        ProgressCountsBySource.TryGetValue(card, out var count) ? count : 0;

    public static decimal GetIconValue(ChantCard card) {
        var entry = FindEntry(card);
        var sequence = entry?.Sequence ?? card.ChantSequence;
        if (entry is null && card.Pile is not null) {
            var creature = card.Owner.Creature;
            var additionalFinalCommandsRemoved =
                GetOverbearingFinalCommandsRemoved(creature);
            sequence = BuildEffectiveSequence(
                card, creature, additionalFinalCommandsRemoved);
        }

        decimal value = 1m;
        foreach (var step in sequence)
            value = value * 2m + (step == ChantStep.Block ? 1m : 0m);
        return value;
    }

    public static bool TryGetReservedMagic(ChantCard card, out decimal amount) {
        var entry = FindEntry(card);
        if (entry is not null) {
            amount = entry.ReservedMagic;
            return true;
        }

        amount = 0m;
        return false;
    }

    public static decimal GetValueSnapshot(ChantCard card, string variableName,
        decimal fallback) =>
        TryGetValueSnapshot(card, variableName, out var value) ? value : fallback;

    public static bool TryGetValueSnapshot(ChantCard card, string variableName,
        out decimal value) {
        var entry = FindEntry(card);
        if (entry is not null && entry.ValueSnapshot.TryGetValue(variableName, out value))
            return true;

        value = 0m;
        return false;
    }

    public static void Register(ChantCard card, Player player, decimal reservedMagic,
        Dictionary<string, decimal> valueSnapshot) {
        var creature = player.Creature;
        if (Active[creature] is not null)
            return;

        var additionalFinalCommandsRemoved =
            GetOverbearingFinalCommandsRemoved(creature);
        var sequence = BuildEffectiveSequence(
            card, creature, additionalFinalCommandsRemoved);
        var entry = new ChantEntry(
            card, reservedMagic, valueSnapshot, sequence,
            additionalFinalCommandsRemoved);
        Active[creature] = entry;
        EntriesByCard[card] = entry;
        if (sequence.Count == 0) {
            CompleteActiveChant(creature, entry);
            return;
        }

        Changed?.Invoke();
    }

    public static void ApplyBoyHeartEffect(Creature creature) {
        UpdateActiveSequence(creature);
    }

    public static void ApplyMonopolyEffect(Creature creature) {
        UpdateActiveSequence(creature);
    }

    private static void UpdateActiveSequence(Creature creature) {
        var entry = Active[creature];
        if (entry is null)
            return;

        entry.Sequence = BuildEffectiveSequence(
            entry.Card, creature, entry.AdditionalFinalCommandsRemoved);
        ChantPile.RefreshCardText(entry.Card);
        Changed?.Invoke();
        if (entry.Progress >= entry.Sequence.Count) {
            CompleteActiveChant(creature, entry);
        }
    }

    public static Task Progress(ChantStep step, Creature creature, CardModel source) {
        var entry = Active[creature];

        if (entry is null)
            return Task.CompletedTask;

        if (entry.Progress >= entry.Sequence.Count)
            return Task.CompletedTask;

        var expectedStep = entry.Sequence[entry.Progress];
        if (expectedStep != step)
            return Task.CompletedTask;

        entry.Progress++;
        ProgressCountsBySource.TryGetValue(source, out var progressCount);
        ProgressCountsBySource[source] = progressCount + 1;
        PlayProgressSound();
        Changed?.Invoke();
        if (entry.Progress == entry.Sequence.Count) {
            CompleteActiveChant(creature, entry);
        }

        return Task.CompletedTask;
    }

    private static void PlayProgressSound() {
        var sound = FmodAudio.CreateEventInstance("event:/sfx/ui/enchant_shimmer");
        if (sound is null) {
            GD.PushError("Failed to create the chant progress sound instance.");
            return;
        }

        sound.Call("set_volume", 1.25f);
        sound.Call("start");
        sound.Call("release");
    }

    public static async Task ActivatePending(PlayerChoiceContext choiceContext, Creature creature) {
        var entry = Pending[creature];
        if (entry is null)
            return;

        Pending[creature] = null;
        Executing[creature] = entry;
        try {
            if (entry.InTopFormPowerToRemove is { } inTopFormPower &&
                ReferenceEquals(
                    creature.GetPower<InTopFormPower>(), inTopFormPower))
                await PowerCmd.Remove(inTopFormPower);

            var room = NCombatRoom.Instance;
            if (entry.Sequence.Count > 0 && room is not null && room.IsInsideTree()) {
                await room.ToSignal(
                    room.GetTree().CreateTimer(ActivationDelaySeconds),
                    SceneTreeTimer.SignalName.Timeout);
            }

            await entry.Card.ActivateChant(choiceContext, entry.ActivationCount);
            var byTheWayPower = creature.GetPower<ByTheWayPower>();
            if (byTheWayPower is not null && byTheWayPower.Amount > 0m) {
                await PowerCmd.Apply<MagicPower>(
                    choiceContext, creature, byTheWayPower.Amount,
                    creature, entry.Card);
            }

            if (creature.HasPower<MonopolyPower>())
                await CardCmd.AutoPlay(choiceContext, entry.Card, null, default);
        }
        finally {
            Executing[creature] = null;
            if (EntriesByCard.TryGetValue(entry.Card, out var currentEntry) &&
                ReferenceEquals(currentEntry, entry))
                EntriesByCard.Remove(entry.Card);
            Changed?.Invoke();
        }
    }

    public static void Clear() {
        Active = new (() => null);
        Pending = new (() => null);
        Executing = new (() => null);
        EntriesByCard.Clear();
        ProgressCountsBySource.Clear();
        Changed?.Invoke();
    }

    private static ChantEntry? FindEntry(ChantCard card) =>
        EntriesByCard.TryGetValue(card, out var entry) ? entry : null;

    private static int GetOverbearingFinalCommandsRemoved(Creature creature) =>
        creature.GetPower<OverbearingPower>() is { } power
            ? (int)power.Amount
            : 0;

    private static IReadOnlyList<ChantStep> BuildEffectiveSequence(
        ChantCard card,
        Creature creature,
        int additionalFinalCommandsRemoved = 0) {
        IReadOnlyList<ChantStep> sequence = card.ChantSequence;
        if (creature.HasPower<MonopolyPower>())
            sequence = AppendMonopolyCommands(sequence);
        var boyHeartStacks = creature.GetPower<BoyHeartPower>()?.Amount ?? 0m;
        for (var i = 0m; i < boyHeartStacks && sequence.Count >= 3; i++)
            sequence = RemoveFinalCommand(sequence);
        for (var i = 0; i < additionalFinalCommandsRemoved; i++)
            sequence = RemoveFinalCommand(sequence, minimumLength: 0);

        return sequence;
    }

    private static IReadOnlyList<ChantStep> RemoveFinalCommand(
        IReadOnlyList<ChantStep> sequence,
        int minimumLength = 2) {
        if (sequence.Count <= minimumLength)
            return sequence;

        var shortened = new ChantStep[sequence.Count - 1];
        for (var i = 0; i < shortened.Length; i++)
            shortened[i] = sequence[i];
        return shortened;
    }

    private static IReadOnlyList<ChantStep> AppendMonopolyCommands(
        IReadOnlyList<ChantStep> sequence) {
        var extended = new ChantStep[sequence.Count + 2];
        for (var i = 0; i < sequence.Count; i++)
            extended[i] = sequence[i];
        extended[^2] = ChantStep.Attack;
        extended[^1] = ChantStep.Block;
        return extended;
    }

    private static void CompleteActiveChant(Creature creature, ChantEntry entry) {
        var inTopFormPower = creature.GetPower<InTopFormPower>();
        if (inTopFormPower is not null) {
            entry.ActivationCount++;
            entry.InTopFormPowerToRemove = inTopFormPower;
        }

        Active[creature] = null;
        Pending[creature] = entry;
        Changed?.Invoke();
        SfxCmd.Play("event:/sfx/buff", 1f);
    }
}
