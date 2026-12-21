using BaseLib.Utils;
using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Common;


public class Shutout() : MajinCard(2, CardType.Skill,
    CardRarity.Common, TargetType.None) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<KarmaPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(16, ValueProp.Move),
        new DynamicVar("Karma", 1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await CommonActions.CardBlock(this, play);
        await KarmaPower.Gain(choiceContext, Owner.Creature, DynamicVars["Karma"].IntValue, this);
    }

    protected override void OnUpgrade() {
        DynamicVars.Block.UpgradeValueBy(4);   
    }
}