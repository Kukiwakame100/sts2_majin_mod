using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace Majin.MajinCode.Cards.Uncommon;

public class Anthem() : ChantCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.None) {
    public override IReadOnlyList<ChantStep> ChantSequence =>
        [ChantStep.Block, ChantStep.Block, ChantStep.Attack];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(3),
        new DynamicVar("Chant", 14)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await EnterChant(choiceContext);
    }

    protected override async Task OnChant(PlayerChoiceContext choiceContext) {
        var drawnCards = await CardPileCmd.Draw(
            choiceContext, DynamicVars.Cards.IntValue, Owner);
        CardCmd.Upgrade(drawnCards, CardPreviewStyle.HorizontalLayout);
    }

    protected override void OnUpgrade() {
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}