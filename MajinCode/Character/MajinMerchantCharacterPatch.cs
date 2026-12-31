using System.Runtime.CompilerServices;
using HarmonyLib;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;

namespace Majin.MajinCode.Character;

internal static class MajinMerchantCharacterPatch {
    private static readonly ConditionalWeakTable<NMerchantCharacter, object> CustomCharacters = new();

    internal static void MarkCustomCharacter(NMerchantCharacter character) {
        CustomCharacters.GetValue(character, static _ => new object());
    }

    internal static bool IsCustomCharacter(NMerchantCharacter character) {
        return CustomCharacters.TryGetValue(character, out _);
    }
}

[HarmonyPatch(typeof(NMerchantCharacter), "_Ready")]
internal static class MajinMerchantCharacterReadyPatch {
    [HarmonyPrefix]
    private static bool Prefix(NMerchantCharacter __instance) {
        return !MajinMerchantCharacterPatch.IsCustomCharacter(__instance);
    }
}

[HarmonyPatch(typeof(NMerchantCharacter), nameof(NMerchantCharacter.PlayAnimation))]
internal static class MajinMerchantCharacterAnimationPatch {
    [HarmonyPrefix]
    private static bool Prefix(NMerchantCharacter __instance) {
        return !MajinMerchantCharacterPatch.IsCustomCharacter(__instance);
    }
}
