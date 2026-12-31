using BaseLib.Utils;
using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Common;


public class MiracleEvasion() : MajinCard(1,
    CardType.Skill, CardRarity.Common,
    TargetType.None) {
    protected override bool ShouldGlowGoldInternal =>
        KarmaPower.GetAmount(Owner.Creature) > 0m;

    protected override bool ShouldGlowRedInternal =>
        !ShouldGlowGoldInternal;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<KarmaPower>(),
        HoverTipFactory.FromPower<MagicPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(8, ValueProp.Move),
        new DynamicVar("Karma", 1),
        new DynamicVar("Magic", 4)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await CommonActions.CardBlock(this, play);
        if (KarmaPower.GetAmount(Owner.Creature) > 0) {
            await KarmaPower.Consume(choiceContext, Owner.Creature, 1, this);
            await CommonActions.ApplySelf<MagicPower>(
                choiceContext, this, DynamicVars["Magic"].IntValue);    
        }
    }

    protected override void OnUpgrade() {
        DynamicVars.Block.UpgradeValueBy(3);
    }
}