using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Character;

public class RoutinePower() : MajinPower {
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromKeyword(ChantEnums.Chant),
        HoverTipFactory.Static(StaticHoverTip.Block)
    ];

    public override PowerType Type =>
        PowerType.Buff;

    public override PowerStackType StackType =>
        PowerStackType.Counter;

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay play) {
        if (play.Player.Creature != Owner || play.Card is not ChantCard)
            return Task.CompletedTask;

        return CreatureCmd.GainBlock(
            Owner, Amount, ValueProp.Unpowered, null, false);
    }
}