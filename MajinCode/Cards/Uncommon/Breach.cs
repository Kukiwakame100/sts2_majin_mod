using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Uncommon;

public class Breach() : ChantCard(2, CardType.Attack,
    CardRarity.Uncommon, TargetType.RandomEnemy) {
    public override IReadOnlyList<ChantStep> ChantSequence =>
        [ChantStep.Block, ChantStep.Attack, ChantStep.Attack];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(16, ValueProp.Move),
        new BlockVar(12, ValueProp.Move),
        new DynamicVar("Chant", 12)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await EnterChant(choiceContext);
    }

    protected override async Task OnChant(PlayerChoiceContext choiceContext) {
        var enemies = Owner.Creature.CombatState?.HittableEnemies;
        if (enemies is { Count: > 0 }) {
            var target = enemies.MinBy(enemy => enemy.CurrentHp);
            if (target is not null) {
                var attack = new AttackCommand(
                        GetSnapshottedValue("Damage", DynamicVars.Damage.BaseValue))
                    .FromCard(this, null)
                    .Unpowered()
                    .Targeting(target)
                    .WithHitCount(1);
                await attack.Execute(choiceContext);
            }
        }

        await ApplySnapshottedBlock("Block");
    }

    protected override void OnUpgrade() {
        DynamicVars.Damage.UpgradeValueBy(3);
        DynamicVars.Block.UpgradeValueBy(3);
    }
}