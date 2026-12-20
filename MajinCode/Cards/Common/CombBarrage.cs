using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Majin.MajinCode.Cards.Common;


public class CombBarrage() : ChantCard(1, CardType.Attack,
    CardRarity.Common, TargetType.Self) {
    public override IReadOnlyList<ChantStep> ChantSequence =>
        [ChantStep.Attack, ChantStep.Attack, ChantStep.Block];
    protected override IEnumerable<DynamicVar> CanonicalVars => [];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await EnterChant(choiceContext);
    }

    protected override Task OnChant(PlayerChoiceContext choiceContext) =>
        Task.CompletedTask;

    protected override void OnUpgrade() {

    }
}