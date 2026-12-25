using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Majin.MajinCode.Cards.Uncommon;

public class StayingBed() : MajinCard(0, CardType.Skill,
    CardRarity.Uncommon, TargetType.Self) {
    protected override bool HasEnergyCostX => true;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<MagicPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Magic", 5)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        var energyX = Math.Max(
            ResolveEnergyXValue(),
            Math.Max(EnergyCost.CapturedXValue,
                Math.Max(play.Resources.EnergySpent, play.Resources.EnergyValue)));
        var magic = DynamicVars["Magic"].IntValue * energyX;
        if (magic <= 0)
            return;

        await PowerCmd.Apply<MagicPower>(
            choiceContext, Owner.Creature, magic, Owner.Creature, this);
    }

    protected override void OnUpgrade() {
        DynamicVars["Magic"].UpgradeValueBy(3);
    }
}
