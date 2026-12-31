using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.HoverTips;

namespace Majin.MajinCode.Cards.Uncommon;

public class ByTheWay() : MajinCard(1, CardType.Power,
    CardRarity.Rare, TargetType.Self) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<ByTheWayPower>(),
        HoverTipFactory.FromPower<MagicPower>(),
        HoverTipFactory.FromKeyword(ChantEnums.Chant)
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Magic", 6)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await PowerCmd.Apply<ByTheWayPower>(
            choiceContext, Owner.Creature, DynamicVars["Magic"].IntValue,
            Owner.Creature, this);
    }

    protected override void OnUpgrade() {
        DynamicVars["Magic"].UpgradeValueBy(2);
    }
}