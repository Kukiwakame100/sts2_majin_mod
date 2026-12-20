using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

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
    private const int ActivationDelayMilliseconds = 500;
    private static SpireField<Creature, ChantEntry> Active = new (() => null);
    private static readonly IReadOnlyList<ChantStep> EmptySequence = [];

    public const int MaximumSequenceLength = 5;
    public static event Action? Changed;

    public static IReadOnlyList<ChantStep> DisplayedSequence(Creature creature) =>
        Active[creature]?.Card.ChantSequence ?? EmptySequence;

    public static int DisplayedProgress(Creature creature) =>
        Active[creature]?.Progress ?? 0;
    public static bool HasActiveChant => Active is not null;

    public static void Register(ChantCard card, Player player) {
        Active[player.Creature] ??= new ChantEntry(card);
        Changed?.Invoke();
    }

    public static async Task Progress(ChantStep step, PlayerChoiceContext choiceContext, Creature creature) {
        var entry = Active[creature];
        
        if (entry is null || entry.Progress >= entry.Card.ChantSequence.Count)
            return;

        if (entry.Card.ChantSequence[entry.Progress] != step)
            return;

        entry.Progress++;
        Changed?.Invoke();
        if (entry.Progress == entry.Card.ChantSequence.Count) {
            Active[creature] = null;
            Changed?.Invoke();
            await Task.Delay(ActivationDelayMilliseconds);
            await entry.Card.ActivateChant(choiceContext);
        }
    }

    public static void Clear() {
        Active = new (() => null);
        Changed?.Invoke();
    }

    public static bool IsActive(Creature creature) => Active[creature] is not null;
}
