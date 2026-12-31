using HarmonyLib;
using Majin.MajinCode.Cards.Common;
using Majin.MajinCode.Cards.Rare;
using Majin.MajinCode.Cards.Uncommon;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Majin.MajinCode.Cards;

[HarmonyPatch(typeof(CardModel), nameof(CardModel.UpdateDynamicVarPreview))]
internal static class CardDynamicVarPreviewPatch {
    [HarmonyPrefix]
    private static void Prefix(CardModel __instance, out decimal __state) {
        __state = 0m;
        switch (__instance) {
            case BubbleHead bubbleHead:
                __state = bubbleHead.GetDamageBonusPreview();
                if (__state != 0m)
                    bubbleHead.DynamicVars.Damage.BaseValue += __state;
                break;
            case CrimeAndPunish crimeAndPunish:
                __state = crimeAndPunish.GetDamageBonusPreview();
                if (__state != 0m)
                    crimeAndPunish.DynamicVars.Damage.BaseValue += __state;
                break;
            case HammerOfFury hammerOfFury:
                __state = hammerOfFury.GetDamageBonusPreview();
                if (__state != 0m)
                    hammerOfFury.DynamicVars.Damage.BaseValue += __state;
                break;
            case Shangrila shangrila:
                __state = shangrila.GetBlockBonusPreview();
                if (__state != 0m)
                    shangrila.DynamicVars.Block.BaseValue += __state;
                break;
        }
    }

    [HarmonyPatch(typeof(DamageVar), nameof(DamageVar.UpdateCardPreview))]
    internal static class ActionScaledDamagePreviewPatch {
        [HarmonyPrefix]
        private static void Prefix(CardModel card, ref bool runGlobalHooks) {
            if (card.CombatState is null)
                return;

            if (card is BubbleHead || card is CrimeAndPunish ||
                card is HammerOfFury)
                runGlobalHooks = true;
        }
    }

    [HarmonyPatch(typeof(BlockVar), nameof(BlockVar.UpdateCardPreview))]
    internal static class ActionScaledBlockPreviewPatch {
        [HarmonyPrefix]
        private static void Prefix(CardModel card, ref bool runGlobalHooks) {
            if (card.CombatState is not null && card is Shangrila)
                runGlobalHooks = true;
        }
    }

    [HarmonyPostfix]
    private static void Postfix(CardModel __instance) {
        if (__instance is ChantCard chantCard)
            chantCard.ApplyValueSnapshotToCardText();

        ApplySupremeCommanderMagicBonusPreview(__instance);
    }

    [HarmonyFinalizer]
    private static Exception? Finalizer(
        CardModel __instance, decimal __state, Exception? __exception) {
        if (__state != 0m) {
            switch (__instance) {
                case BubbleHead bubbleHead: {
                    var variable = bubbleHead.DynamicVars.Damage;
                    var previewValue = variable.PreviewValue;
                    variable.BaseValue -= __state;
                    if (__exception is null)
                        variable.PreviewValue = previewValue;
                    break;
                }
                case CrimeAndPunish crimeAndPunish: {
                    var variable = crimeAndPunish.DynamicVars.Damage;
                    var previewValue = variable.PreviewValue;
                    variable.BaseValue -= __state;
                    if (__exception is null)
                        variable.PreviewValue = previewValue;
                    break;
                }
                case HammerOfFury hammerOfFury: {
                    var variable = hammerOfFury.DynamicVars.Damage;
                    var previewValue = variable.PreviewValue;
                    variable.BaseValue -= __state;
                    if (__exception is null)
                        variable.PreviewValue = previewValue;
                    break;
                }
                case Shangrila shangrila: {
                    var variable = shangrila.DynamicVars.Block;
                    var previewValue = variable.PreviewValue;
                    variable.BaseValue -= __state;
                    if (__exception is null)
                        variable.PreviewValue = previewValue;
                    break;
                }
            }
        }

        return __exception;
    }

    private static void ApplySupremeCommanderMagicBonusPreview(CardModel card) {
        if (card.IsCanonical || card.CombatState is null ||
            card.Owner?.Creature.GetPower<SupremeCommanderPower>() is not { } power ||
            !card.DynamicVars.TryGetValue("Magic", out var magicVar))
            return;

        magicVar.PreviewValue += power.Amount;
    }
}
