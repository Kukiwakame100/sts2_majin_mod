using MegaCrit.Sts2.Core.Entities.Powers;

namespace Majin.MajinCode.Powers;

public class MonopolyPower() : MajinPower {
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;
}
