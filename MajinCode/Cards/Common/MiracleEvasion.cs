using BaseLib.Utils;
using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Common;


public class MiracleEvasion() : MajinCard(1,
    CardType.Skill, CardRarity.Common,
    TargetType.None) {
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(8, ValueProp.Move),
        new DynamicVar("Magic", 3)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await CommonActions.CardBlock(this, play);
        await CommonActions.ApplySelf<MagicPower>(
            choiceContext, this, DynamicVars["Magic"].IntValue);
    }

    protected override void OnUpgrade() {
        DynamicVars.Block.UpgradeValueBy(3);
    }
}