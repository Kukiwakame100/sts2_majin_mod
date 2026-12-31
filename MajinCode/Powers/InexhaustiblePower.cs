using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Majin.MajinCode.Powers;

public class InexhaustiblePower() : MajinPower {
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player) {
        if (player.Creature != Owner ||
            Owner.CurrentHp > Owner.MaxHp * 0.5m)
            return Task.CompletedTask;

        return PowerCmd.Apply<RegenPower>(
            choiceContext, Owner, Amount, Owner, null);
    }
}