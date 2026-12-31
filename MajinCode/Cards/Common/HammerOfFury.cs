using BaseLib.Utils;
using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Common;


public class HammerOfFury() : MajinCard(2, CardType.Attack,
    CardRarity.Common, TargetType.AnyEnemy) {
    private bool _damageBonusApplied;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(14, ValueProp.Move)
    ];
    

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        var bonusDamage = GetHandCardCount();
        _damageBonusApplied = true;
        try {
            if (bonusDamage > 0)
                DynamicVars.Damage.UpgradeValueBy(bonusDamage);

            await CommonActions.CardAttack(this, play).Execute(choiceContext);
        }
        finally {
            if (bonusDamage > 0)
                DynamicVars.Damage.UpgradeValueBy(-bonusDamage);
            _damageBonusApplied = false;
        }
    }

    internal decimal GetDamageBonusPreview() {
        if (IsCanonical || _damageBonusApplied || Owner is null || CombatState is null)
            return 0m;

        return GetHandCardCount();
    }

    private int GetHandCardCount() =>
        PileType.Hand.GetPile(Owner).Cards.Count(card => !ReferenceEquals(card, this));

    protected override void OnUpgrade() {
        DynamicVars.Damage.UpgradeValueBy(4m);
    }
}