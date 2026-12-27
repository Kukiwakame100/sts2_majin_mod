using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace Majin.MajinCode.Powers;

public class LakshmiPower() : MajinPower {
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public Task OnKarmaGained(PlayerChoiceContext choiceContext) {
        if (Owner.Player is not { } player)
            return Task.CompletedTask;

        var eligibleCards = PileType.Hand.GetPile(player).Cards
            .Where(card => card.EnergyCost.Canonical != 0 &&
                           (card is not MajinCard majinCard ||
                            !majinCard.IsXCostCard))
            .ToArray();
        if (eligibleCards.Length == 0)
            return Task.CompletedTask;

        var card = Owner.CombatState?.RunState.Rng.Shuffle.NextItem(eligibleCards);
        if (card is null)
            return Task.CompletedTask;

        card.EnergyCost.SetThisTurn(0);
        return Task.CompletedTask;
    }
}
