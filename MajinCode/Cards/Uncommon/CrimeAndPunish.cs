using BaseLib.Utils;
using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Uncommon;

public class CrimeAndPunish() : MajinCard(0, CardType.Attack,
    CardRarity.Uncommon, TargetType.AnyEnemy) {
    private bool _damageBonusApplied;

    protected override bool ShouldGlowGoldInternal =>
        KarmaPower.GetAmount(Owner.Creature) > 0m;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<KarmaPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(2, ValueProp.Move),
        new DynamicVar("Offset", 3)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        var bonusDamage =
            DynamicVars["Offset"].BaseValue * KarmaPower.GetAmount(Owner.Creature);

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
        if (owner is null || CombatState is null)
            return;

        DynamicVars.Damage.PreviewValue +=
            DynamicVars["Offset"].BaseValue * KarmaPower.GetAmount(owner.Creature);
    }

    protected override void OnUpgrade() {
        DynamicVars["Offset"].UpgradeValueBy(1);
    }
}
