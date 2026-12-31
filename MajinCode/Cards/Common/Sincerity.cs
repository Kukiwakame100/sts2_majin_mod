using BaseLib.Utils;
using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Majin.MajinCode.Cards.Common;

public class Sincerity() : MajinCard(0, CardType.Skill,
    CardRarity.Common, TargetType.None) {
    protected override bool ShouldGlowGoldInternal =>
        KarmaPower.GetAmount(Owner.Creature) >= 1m;

    protected override bool ShouldGlowRedInternal =>
        !ShouldGlowGoldInternal;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<KarmaPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new EnergyVar(2)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust,
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        var karma = KarmaPower.GetAmount(Owner.Creature);
        if (karma > 0m) {
            await KarmaPower.Consume(choiceContext, Owner.Creature, karma, this);
            await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
        }
    }

    protected override void OnUpgrade() {
        DynamicVars.Energy.UpgradeValueBy(1);
    }
}