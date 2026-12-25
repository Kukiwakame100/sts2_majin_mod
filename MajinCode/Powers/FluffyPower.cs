using Majin.MajinCode.Cards.Common;
using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace Majin.MajinCode.Powers;

public class FluffyPower() : MajinPower {
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromCard<TerryNail>()];

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Single;

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        if (play.Player.Creature != Owner ||
            play.Card is TerryNail ||
            !ZeroCostCardPlayCounter.WasPlayedAtZeroCost(play))
            return;

        var combatState = Owner.CombatState ??
            throw new InvalidOperationException("FluffyPower can only trigger during combat.");
        var card = combatState.CreateCard<TerryNail>(play.Player);
        await CardPileCmd.AddGeneratedCardsToCombat(
            [card], PileType.Hand, play.Player);
    }
}
