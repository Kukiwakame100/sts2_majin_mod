using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Uncommon;

public class SolitaryKitchen() : MajinCard(1,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AnyEnemy) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<RegenPower>(),
        HoverTipFactory.FromPower<KarmaPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(17, ValueProp.Move),
        new PowerVar<RegenPower>("Regen", 1m),
        new DynamicVar("Karma", 1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        await PowerCmd.Apply<RegenPower>(
            choiceContext, Owner.Creature, DynamicVars["Regen"].BaseValue,
            Owner.Creature, this);
        await KarmaPower.Gain(
            choiceContext, Owner.Creature, DynamicVars["Karma"].BaseValue, this);
    }

    protected override void OnUpgrade() {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}