using System;
using System.Threading.Tasks;
using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Powers;

public class MagicPower : MajinPower {
    private CardPlay? _triggeredCardPlay;
    private decimal _triggeredAmount;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.Static(StaticHoverTip.Block)];

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public static decimal GetAvailableAmount(Creature creature) {
        var amount = creature.GetPower<MagicPower>()?.Amount ?? 0m;
        return Math.Max(0m, amount);
    }

    public static decimal GetMaximumSpendAmount(Creature creature) {
        var amount = GetAvailableAmount(creature);
        return creature.HasPower<DemonisationPower>() ? Math.Min(amount, 5m) : amount;
    }

    public static decimal GetChantReservationAmount(Creature creature) =>
        GetMaximumSpendAmount(creature);

    public static Task ConsumeChantReservation(PlayerChoiceContext choiceContext, ChantCard card) {
        if (!ChantTracker.TryGetReservedMagic(card, out var reservedAmount) || reservedAmount <= 0m)
            return Task.CompletedTask;

        var power = card.Owner.Creature.GetPower<MagicPower>();
        if (power is null || power.Amount <= 0m)
            return Task.CompletedTask;

        var amountToConsume = Math.Min(reservedAmount, power.Amount);
        return PowerCmd.ModifyAmount(
            choiceContext, power, -amountToConsume, card.Owner.Creature, card, true);
    }

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount,
        ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay) {
        if (dealer != Owner || target == Owner)
            return 0m;

        return ApplyToCardPlay(cardPlay, cardSource);
    }

    public override decimal ModifyBlockAdditive(Creature target, decimal amount,
        ValueProp props, CardModel? cardSource, CardPlay? cardPlay) {
        if (target != Owner)
            return 0m;

        return ApplyToCardPlay(cardPlay, cardSource);
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay play) {
        if (!ReferenceEquals(_triggeredCardPlay, play))
            return;

        var amountToConsume = Math.Min(
            _triggeredAmount, GetMaximumSpendAmount(Owner));

        _triggeredCardPlay = null;
        _triggeredAmount = 0m;

        if (amountToConsume > 0m)
            await PowerCmd.ModifyAmount(choiceContext, this, -amountToConsume, Owner, null, true);
    }

    private decimal ApplyToCardPlay(CardPlay? cardPlay, CardModel? cardSource) {
        if (cardSource?.Owner.Creature != Owner)
            return 0m;

        if (cardSource is ChantCard chantCard &&
            ChantTracker.TryGetReservedMagic(chantCard, out var reservedMagic)) {
            var monopolyMultiplier =
                1m + (Owner.GetPower<MonopolyPower>()?.Amount ?? 0m);
            return reservedMagic * monopolyMultiplier;
        }

        var availableAmount = Math.Max(0m, Amount);
        if (availableAmount <= 0m)
            return 0m;

        if (cardPlay is null)
            return availableAmount;

        if (_triggeredCardPlay is null) {
            _triggeredCardPlay = cardPlay;
            _triggeredAmount = availableAmount;
        }

        if (!ReferenceEquals(_triggeredCardPlay, cardPlay))
            return 0m;

        return _triggeredAmount;
    }
}
