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
using MegaCrit.Sts2.Core.Nodes.Rooms;
using Majin.MajinCode.Powers;

namespace Majin.MajinCode.Cards;

public sealed class ChantEntry {
    public ChantEntry(ChantCard card, decimal reservedMagic,
        Dictionary<string, decimal> valueSnapshot,
        IReadOnlyList<ChantStep> sequence) {
        Card = card;
        ReservedMagic = reservedMagic;
        ValueSnapshot = valueSnapshot;
        Sequence = sequence;
        Progress = 0;
        ActivationCount = 1;
    }

    public ChantCard Card { get; }
    public decimal ReservedMagic { get; }
    public IReadOnlyDictionary<string, decimal> ValueSnapshot { get; }
    public IReadOnlyList<ChantStep> Sequence { get; set; }
    public int Progress { get; set; }
    public int ActivationCount { get; set; }
}

public static class ChantTracker {
    private const double ActivationDelaySeconds = 0.5;
    private static SpireField<Creature, ChantEntry> Active = new (() => null);
    private static SpireField<Creature, ChantEntry> Pending = new (() => null);
    private static SpireField<Creature, ChantEntry> Executing = new (() => null);
    private static readonly Dictionary<ChantCard, ChantEntry> EntriesByCard =
        new(ReferenceEqualityComparer.Instance);
    private static readonly IReadOnlyList<ChantStep> EmptySequence = [];

    public const int MaximumSequenceLength = 5;
    public static event Action? Changed;

    public static IReadOnlyList<ChantStep> DisplayedSequence(Creature creature) =>
        Active[creature]?.Sequence ?? EmptySequence;

    public static int DisplayedProgress(Creature creature) =>
        Active[creature]?.Progress ?? 0;
    public static bool HasActiveChant(Creature creature) => Active[creature] is not null;

    public static decimal GetIconValue(ChantCard card) {
        var entry = FindEntry(card);
        var sequence = entry?.Sequence ?? card.ChantSequence;
        if (entry is null && card.Pile is not null)
            sequence = BuildEffectiveSequence(card, card.Owner.Creature);

        decimal value = 1m;
        foreach (var step in sequence)
            value = value * 2m + (step == ChantStep.Block ? 1m : 0m);
        return value;
    }

    public static bool AddActiveChantActivation(Creature creature, ChantCard card) {
        var entry = Active[creature];
        if (entry is null || entry.Card != card)
            return false;

        entry.ActivationCount++;
        return true;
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

        var sequence = BuildEffectiveSequence(card, creature);
        var entry = new ChantEntry(card, reservedMagic, valueSnapshot, sequence);
        Active[creature] = entry;
        EntriesByCard[card] = entry;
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

        entry.Sequence = BuildEffectiveSequence(entry.Card, creature);
        ChantPile.RefreshCardText(entry.Card);
        Changed?.Invoke();
        if (entry.Progress >= entry.Sequence.Count) {
            CompleteActiveChant(creature, entry);
        }
    }

    public static Task Progress(ChantStep step, Creature creature) {
        var entry = Active[creature];

        if (entry is null)
            return Task.CompletedTask;

        if (entry.Progress >= entry.Sequence.Count)
            return Task.CompletedTask;

        var expectedStep = entry.Sequence[entry.Progress];
        if (expectedStep != step)
            return Task.CompletedTask;

        entry.Progress++;
        SfxCmd.Play("event:/sfx/ui/enchant_shimmer", 1f);
        Changed?.Invoke();
        if (entry.Progress == entry.Sequence.Count) {
            CompleteActiveChant(creature, entry);
        }

        return Task.CompletedTask;
    }

    public static async Task ActivatePending(PlayerChoiceContext choiceContext, Creature creature) {
        var entry = Pending[creature];
        if (entry is null)
            return;

        Pending[creature] = null;
        Executing[creature] = entry;
        try {
            var room = NCombatRoom.Instance;
            if (room is not null && room.IsInsideTree()) {
                await room.ToSignal(
                    room.GetTree().CreateTimer(ActivationDelaySeconds),
                    SceneTreeTimer.SignalName.Timeout);
            }

            await entry.Card.ActivateChant(choiceContext, entry.ActivationCount);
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
        Changed?.Invoke();
    }

    private static ChantEntry? FindEntry(ChantCard card) =>
        EntriesByCard.TryGetValue(card, out var entry) ? entry : null;

    private static IReadOnlyList<ChantStep> BuildEffectiveSequence(
        ChantCard card,
        Creature creature) {
        IReadOnlyList<ChantStep> sequence = card.ChantSequence;
        if (creature.HasPower<MonopolyPower>())
            sequence = AppendMonopolyCommands(sequence);
        var boyHeartStacks = creature.GetPower<BoyHeartPower>()?.Amount ?? 0m;
        for (var i = 0m; i < boyHeartStacks && sequence.Count >= 3; i++)
            sequence = RemoveFinalCommand(sequence);

        return sequence;
    }

    private static IReadOnlyList<ChantStep> RemoveFinalCommand(
        IReadOnlyList<ChantStep> sequence) {
        if (sequence.Count < 3)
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
        Active[creature] = null;
        Pending[creature] = entry;
        Changed?.Invoke();
        SfxCmd.Play("event:/sfx/buff", 1f);
    }
}
