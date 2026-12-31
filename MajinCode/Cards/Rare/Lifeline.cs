using Majin.MajinCode.Cards;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Rare;

public class Lifeline() : MajinCard(2, CardType.Attack,
    CardRarity.Rare, TargetType.AnyEnemy) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<VulnerablePower>(),
        HoverTipFactory.FromPower<WeakPower>(),
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(18, ValueProp.Move),
        new DynamicVar("Vulnerable", 2),
        new DynamicVar("Weak", 2),
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        if (Owner.Creature.CurrentHp > Owner.Creature.MaxHp * 0.5m ||
            play.Target is not { } target)
            return;
        await CommonActions.Apply<VulnerablePower>(
            choiceContext, target, this, DynamicVars["Vulnerable"].IntValue);
        await CommonActions.Apply<WeakPower>(
            choiceContext, target, this, DynamicVars["Weak"].IntValue);

    }

    protected override void OnUpgrade() {
        DynamicVars.Damage.UpgradeValueBy(2);
        DynamicVars["Vulnerable"].UpgradeValueBy(1);
        DynamicVars["Weak"].UpgradeValueBy(1);
    }
}