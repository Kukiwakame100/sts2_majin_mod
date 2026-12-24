using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Majin.MajinCode.Powers;

public class HighTensionPower() : MajinPower {
    private bool _triggeredThisTurn;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player) {
        if (player.Creature == Owner)
            _triggeredThisTurn = false;
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        if (_triggeredThisTurn ||
            play.Player.Creature != Owner ||
            play.Card is not ChantCard)
            return;

        _triggeredThisTurn = true;
        var cards = PileType.Hand.GetPile(play.Player).Cards
            .OfType<ChantCard>()
            .ToArray();

        foreach (var card in cards)
            await CardPileCmd.Add(
                card, PileType.Discard, CardPilePosition.Bottom, play.Card, true);

        if (cards.Length > 0)
            await CardPileCmd.Draw(choiceContext, cards.Length, play.Player);
    }
}
