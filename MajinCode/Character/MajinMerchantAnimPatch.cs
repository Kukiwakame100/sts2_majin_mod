using HarmonyLib;
using MegaCrit.Sts2.Core.Models;

namespace Majin.MajinCode.Character;

[HarmonyPatch(typeof(CharacterModel), "get_MerchantAnimPath")]
internal static class MajinMerchantAnimPathPatch {
    [HarmonyPostfix]
    private static void Postfix(CharacterModel __instance, ref string __result) {
        if (__instance is Majin)
            __result = $"{MainFile.ResPath}/scenes/merchant/characters/majin_merchant.tscn";
    }
}
