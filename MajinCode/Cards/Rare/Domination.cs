using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Rare;

public class Domination() : MajinCard(1, CardType.Attack,
    CardRarity.Rare, TargetType.AnyEnemy) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<KarmaPower>(),
        HoverTipFactory.FromPower<DominationPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(14, ValueProp.Move),
        new DynamicVar("Karma", 1),
        new DynamicVar("Buffer", 1),
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        await KarmaPower.Gain(
            choiceContext, Owner.Creature, DynamicVars["Karma"].IntValue, this);
        await PowerCmd.Apply<DominationPower>(
            choiceContext, Owner.Creature, DynamicVars["Buffer"].BaseValue,
            Owner.Creature, this);
    }

    protected override void OnUpgrade() {
        DynamicVars.Damage.UpgradeValueBy(3);
        //DynamicVars["Buffer"].UpgradeValueBy(1);
    }
}