using System.Collections.Generic;
using System.Linq;
using MegaCrit.Sts2.Core.Entities.Cards;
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
    private static readonly List<ChantEntry> Active = [];

    public static IReadOnlyList<ChantEntry> ActiveEntries => Active;

    public static void Register(ChantCard card) {
        if (!Active.Any(entry => ReferenceEquals(entry.Card, card)))
            Active.Add(new ChantEntry(card));
    }

    public static void Progress(ChantStep step, PlayerChoiceContext choiceContext) {
        foreach (var entry in Active.ToArray()) {
            if (entry.Progress >= entry.Card.ChantSequence.Count)
                continue;

            if (entry.Card.ChantSequence[entry.Progress] != step) {
                entry.Progress = 0;
                continue;
            }

            entry.Progress++;
            if (entry.Progress == entry.Card.ChantSequence.Count) {
                Active.Remove(entry);
                _ = entry.Card.ActivateChant(choiceContext);
            }
        }
    }

    public static void Clear() => Active.Clear();

    public static bool IsAnyActive => Active.Count > 0;
}
