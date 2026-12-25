using Majin.MajinCode.Cards;
using Majin.MajinCode.Cards.Rare;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Majin.MajinCode.Powers;

public class ParadichlorobenzenePower() : MajinPower {
    private int _chantCardsPlayed;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override bool IsVisibleInternal => false;

    public override Task AfterApplied(Creature? applier, CardModel? cardSource) {
        if (Owner.CombatState is { } combatState && Owner.Player is { } player)
            _chantCardsPlayed = ChantCardPlayCounter.GetCount(combatState, player);
        return Task.CompletedTask;
    }

    public override Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        if (play.Player.Creature != Owner || play.Card is not ChantCard)
            return Task.CompletedTask;

        _chantCardsPlayed++;
        foreach (var card in PileType.Hand.GetPile(play.Player).Cards
                     .OfType<Paradichlorobenzene>())
            card.InvokeEnergyCostChanged();
        return Task.CompletedTask;
    }

    public override bool TryModifyEnergyCostInCombat(
        CardModel card,
        decimal energyCost,
        out decimal modifiedCost) {
        if (card.Owner.Creature == Owner && card is Paradichlorobenzene) {
            modifiedCost = Math.Max(0m, energyCost - _chantCardsPlayed * 2);
            return true;
        }

        modifiedCost = energyCost;
        return false;
    }
}
