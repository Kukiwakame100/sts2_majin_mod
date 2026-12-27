using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Majin.MajinCode.Powers;

public class ByTheWayPower() : MajinPower {
    private bool _chantedThisTurn;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player) {
        if (player.Creature == Owner)
            _chantedThisTurn = false;
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        if (_chantedThisTurn ||
            play.Player.Creature != Owner ||
            play.Card is not ChantCard)
            return;

        _chantedThisTurn = true;
        await PlayerCmd.GainEnergy(
            (int)Amount,
            play.Player);
    }
}
