using BaseLib.Utils;
using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Majin.MajinCode.Cards.Uncommon;

public class Premonition() : MajinCard(0, CardType.Skill,
    CardRarity.Uncommon, TargetType.None) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(ChantEnums.Chant)];

    protected override IEnumerable<DynamicVar> CanonicalVars => [];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        var card = await CommonActions.SelectSingleCard(
            this,
            LocString.KeyPathToLocString("cards/MAJIN-PREMONITION.selection"),
            choiceContext,
            PileType.Draw,
            candidate => candidate is ChantCard);

        if (card is not null)
            await CardPileCmd.Add(
                card, PileType.Hand, CardPilePosition.Top, this, false);
    }

    protected override void OnUpgrade() {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}