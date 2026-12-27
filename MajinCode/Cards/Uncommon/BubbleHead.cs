using BaseLib.Utils;
using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Uncommon;

public class BubbleHead() : MajinCard(1, CardType.Attack,
    CardRarity.Uncommon, TargetType.AnyEnemy) {
    private bool _damageBonusApplied;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(6, ValueProp.Move),
        new DynamicVar("Offset", 2)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        var combatState = Owner.Creature.CombatState ??
            throw new InvalidOperationException("BubbleHead can only be played during combat.");
        var zeroCostCardCount = ZeroCostCardPlayCounter.GetCount(
            combatState, Owner);
        var bonusDamage = DynamicVars["Offset"].BaseValue * zeroCostCardCount;

        _damageBonusApplied = true;
        try {
            if (bonusDamage > 0m)
                DynamicVars.Damage.UpgradeValueBy(bonusDamage);

            await CommonActions.CardAttack(this, play).Execute(choiceContext);
        }
        finally {
            if (bonusDamage > 0m)
                DynamicVars.Damage.UpgradeValueBy(-bonusDamage);
            _damageBonusApplied = false;
        }
    }

    internal void ApplyDamageBonusPreview() {
        if (IsCanonical || _damageBonusApplied)
            return;

        var owner = Owner;
        if (owner is null)
            return;

        var combatState = CombatState;
        if (combatState is null)
            return;

        var zeroCostCardCount = ZeroCostCardPlayCounter.GetCount(
            combatState, owner);
        DynamicVars.Damage.PreviewValue +=
            DynamicVars["Offset"].BaseValue * zeroCostCardCount;
    }

    protected override void OnUpgrade() {
        DynamicVars["Offset"].UpgradeValueBy(1);
    }
}