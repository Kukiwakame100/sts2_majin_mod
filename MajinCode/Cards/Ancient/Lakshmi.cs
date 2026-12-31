using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Majin.MajinCode.Cards.Ancient;

public class Lakshmi() : MajinCard(3, CardType.Power,
    CardRarity.Ancient, TargetType.Self) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<LakshmiPower>(),HoverTipFactory.FromPower<KarmaPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new EnergyVar(1)
    ];

    protected override Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) =>
        PowerCmd.Apply<LakshmiPower>(
            choiceContext, Owner.Creature, 1m, Owner.Creature, this);
    
    protected override void OnUpgrade()
    {
        EnergyCost.UpgradeBy(-1);
    }
}
