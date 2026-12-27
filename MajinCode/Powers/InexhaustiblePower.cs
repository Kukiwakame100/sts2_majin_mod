using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Majin.MajinCode.Powers;

public class InexhaustiblePower() : MajinPower {
    private int _zeroCostCardPlays;

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        if (play.Player.Creature != Owner ||
            !ZeroCostCardPlayCounter.WasPlayedAtZeroCost(play))
            return;

        _zeroCostCardPlays++;
        if (_zeroCostCardPlays < 6)
            return;

        _zeroCostCardPlays = 0;
        await PowerCmd.Apply<RegenPower>(
            choiceContext, Owner, Amount, Owner, null);
    }


}