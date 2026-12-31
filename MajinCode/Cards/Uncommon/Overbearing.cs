using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Uncommon;

public class Overbearing() : MajinCard(2, CardType.Attack,
    CardRarity.Uncommon, TargetType.AnyEnemy) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<OverbearingPower>(),
        HoverTipFactory.FromKeyword(ChantEnums.Chant)
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(12, ValueProp.Move),
        new DynamicVar("Commands", 1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        await PowerCmd.Apply<OverbearingPower>(
            choiceContext, Owner.Creature, DynamicVars["Commands"].IntValue,
            Owner.Creature, this);
        OverbearingPower.RefreshChantCardPreviews(Owner);
    }

    protected override void OnUpgrade() {
        DynamicVars.Damage.UpgradeValueBy(1);
        DynamicVars["Commands"].UpgradeValueBy(1);
    }
}