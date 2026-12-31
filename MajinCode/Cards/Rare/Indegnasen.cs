using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Rare;

public class Indegnasen() : ChantCard(3, CardType.Attack,
    CardRarity.Rare, TargetType.RandomEnemy) {
    public override IReadOnlyList<ChantStep> ChantSequence =>
        [ChantStep.Attack, ChantStep.Block, ChantStep.Attack, ChantStep.Block, ChantStep.Attack];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(42, ValueProp.Move),
        new DynamicVar("Chant", 42)
    ];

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
        var target = enemies.MinBy(enemy => enemy.CurrentHp);

        var attack = new AttackCommand(
                GetSnapshottedValue("Damage", DynamicVars.Damage.BaseValue))
            .FromCard(this, null)
            .Unpowered()
            .Targeting(target)
            .WithHitFx("vfx/vfx_attack_blunt", null, "blunt_attack.mp3")
            .WithHitCount(1);
        await attack.Execute(choiceContext);
    }

    protected override void OnUpgrade() {
        DynamicVars.Damage.UpgradeValueBy(10m);
    }
}