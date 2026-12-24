using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Majin.MajinCode.Powers;

public class DigitalTattooPower() : MajinPower {
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player) {
        if (player.Creature != Owner ||
            KarmaPower.GetAmount(Owner) < 2m ||
            Amount <= 0m)
            return;

        var amount = (int)Amount;
        await PlayerCmd.GainEnergy(amount, player);
        await CardPileCmd.Draw(choiceContext, amount, player);
    }
}
