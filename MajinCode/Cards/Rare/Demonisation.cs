using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Majin.MajinCode.Cards.Rare;

public class Demonisation() : MajinCard(3, CardType.Power,
    CardRarity.Rare, TargetType.Self) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<DemonisationPower>(),
        HoverTipFactory.FromPower<MagicPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Magic", 10)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await PowerCmd.Apply<DemonisationPower>(
            choiceContext, Owner.Creature, 1, Owner.Creature, this);
        await PowerCmd.Apply<MagicPower>(
            choiceContext, Owner.Creature, DynamicVars["Magic"].IntValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() {
        DynamicVars["Magic"].UpgradeValueBy(10);
    }
}