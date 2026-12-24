using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Powers;

public class MasochismPower() : MajinPower {
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature receiver,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource) {
        if (receiver != Owner ||
            result.UnblockedDamage <= result.OverkillDamage)
            return Task.CompletedTask;

        return PowerCmd.Apply<MagicPower>(
            choiceContext, Owner, Amount, Owner, cardSource);
    }
}
