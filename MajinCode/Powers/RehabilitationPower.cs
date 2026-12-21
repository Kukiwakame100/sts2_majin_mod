using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Majin.MajinCode.Powers;


public class RehabilitationPower() : MajinPower {
    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override async Task AfterPlayerTurnStart(PlayerChoiceContext choiceContext, Player player) {
        if (player.Creature != Owner || Amount <= 0m)
            return;
        if (KarmaPower.GetAmount(Owner) > 0) {
            await KarmaPower.Consume(choiceContext, Owner, 1, null);
            await PowerCmd.Apply<RegenPower>(
                choiceContext, Owner, Amount, Owner, null);
        }
    }
}