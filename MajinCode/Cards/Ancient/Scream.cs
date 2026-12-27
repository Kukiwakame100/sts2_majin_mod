using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Ancient;

public class Scream() : ChantCard(0, CardType.Attack,
    CardRarity.Ancient, TargetType.AllEnemies) {
    public override IReadOnlyList<ChantStep> ChantSequence =>
        [ChantStep.Attack, ChantStep.Block, ChantStep.Attack];

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(ChantEnums.Chant)];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(21, ValueProp.Move),
        new DynamicVar("Chant", 10)
    ];

    protected override Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) =>
        EnterChant(choiceContext);

    protected override async Task OnChant(PlayerChoiceContext choiceContext) {
        var combatState = Owner.Creature.CombatState;
        if (combatState is null)
            return;

        var enemies = combatState.HittableEnemies;
        if (enemies is null || enemies.Count == 0)
            return;

        foreach (var enemy in enemies.ToArray()) {
            var attack = new AttackCommand(
                    GetSnapshottedValue("Damage", DynamicVars.Damage.BaseValue))
                .FromCard(this, null)
                .Unpowered()
                .Targeting(enemy)
                .WithHitCount(1);
            await attack.Execute(choiceContext);
        }
    }
    
    protected override void OnUpgrade() {
        DynamicVars.Damage.UpgradeValueBy(5m);
    }
}
