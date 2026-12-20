using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using Godot;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace Majin.MajinCode.Cards;

public sealed class ChantEntry {
    public ChantEntry(ChantCard card) {
        Card = card;
        Progress = 0;
    }

    public ChantCard Card { get; }
    public int Progress { get; set; }
}

public static class ChantTracker {
    private const double ActivationDelaySeconds = 0.5;
    private static SpireField<Creature, ChantEntry> Active = new (() => null);
    private static SpireField<Creature, ChantEntry> Pending = new (() => null);
    private static readonly IReadOnlyList<ChantStep> EmptySequence = [];

    public const int MaximumSequenceLength = 5;
    public static event Action? Changed;

    public static IReadOnlyList<ChantStep> DisplayedSequence(Creature creature) =>
        Active[creature]?.Card.ChantSequence ?? EmptySequence;

    public static int DisplayedProgress(Creature creature) =>
        Active[creature]?.Progress ?? 0;
    public static bool HasActiveChant(Creature creature) => Active[creature] is not null;

    public static void Register(ChantCard card, Player player) {
        Active[player.Creature] ??= new ChantEntry(card);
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
        Changed?.Invoke();
        if (entry.Progress == entry.Card.ChantSequence.Count) {
            Active[creature] = null;
            Pending[creature] = entry;
            Changed?.Invoke();
        }

        return Task.CompletedTask;
    }

    public static async Task ActivatePending(PlayerChoiceContext choiceContext, Creature creature) {
        var entry = Pending[creature];
        if (entry is null)
            return;

        Pending[creature] = null;

        var room = NCombatRoom.Instance;
        if (room is not null && room.IsInsideTree()) {
            await room.ToSignal(
                room.GetTree().CreateTimer(ActivationDelaySeconds),
                SceneTreeTimer.SignalName.Timeout);
        }

        await entry.Card.ActivateChant(choiceContext);
    }

    public static void Clear() {
        Active = new (() => null);
        Pending = new (() => null);
        Changed?.Invoke();
    }

}
