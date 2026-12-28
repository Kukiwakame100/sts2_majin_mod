using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Uncommon;

public class Telecommunication() : ChantCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.None) {
    public override IReadOnlyList<ChantStep> ChantSequence =>
        [ChantStep.Attack, ChantStep.Block, ChantStep.Block];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(10, ValueProp.Move),
        new EnergyVar(2),
        new DynamicVar("Chant", 11)
    ];

    protected override Task OnPlay(PlayerChoiceContext choiceContext, CardPlay play) =>
        EnterChant(choiceContext);

    protected override async Task OnChant(PlayerChoiceContext choiceContext) {
        await ApplySnapshottedBlock("Block");
        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
    }

    protected override void OnUpgrade() {
        DynamicVars.Block.UpgradeValueBy(4);
        //DynamicVars.Energy.UpgradeValueBy(1);
    }
}