using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Majin.MajinCode.Cards.Rare;

public class Absurd() : MajinCard(1, CardType.Skill,
    CardRarity.Rare, TargetType.None) {
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(1),
        new EnergyVar(1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, Owner);

        var eligibleCards = PileType.Hand.GetPile(Owner).Cards
            .Where(card => card.EnergyCost.Canonical != 0 &&
                           (card is not MajinCard majinCard ||
                            !majinCard.IsXCostCard))
            .ToArray();
        if (eligibleCards.Length == 0)
            return;

        var card = Owner.RunState!.Rng.Shuffle.NextItem(eligibleCards);
        if (card is null)
            return;

        card.EnergyCost.SetThisTurn(0);
    }

    protected override void OnUpgrade() {
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}