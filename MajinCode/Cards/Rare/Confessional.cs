using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Rare;

public class Confessional() : MajinCard(1, CardType.Attack,
    CardRarity.Rare, TargetType.AnyEnemy) {
    protected override bool ShouldGlowGoldInternal =>
        KarmaPower.GetAmount(Owner.Creature) > 0m;

    protected override bool ShouldGlowRedInternal =>
        !ShouldGlowGoldInternal;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<KarmaPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(5, ValueProp.Move)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        var karma = KarmaPower.GetAmount(Owner.Creature);
        var hitCount = decimal.ToInt32(decimal.Truncate(karma));
        if (hitCount > 0 && play.Target is not null) {
            var attack = new AttackCommand(DynamicVars.Damage.IntValue)
                .FromCard(this, null)
                .Targeting(play.Target)
                .WithHitCount(hitCount);
            await attack.Execute(choiceContext);
        }

        await KarmaPower.Consume(choiceContext, Owner.Creature, karma, this);
    }

    protected override void OnUpgrade() {
        DynamicVars.Damage.UpgradeValueBy(2);
    }
}