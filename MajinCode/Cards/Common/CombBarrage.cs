using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Common;


public class CombBarrage() : ChantCard(1, CardType.Attack,
    CardRarity.Common, TargetType.RandomEnemy) {
    public override IReadOnlyList<ChantStep> ChantSequence =>
        [ChantStep.Attack, ChantStep.Attack, ChantStep.Block];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [new DamageVar(8, ValueProp.Move),
        new DynamicVar("Chant", 9)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await EnterChant(choiceContext);
    }

    protected override async Task OnChant(PlayerChoiceContext choiceContext) {
        var combatState = Owner.Creature.CombatState;
        var enemies = combatState.HittableEnemies;
        if (enemies is null || enemies.Count == 0)
            return;
        for (int i = 0; i < 2; i++) {
            var target = combatState.RunState.Rng.CombatTargets.NextItem(enemies);
            var attack = new AttackCommand(
                GetSnapshottedValue("Damage", DynamicVars.Damage.BaseValue))
                .FromCard(this, null)
                .Unpowered()
                .Targeting(target)
                .WithHitCount(1);
            await attack.Execute(choiceContext);
        }
    }

    protected override void OnUpgrade() {
        DynamicVars.Damage.UpgradeValueBy(2m);
    }
}