using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Uncommon;

public class ScissorMantis() : ChantCard(0,
    CardType.Attack, CardRarity.Uncommon,
    TargetType.AllEnemies) {
    public override IReadOnlyList<ChantStep> ChantSequence =>
        [ChantStep.Attack, ChantStep.Block, ChantStep.Attack, ChantStep.Block];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(4, ValueProp.Move),
        new DynamicVar("Chant", 21)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await EnterChant(choiceContext);
    }

    protected override async Task OnChant(PlayerChoiceContext choiceContext) {
        var combatState = Owner.Creature.CombatState;
        if (combatState is null)
            return;

        var attack = new AttackCommand(
                GetSnapshottedValue("Damage", DynamicVars.Damage.BaseValue))
            .FromCard(this, null)
            .Unpowered()
            .TargetingAllOpponents(combatState)
            .WithHitCount(3);
        await attack.Execute(choiceContext);
    }

    protected override void OnUpgrade() {
        DynamicVars.Damage.UpgradeValueBy(1);
    }
}