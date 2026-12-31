using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;

namespace Majin.MajinCode.Powers;

public class OverbearingPower() : MajinPower {
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task AfterApplied(Creature? applier, CardModel? cardSource) {
        if (Owner.Player is { } player)
            RefreshChantCardPreviews(player);

        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        if (play.Player.Creature != Owner || play.Card is not ChantCard)
            return;

        await PowerCmd.Remove(this);
        RefreshChantCardPreviews(play.Player);
    }

    internal static void RefreshChantCardPreviews(Player player) {
        foreach (var card in PileType.Hand.GetPile(player).Cards.OfType<ChantCard>())
            NCard.FindOnTable(card)?.UpdateVisuals(
                PileType.Hand, CardPreviewMode.Normal);
    }
}
