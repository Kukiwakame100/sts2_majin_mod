using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Powers;

public class DownToEarthPower() : MajinPower {
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player) {
        if (player.Creature != Owner)
            return;

        await KarmaPower.Gain(choiceContext, Owner, 1m, null);
        await CreatureCmd.GainBlock(
            Owner, Amount, ValueProp.Unpowered, null, false);
    }
}
