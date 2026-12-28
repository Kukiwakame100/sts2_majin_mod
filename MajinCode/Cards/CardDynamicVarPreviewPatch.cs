using HarmonyLib;
using Majin.MajinCode.Cards.Rare;
using Majin.MajinCode.Cards.Uncommon;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Models;

namespace Majin.MajinCode.Cards;

[HarmonyPatch(typeof(CardModel), nameof(CardModel.UpdateDynamicVarPreview))]
internal static class CardDynamicVarPreviewPatch {
    [HarmonyPostfix]
    private static void Postfix(CardModel __instance) {
        if (__instance is ChantCard chantCard)
            chantCard.ApplyValueSnapshotToCardText();
        else if (__instance is BubbleHead bubbleHead)
            bubbleHead.ApplyDamageBonusPreview();
        else if (__instance is CrimeAndPunish crimeAndPunish)
            crimeAndPunish.ApplyDamageBonusPreview();

        ApplySupremeCommanderMagicBonusPreview(__instance);
    }

    private static void ApplySupremeCommanderMagicBonusPreview(CardModel card) {
        if (card.IsCanonical || card.CombatState is null ||
            card.Owner?.Creature.GetPower<SupremeCommanderPower>() is not { } power ||
            !card.DynamicVars.TryGetValue("Magic", out var magicVar))
            return;

        magicVar.PreviewValue += power.Amount;
    }
}
