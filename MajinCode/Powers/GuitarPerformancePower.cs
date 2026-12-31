using Majin.MajinCode.Cards;
using Majin.MajinCode.Cards.Rare;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Majin.MajinCode.Powers;

public class GuitarPerformancePower() : MajinPower {
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    protected override bool IsVisibleInternal => false;

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        if (play.Player.Creature != Owner ||
            play.Card is not ChantCard cardSource)
            return;

        var guitars = PileType.Discard.GetPile(play.Player).Cards
            .OfType<GuitarPerformance>()
            .ToArray();

        if (guitars.Length > 0)
            await CardPileCmd.Add(
                guitars, PileType.Hand, CardPilePosition.Top, cardSource, false);
    }
}
