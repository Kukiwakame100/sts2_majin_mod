using HarmonyLib;
using Majin.MajinCode.Cards.Ancient;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;
using MajinCharacter = Majin.MajinCode.Character.Majin;

namespace Majin.MajinCode.Relics;

[HarmonyPatch(typeof(DustyTome), nameof(DustyTome.SetupForPlayer))]
internal static class DustyTomeAncientCardPatch {
    [HarmonyPrefix]
    private static bool Prefix(DustyTome __instance, Player player) {
        if (player.Character is not MajinCharacter)
            return true;

        __instance.AncientCard = ModelDb.Card<Lakshmi>().Id;
        return false;
    }
}

[HarmonyPatch(typeof(DustyTome), nameof(DustyTome.AfterObtained))]
internal static class DustyTomeAfterObtainedPatch {
    [HarmonyPrefix]
    private static void Prefix(DustyTome __instance) {
        if (__instance.Owner.Character is MajinCharacter)
            __instance.SetupForPlayer(__instance.Owner);
    }
}

[HarmonyPatch(typeof(AncientEventModel), "RelicOption", typeof(RelicModel), typeof(string))]
internal static class DustyTomeAncientEventOptionPatch {
    [HarmonyPrefix]
    private static void Prefix(AncientEventModel __instance, RelicModel relic) {
        if (__instance.Owner is { Character: MajinCharacter } player && relic is DustyTome dustyTome)
            dustyTome.SetupForPlayer(player);
    }
}
