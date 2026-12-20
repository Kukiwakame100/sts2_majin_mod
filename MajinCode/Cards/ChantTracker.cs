using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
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
    private static readonly IReadOnlyList<ChantStep> InitialSequence =
        [ChantStep.Attack, ChantStep.Block, ChantStep.Attack];

    public static IReadOnlyList<ChantEntry> ActiveEntries => Active;
    public static event Action? Changed;
    public static IReadOnlyList<ChantStep> DisplayedSequence =>
        Active.Count > 0 ? Active[0].Card.ChantSequence : InitialSequence;
    public static int DisplayedProgress =>
        Active.Count > 0 ? Active[0].Progress : 0;
    public static bool HasActiveChant => Active.Count > 0;

    public static void Register(ChantCard card) {
        if (!Active.Any(entry => ReferenceEquals(entry.Card, card))) {
            Active.Add(new ChantEntry(card));
        }
        Changed?.Invoke();
    }

    public static async Task Progress(ChantStep step, PlayerChoiceContext choiceContext) {
        foreach (var entry in Active.ToArray()) {
            if (entry.Progress >= entry.Card.ChantSequence.Count)
                continue;

            if (entry.Card.ChantSequence[entry.Progress] != step)
                continue;

            entry.Progress++;
            Changed?.Invoke();
            if (entry.Progress == entry.Card.ChantSequence.Count) {
                Active.Remove(entry);
                Changed?.Invoke();
                await entry.Card.ActivateChant(choiceContext);
            }
        }
    }

    public static void Clear() {
        if (Active.Count == 0)
            return;
        Active.Clear();
        Changed?.Invoke();
    }

    public static bool IsAnyActive => Active.Count > 0;
}
