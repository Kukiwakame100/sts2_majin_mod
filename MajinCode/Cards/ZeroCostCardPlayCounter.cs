using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using HarmonyLib;
using Majin.MajinCode.Cards.Common;
using Majin.MajinCode.Cards.Uncommon;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Hooks;
using MegaCrit.Sts2.Core.Models;

namespace Majin.MajinCode.Cards;

public static class ZeroCostCardPlayCounter {
    private sealed class CombatCounts {
        public Dictionary<Player, int> Counts { get; } = [];
    }

    private static readonly ConditionalWeakTable<ICombatState, CombatCounts> CountsByCombat = new();

    public static int GetCount(ICombatState combatState, Player player) {
        return CountsByCombat.TryGetValue(combatState, out var counts) &&
               counts.Counts.TryGetValue(player, out var count)
            ? count
            : 0;
    }

    public static bool WasPlayedAtZeroCost(CardPlay play) =>
        play.Resources.EnergyValue == 0m;

    internal static void Reset(ICombatState combatState) {
        CountsByCombat.Remove(combatState);
    }

    internal static void RecordCardPlay(ICombatState combatState, CardPlay play) {
        if (!WasPlayedAtZeroCost(play))
            return;

        var counts = CountsByCombat.GetValue(combatState, _ => new CombatCounts());
        counts.Counts.TryGetValue(play.Player, out var count);
        counts.Counts[play.Player] = count + 1;
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCardPlayed))]
internal static class ZeroCostCardPlayCounterPatch {
    [HarmonyPostfix]
    private static void Postfix(CombatState combatState, CardPlay cardPlay) {
        var wasPlayedAtZeroCost =
            ZeroCostCardPlayCounter.WasPlayedAtZeroCost(cardPlay);
        ZeroCostCardPlayCounter.RecordCardPlay(combatState, cardPlay);

        foreach (var card in PileType.Hand.GetPile(cardPlay.Player).Cards) {
            if (card is HammerOfFury || card is Shangrila ||
                (wasPlayedAtZeroCost && card is BubbleHead))
                card.UpdateDynamicVarPreview(
                    CardPreviewMode.Normal, null, card.DynamicVars);
        }
    }
}

[HarmonyPatch(typeof(Hook), nameof(Hook.AfterCombatEnd))]
internal static class ZeroCostCardPlayCounterCombatEndPatch {
    [HarmonyPostfix]
    private static void Postfix(CombatState? combatState, ref Task __result) {
        if (combatState is null)
            return;

        __result = ResetAfterCombatEnd(__result, combatState);
    }

    private static async Task ResetAfterCombatEnd(
        Task combatEndTask, ICombatState combatState) {
        try {
            await combatEndTask;
        }
        finally {
            ZeroCostCardPlayCounter.Reset(combatState);
        }
    }
}
