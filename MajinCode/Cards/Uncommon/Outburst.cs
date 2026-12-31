using Majin.MajinCode.Cards;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Uncommon;

public class Outburst() : MajinCard(1, CardType.Attack,
    CardRarity.Uncommon, TargetType.AnyEnemy) {
    protected override bool ShouldGlowGoldInternal =>
        Owner.Creature.CurrentHp <= Owner.Creature.MaxHp * 0.5m;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(10, ValueProp.Move)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        var attacksTwice =
            Owner.Creature.CurrentHp <= Owner.Creature.MaxHp * 0.5m;
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        if (attacksTwice)
            await CommonActions.CardAttack(this, play).Execute(choiceContext);
    }

    protected override void OnUpgrade() {
        DynamicVars.Damage.UpgradeValueBy(3);
    }
}