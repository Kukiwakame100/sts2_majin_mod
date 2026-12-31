using BaseLib.Utils;
using Majin.MajinCode.Cards;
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
        ChantTracker.IsNextStep(ChantStep.Attack, Owner.Creature);

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(ChantEnums.Chant)];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(14, ValueProp.Move),
        new EnergyVar(2)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        var progressBefore = ChantTracker.GetProgressCount(this);
        await CommonActions.CardAttack(this, play).Execute(choiceContext);

        if (ChantTracker.GetProgressCount(this) > progressBefore)
            await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
    }

    protected override void OnUpgrade() {
        DynamicVars.Damage.UpgradeValueBy(4);
    }
}