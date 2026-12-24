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

    internal async Task OnChantPlayed(
        PlayerChoiceContext choiceContext,
        Player player,
        ChantCard cardSource) {
        if (player.Creature != Owner)
            return;

        var guitars = PileType.Discard.GetPile(player).Cards
            .OfType<GuitarPerformance>()
            .ToArray();

        foreach (var guitar in guitars)
            await CardPileCmd.Add(
                guitar, PileType.Hand, CardPilePosition.Top, cardSource, true);
    }
}
