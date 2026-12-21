using BaseLib.Utils;
using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Uncommon;

public class Daisangen() : MajinCard(1, CardType.Attack,
    CardRarity.Uncommon, TargetType.AnyEnemy) {
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(3, ValueProp.Move),
        new BlockVar(3, ValueProp.Move),
        //new DynamicVar("Magic", 3),
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        await CommonActions.CardBlock(this, play);
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        //await CommonActions.ApplySelf<MagicPower>(choiceContext, this, DynamicVars["Magic"].IntValue);
    }

    protected override void OnUpgrade() {
        EnergyCost.UpgradeBy(-1);
    }
}