using Majin.MajinCode.Cards;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;

namespace Majin.MajinCode.Cards.Rare;

public class Doppelganger() : MajinCard(1, CardType.Skill,
    CardRarity.Rare, TargetType.None) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.Static(StaticHoverTip.Block)
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(7, MegaCrit.Sts2.Core.ValueProps.ValueProp.Move)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await CommonActions.CardBlock(this, play);

        var combatState = Owner.Creature.CombatState;
        if (combatState is null)
            return;

        var original = await CommonActions.SelectSingleCard(
            this,
            LocString.KeyPathToLocString("cards/MAJIN-DOPPELGANGER.selection"),
            choiceContext,
            PileType.Hand,
            card => card.IsTransformable);
        if (original is null)
            return;

        var zeroCostCards = ModelDb.AllCards.Where(card =>
            card is MajinCard &&
            card.EnergyCost.Canonical == 0 &&
            card.Type is not CardType.Status and not CardType.Curse);
        var replacement = CardFactory.GetForCombat(
            Owner, zeroCostCards, 1, combatState.RunState.Rng.CombatTargets).Single();
        await CardCmd.Transform(original, replacement);
    }

    protected override void OnUpgrade() {
        DynamicVars.Block.UpgradeValueBy(3);
    }
}