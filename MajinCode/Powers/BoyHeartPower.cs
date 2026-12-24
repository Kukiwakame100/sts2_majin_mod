using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Powers;

public class BoyHeartPower() : MajinPower {
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override decimal ModifyDamageMultiplicative(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay) {
        if (dealer != Owner || cardSource?.Owner.Creature != Owner ||
            !props.IsPoweredAttack() ||
            !ChantTracker.HasActiveChant(Owner))
            return 1m;

        return 1m + Amount / 100m;
    }
}
