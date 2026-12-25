using BaseLib.Utils;
using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Uncommon;

public class OrganisationHand() : MajinCard(2,
    CardType.Attack, CardRarity.Uncommon, TargetType.AnyEnemy) {
    protected override bool ShouldGlowGoldInternal =>
        KarmaPower.GetAmount(Owner.Creature) >= 1m;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<KarmaPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(14, ValueProp.Move),
        new DynamicVar("Karma", 1),
        new EnergyVar(2)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await CommonActions.CardAttack(this, play).Execute(choiceContext);

        if (KarmaPower.GetAmount(Owner.Creature) < DynamicVars["Karma"].IntValue)
            return;

        await KarmaPower.Consume(
            choiceContext, Owner.Creature, DynamicVars["Karma"].IntValue, this);
        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
    }

    protected override void OnUpgrade() {
        DynamicVars.Damage.UpgradeValueBy(4);
    }
}