using BaseLib.Utils;
using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands.Builders;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Common;


public class Harsk() : ChantCard(1, CardType.Skill,
    CardRarity.Common, TargetType.None) {
    public override IReadOnlyList<ChantStep> ChantSequence =>
        [ChantStep.Block, ChantStep.Attack, ChantStep.Block];
    protected override IEnumerable<DynamicVar> CanonicalVars =>
    [new BlockVar(13, ValueProp.Move),
        new DynamicVar("Chant", 13)];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await EnterChant(choiceContext);
    }

    protected override async Task OnChant(PlayerChoiceContext choiceContext) {
        await CommonActions.CardBlock(this, null);
    }

    protected override void OnUpgrade() {
        DynamicVars.Damage.UpgradeValueBy(2m);
    }
}