using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.HoverTips;

namespace Majin.MajinCode.Cards.Rare;

public class GentlemanRefinement() : MajinCard(0,
    CardType.Skill, CardRarity.Rare,
    TargetType.None) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<KarmaPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new EnergyVar(2),
        new DynamicVar("Karma", 1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
        await KarmaPower.Gain(
            choiceContext, Owner.Creature, DynamicVars["Karma"].BaseValue, this);
    }

    protected override void OnUpgrade() {
        AddKeyword(CardKeyword.Retain);
    }
}