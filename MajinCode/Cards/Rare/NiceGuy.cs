using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Majin.MajinCode.Cards.Rare;

public class NiceGuy() : ChantCard(1, CardType.Skill,
    CardRarity.Rare, TargetType.None) {
    public override IReadOnlyList<ChantStep> ChantSequence =>
        [ChantStep.Block, ChantStep.Attack];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(2),
        new EnergyVar(1),
        new DynamicVar("Chant", 6),
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await EnterChant(choiceContext);
    }

    protected override async Task OnChant(PlayerChoiceContext choiceContext) {
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, Owner);
        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
    }

    protected override void OnUpgrade() {
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}