using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Common;

public class DemonicRoar() : ChantCard(1, CardType.Attack,
    CardRarity.Basic, TargetType.RandomEnemy) {
    public override IReadOnlyList<ChantStep> ChantSequence =>
        [ChantStep.Attack, ChantStep.Block, ChantStep.Attack];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(14, ValueProp.Move),
        new DynamicVar("Chant", 10)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await EnterChant(choiceContext);
    }

    protected override async Task OnChant(PlayerChoiceContext choiceContext) {
        var combatState = Owner.Creature.CombatState
            ?? throw new InvalidOperationException("DemonicRoar chant activated outside combat.");
        var enemies = combatState.HittableEnemies;
        if (enemies is null || enemies.Count == 0)
            return;
        var target = combatState.RunState.Rng.CombatTargets.NextItem(enemies)
            ?? throw new InvalidOperationException("No target was selected for DemonicRoar.");

        var attack = new AttackCommand(14m)
            .FromCard(this, null)
            .Targeting(target)
            .WithHitCount(1);
        await attack.Execute(choiceContext);
    }

    protected override void OnUpgrade() {
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}