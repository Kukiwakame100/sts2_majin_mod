using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Powers;

public class DownToEarthPower() : MajinPower {
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public async Task OnKarmaGained(PlayerChoiceContext choiceContext) {
        await CreatureCmd.GainBlock(
            Owner, Amount, ValueProp.Unpowered, null, false);
    }
}
