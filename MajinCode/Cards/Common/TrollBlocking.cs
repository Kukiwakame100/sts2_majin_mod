using BaseLib.Utils;
using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Common;


public class TrollBlocking() : MajinCard(1,
    CardType.Skill, CardRarity.Common,
    TargetType.None) {
    protected override bool ShouldGlowGoldInternal =>
        ChantTracker.IsNextStep(ChantStep.Block, Owner.Creature);

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(ChantEnums.Chant)];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(6, ValueProp.Move)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        var progressBefore = ChantTracker.GetProgressCount(this);
        await CommonActions.CardBlock(this, play);
        if (ChantTracker.GetProgressCount(this) > progressBefore) {
            await CommonActions.CardBlock(this, play);
        }
    }

    protected override void OnUpgrade() {
        DynamicVars.Block.UpgradeValueBy(2);
    }
}