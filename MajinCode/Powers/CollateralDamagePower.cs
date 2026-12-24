using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;
using Majin.MajinCode;

namespace Majin.MajinCode.Powers;

public class CollateralDamagePower() : MajinPower {
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public async Task OnKarmaGained(PlayerChoiceContext choiceContext) {
        var combatState = Owner.CombatState;
        var enemies = combatState?.HittableEnemies;
        if (combatState is null || enemies is null || enemies.Count == 0)
            return;

        var target = combatState.RunState.Rng.CombatTargets.NextItem(enemies);
        if (target is null)
            return;

        await CreatureCmd.Damage(
            choiceContext, target, Amount, ValueProp.Unpowered, Owner);
        CombatUi.RefreshHealthBars();
    }
}
