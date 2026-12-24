using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Majin.MajinCode.Powers;

public class OverbearingPower() : MajinPower {
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override bool TryModifyEnergyCostInCombat(
        CardModel card,
        decimal energyCost,
        out decimal modifiedCost) {
        if (card.Owner.Creature == Owner && card is ChantCard) {
            modifiedCost = 0m;
            return true;
        }

        modifiedCost = energyCost;
        return false;
    }

    public override Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        return play.Player.Creature == Owner && play.Card is ChantCard
            ? PowerCmd.Remove(this)
            : Task.CompletedTask;
    }
}
