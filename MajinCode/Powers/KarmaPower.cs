using System;
using System.Threading.Tasks;
using Majin.MajinCode.Cards.Uncommon;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Entities.Cards;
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

    public static async Task Gain(PlayerChoiceContext choiceContext, Creature creature,
        decimal amount, CardModel? cardSource) {
        if (amount <= 0m)
            return;

        var amountBefore = GetAmount(creature);
        await PowerCmd.Apply<KarmaPower>(
            choiceContext, creature, amount, creature, cardSource);

        if (GetAmount(creature) <= amountBefore)
            return;

        var collateralDamage = creature.GetPower<CollateralDamagePower>();
        if (collateralDamage is not null)
            await collateralDamage.OnKarmaGained(choiceContext);

        var downToEarth = creature.GetPower<DownToEarthPower>();
        if (downToEarth is not null)
            await downToEarth.OnKarmaGained(choiceContext);

        var lakshmi = creature.GetPower<LakshmiPower>();
        if (lakshmi is not null)
            await lakshmi.OnKarmaGained(choiceContext);
    }

    public static decimal GetAmount(Creature creature) =>
        creature.GetPower<KarmaPower>()?.Amount ?? 0m;

    public override Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource) {
        if (power is not KarmaPower || Owner.Player is not { } player)
            return Task.CompletedTask;

        foreach (var card in PileType.Hand.GetPile(player).Cards) {
            if (card is CrimeAndPunish)
                card.UpdateDynamicVarPreview(
                    CardPreviewMode.Normal, null, card.DynamicVars);
        }

        return Task.CompletedTask;
    }

    public static Task Consume(PlayerChoiceContext choiceContext, Creature creature,
        decimal amount, CardModel? cardSource) {
        var power = creature.GetPower<KarmaPower>();
        if (power is null || amount <= 0m || power.Amount <= 0m)
            return Task.CompletedTask;

        var amountToConsume = Math.Min(amount, power.Amount);
        return PowerCmd.ModifyAmount(
            choiceContext, power, -amountToConsume, creature, cardSource, true);
    }

    public override async Task BeforeSideTurnEnd(PlayerChoiceContext choiceContext, CombatSide side,
        IEnumerable<Creature> creatures) {
        if (!creatures.Contains(Owner) || Amount <= 0m)
            return;

        if (Owner.HasPower<DominationPower>())
            return;

        await CreatureCmd.Damage(
            choiceContext, Owner, Amount, ValueProp.Unblockable, Owner);
    }
}
