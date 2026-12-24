using Majin.MajinCode.Cards;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Rare;

public class Lifeline() : MajinCard(2, CardType.Attack,
    CardRarity.Rare, TargetType.AnyEnemy) {
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(18, ValueProp.Move)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        var bonusDamage =
            Owner.Creature.CurrentHp * 100 <= Owner.Creature.MaxHp * 30
                ? DynamicVars.Damage.BaseValue
                : 0m;
        if (bonusDamage > 0m)
            DynamicVars.Damage.UpgradeValueBy(bonusDamage);

        try {
            await CommonActions.CardAttack(this, play).Execute(choiceContext);
        }
        finally {
            if (bonusDamage > 0m)
                DynamicVars.Damage.UpgradeValueBy(-bonusDamage);
        }
    }

    protected override void OnUpgrade() {
        DynamicVars.Damage.UpgradeValueBy(5);
    }
}