using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;
using Majin.MajinCode;

namespace Majin.MajinCode.Powers;

public class FalseEyePower() : MajinPower {
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task BeforeSideTurnEndEarly(
        PlayerChoiceContext choiceContext,
        CombatSide side,
        IEnumerable<Creature> creatures) {
        if (!creatures.Contains(Owner))
            return;

        var regen = Owner.GetPower<RegenPower>();
        if (regen is null || regen.Amount <= 0m)
            return;

        var missingHp = Owner.MaxHp - Owner.CurrentHp;
        if (missingHp <= 0)
            return;

        var healed = Math.Min((int)regen.Amount, missingHp);
        var enemies = Owner.CombatState?.HittableEnemies;
        if (enemies is null)
            return;

        foreach (var enemy in enemies)
            await CreatureCmd.Damage(
                choiceContext, enemy, healed * Amount, ValueProp.Unpowered, Owner);
        CombatUi.RefreshHealthBars();
    }
}
