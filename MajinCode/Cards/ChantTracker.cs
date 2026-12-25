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

namespace Majin.MajinCode.Cards;

public sealed class ChantEntry {
    public ChantEntry(ChantCard card, decimal reservedMagic,
        IReadOnlyDictionary<string, decimal> valueSnapshot) {
        Card = card;
        ReservedMagic = reservedMagic;
        ValueSnapshot = new Dictionary<string, decimal>(valueSnapshot);
        Progress = 0;
        ActivationCount = 1;
    }

    public ChantCard Card { get; }
    public decimal ReservedMagic { get; }
    public IReadOnlyDictionary<string, decimal> ValueSnapshot { get; }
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
        Active[creature]?.Card.ChantSequence ?? EmptySequence;

    public static int DisplayedProgress(Creature creature) =>
        Active[creature]?.Progress ?? 0;
    public static bool HasActiveChant(Creature creature) => Active[creature] is not null;

    public static bool DoubleActiveChant(Creature creature, ChantCard card) {
        var entry = Active[creature];
        if (entry is null || entry.Card != card)
            return false;

        entry.ActivationCount = 2;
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
        IReadOnlyDictionary<string, decimal> valueSnapshot) {
        var creature = player.Creature;
        if (Active[creature] is not null)
            return;

        var entry = new ChantEntry(card, reservedMagic, valueSnapshot);
        Active[creature] = entry;
        EntriesByCard[card] = entry;
        Changed?.Invoke();
    }

    public static Task Progress(ChantStep step, Creature creature) {
        var entry = Active[creature];

        if (entry is null)
            return Task.CompletedTask;

        if (entry.Progress >= entry.Card.ChantSequence.Count)
            return Task.CompletedTask;

        var expectedStep = entry.Card.ChantSequence[entry.Progress];
        if (expectedStep != step)
            return Task.CompletedTask;

        entry.Progress++;
        SfxCmd.Play("event:/sfx/ui/enchant_shimmer", 1f);
        Changed?.Invoke();
        if (entry.Progress == entry.Card.ChantSequence.Count) {
            Active[creature] = null;
            Pending[creature] = entry;
            Changed?.Invoke();
            SfxCmd.Play("event:/sfx/buff", 1f);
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
        }
        finally {
            Executing[creature] = null;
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

}
