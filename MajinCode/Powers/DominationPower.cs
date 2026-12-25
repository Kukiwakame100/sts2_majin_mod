using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;

namespace Majin.MajinCode.Powers;

public class DominationPower() : MajinPower {
    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public static async Task<bool> TryPreventKarmaLoss(
        PlayerChoiceContext choiceContext,
        Creature creature) {
        var power = creature.GetPower<DominationPower>();
        if (power is null || power.Amount <= 0m)
            return false;

        await PowerCmd.ModifyAmount(
            choiceContext, power, -1m, creature, null, true);
        return true;
    }
}
