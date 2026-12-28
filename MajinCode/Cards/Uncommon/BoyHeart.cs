using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace Majin.MajinCode.Cards.Uncommon;

public class BoyHeart() : MajinCard(2, CardType.Power,
    CardRarity.Uncommon, TargetType.Self) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<BoyHeartPower>(),
        HoverTipFactory.FromKeyword(ChantEnums.Chant)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Ethereal
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await PowerCmd.Apply<BoyHeartPower>(
            choiceContext, Owner.Creature,
            1m,
            Owner.Creature, this);
        ChantTracker.ApplyBoyHeartEffect(Owner.Creature);
    }

    protected override void OnUpgrade() {
        RemoveKeyword(CardKeyword.Ethereal);
    }
}