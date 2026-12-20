using System;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using System.Collections.Generic;

namespace Majin.MajinCode.Powers;

public class KarmaPower : MajinPower {
    public override PowerType Type => PowerType.Debuff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public static Task Gain(PlayerChoiceContext choiceContext, Creature creature,
        decimal amount, CardModel? cardSource) {
        if (amount <= 0m)
            return Task.CompletedTask;

        return PowerCmd.Apply<KarmaPower>(
            choiceContext, creature, amount, creature, cardSource);
    }

    public static decimal GetAmount(Creature creature) =>
        creature.GetPower<KarmaPower>()?.Amount ?? 0m;

    public static Task Consume(PlayerChoiceContext choiceContext, Creature creature,
        decimal amount, CardModel? cardSource) {
        var power = creature.GetPower<KarmaPower>();
        if (power is null || amount <= 0m || power.Amount <= 0m)
            return Task.CompletedTask;

        var amountToConsume = Math.Min(amount, power.Amount);
        return PowerCmd.ModifyAmount(
            choiceContext, power, -amountToConsume, creature, cardSource, true);
    }

    public override Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> creatures) {
        if (!creatures.Contains(Owner) || Amount <= 0m)
            return Task.CompletedTask;

        return CreatureCmd.Damage(choiceContext, Owner, Amount, ValueProp.Unblockable, Owner);
    }
}
