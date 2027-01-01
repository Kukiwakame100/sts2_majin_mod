using BaseLib.Utils;
using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Uncommon;

public class Premonition() : MajinCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.None) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(ChantEnums.Chant)];

    protected override bool ShouldGlowGoldInternal =>
        ChantTracker.IsNextStep(ChantStep.Block, Owner.Creature);

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(4, ValueProp.Move),
        new EnergyVar(1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        var progressBefore = ChantTracker.GetProgressCount(this);
        await CommonActions.CardBlock(this, play);

        if (ChantTracker.GetProgressCount(this) == progressBefore)
            return;

        var discardPile = PileType.Discard.GetPile(Owner);
        var selectionCount = Math.Min(
            1, discardPile.Cards.Count);
        if (selectionCount == 0)
            return;

        var cards = (await CommonActions.SelectCards(
            this,
            LocString.KeyPathToLocString("cards/MAJIN-PREMONITION.selection"),
            choiceContext,
            PileType.Discard,
            selectionCount)).ToArray();

        if (cards.Length > 0)
            await CardPileCmd.Add(
                cards, PileType.Hand, CardPilePosition.Top, this, false);
    }

    protected override void OnUpgrade() {
        DynamicVars.Block.UpgradeValueBy(3);
    }
}