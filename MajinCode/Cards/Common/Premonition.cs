using BaseLib.Utils;
using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Majin.MajinCode.Cards.Common;


public class Premonition() : MajinCard(1, CardType.Skill,
    CardRarity.Common, TargetType.None) {
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Magic", 5),
        new EnergyVar(2)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await CommonActions.ApplySelf<PremonitionPower>(choiceContext, this, DynamicVars.Energy.IntValue);
    }

    protected override void OnUpgrade() {
        DynamicVars.Energy.UpgradeValueBy(1);
    }
}