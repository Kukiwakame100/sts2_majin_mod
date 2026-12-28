using BaseLib.Abstracts;
using Majin.MajinCode.Cards.Ancient;
using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Common;

public class DemonicRoar() : ChantCard(1, CardType.Attack,
    CardRarity.Basic, TargetType.RandomEnemy), ITranscendenceCard {
    public override IReadOnlyList<ChantStep> ChantSequence =>
        [ChantStep.Attack, ChantStep.Block, ChantStep.Attack];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
        [new DamageVar(17, ValueProp.Move),
        new DynamicVar("Chant", 10)];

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
            .WithHitCount(1);
        await attack.Execute(choiceContext);
    }

    public CardModel GetTranscendenceTransformedCard() =>
        ModelDb.Card<Scream>();

    protected override void OnUpgrade() {
        DynamicVars.Damage.UpgradeValueBy(3m);
    }
}