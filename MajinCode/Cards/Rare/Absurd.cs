using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Majin.MajinCode.Cards.Rare;

public class Absurd() : MajinCard(1, CardType.Skill,
    CardRarity.Rare, TargetType.None) {
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(2)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, Owner);

        var hand = PileType.Hand.GetPile(Owner).Cards;
        if (hand.Count == 0)
            return;

        var card = Owner.RunState!.Rng.Shuffle.NextItem(hand);
        if (card is null)
            return;

        card.EnergyCost.SetThisTurn(0);
    }

    protected override void OnUpgrade() {
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}