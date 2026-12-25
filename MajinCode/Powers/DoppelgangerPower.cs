using BaseLib.Utils;
using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Factories;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.Models;

namespace Majin.MajinCode.Powers;

public class DoppelgangerPower() : MajinPower {
    private CardModel? _cardSource;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override Task AfterApplied(Creature? applier, CardModel? cardSource) {
        _cardSource = cardSource;
        return Task.CompletedTask;
    }

    public override async Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player) {
        if (player.Creature != Owner)
            return;

        await CardPileCmd.Draw(choiceContext, 1, player);

        var combatState = Owner.CombatState;
        if (combatState is null)
            return;

        if (!PileType.Hand.GetPile(player).Cards.Any(card => card.IsTransformable))
            return;

        var cardSource = _cardSource ?? throw new InvalidOperationException(
            "DoppelgangerPower requires its source card to select a hand card.");
        var original = await CommonActions.SelectSingleCard(
            cardSource,
            LocString.KeyPathToLocString("cards/MAJIN-DOPPELGANGER.selection"),
            choiceContext,
            PileType.Hand,
            card => card.IsTransformable);
        if (original is null)
            return;

        var zeroCostCards = ModelDb.AllCards.Where(card =>
            card is MajinCard &&
            card.EnergyCost.Canonical == 0 &&
            card.Type is not CardType.Status and not CardType.Curse);
        var replacement = CardFactory.GetForCombat(
            player, zeroCostCards, 1, combatState.RunState.Rng.CombatTargets).Single();
        await CardCmd.Transform(original, replacement);
    }
}
