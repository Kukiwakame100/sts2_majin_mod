using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Majin.MajinCode.Cards.Uncommon;

public class SpreadOfMemes() : MajinCard(0,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.None) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<MagicPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Magic", 0)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        var handCount = PileType.Hand.GetPile(Owner).Cards.Count;
        await PowerCmd.Apply<MagicPower>(
            choiceContext, Owner.Creature, handCount,
            Owner.Creature, this);
    }

    protected override void OnUpgrade() {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}