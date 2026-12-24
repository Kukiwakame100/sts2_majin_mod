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
    protected override bool ShouldGlowGoldInternal =>
        KarmaPower.GetAmount(Owner.Creature) > 0m;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<KarmaPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(1, ValueProp.Move),
        new DynamicVar("Offset", 2)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        var bonusDamage =
            DynamicVars["Offset"].BaseValue * KarmaPower.GetAmount(Owner.Creature);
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
        DynamicVars.Damage.UpgradeValueBy(2);
        DynamicVars["Offset"].UpgradeValueBy(1);
    }
}
