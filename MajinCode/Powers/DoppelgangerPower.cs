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
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace Majin.MajinCode.Powers;

public class DoppelgangerPower() : MajinPower {
    private CardModel? _cardSource;
    private bool _isUpgraded;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task AfterApplied(Creature? applier, CardModel? cardSource) {
        _cardSource = cardSource;
        _isUpgraded = cardSource?.CurrentUpgradeLevel > 0;
        return Task.CompletedTask;
    }

    public override async Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player) {
        if (player.Creature != Owner)
            return;

        await CardPileCmd.Draw(choiceContext, Amount, player);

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
            card is MajinCard majinCard &&
            card.EnergyCost.Canonical == 0 &&
            !majinCard.IsXCostCard && 
            card.Type is not CardType.Status and not CardType.Curse);
        var replacement = CardFactory.GetForCombat(
            player, zeroCostCards, 1, combatState.RunState.Rng.CombatTargets).Single();

        if (_isUpgraded && replacement.IsUpgradable)
            CardCmd.Upgrade(replacement, CardPreviewStyle.HorizontalLayout);

        replacement.InvokeEnergyCostChanged();
        var result = await CardCmd.Transform(
            original,
            replacement,
            CardPreviewStyle.None);
        CardModel transformedCard = result.Value.cardAdded;
        await CardPileCmd.Add(
            transformedCard,
            PileType.Hand,
            CardPilePosition.Bottom,
            null,
            false
        );
    }
}
