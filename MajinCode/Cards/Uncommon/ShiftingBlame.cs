using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Majin.MajinCode.Cards.Uncommon;

public class ShiftingBlame() : MajinCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.AnyEnemy) {
    protected override bool ShouldGlowGoldInternal =>
        KarmaPower.GetAmount(Owner.Creature) > 0m;

    protected override bool ShouldGlowRedInternal =>
        !ShouldGlowGoldInternal;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<KarmaPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Karma", 1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        if (play.Target == null) return;
        //await KarmaPower.Gain(choiceContext, Owner.Creature, DynamicVars["Karma"].IntValue, this);
        var karma = KarmaPower.GetAmount(Owner.Creature);
        await KarmaPower.Consume(choiceContext, Owner.Creature, karma, this);
        await KarmaPower.Gain(choiceContext, play.Target, karma * 2, this);
    }

    protected override void OnUpgrade() {
        //DynamicVars["Karma"].UpgradeValueBy(1);
        EnergyCost.UpgradeBy(-1);
    }
}