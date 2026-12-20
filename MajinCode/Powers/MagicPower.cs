using System;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Powers;

public class MagicPower : MajinPower {
    private CardPlay? _triggeredCardPlay;
    private decimal _triggeredAmount;
    private TriggerType _triggerType;

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override decimal ModifyDamageAdditive(Creature? target, decimal amount,
        ValueProp props, Creature? dealer, CardModel? cardSource, CardPlay? cardPlay) {
        if (dealer != Owner || target == Owner)
            return 0m;

        return ApplyToCardPlay(cardPlay, cardSource, TriggerType.Damage);
    }

    public override decimal ModifyBlockAdditive(Creature target, decimal amount,
        ValueProp props, CardModel? cardSource, CardPlay? cardPlay) {
        if (target != Owner)
            return 0m;

        return ApplyToCardPlay(cardPlay, cardSource, TriggerType.Block);
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext, CardPlay play) {
        if (!ReferenceEquals(_triggeredCardPlay, play))
            return;

        var amountToConsume = Math.Min(_triggeredAmount, Amount);
        _triggeredCardPlay = null;
        _triggeredAmount = 0m;
        _triggerType = TriggerType.None;

        if (amountToConsume > 0m)
            await PowerCmd.ModifyAmount(choiceContext, this, -amountToConsume, Owner, null, true);
    }

    private decimal ApplyToCardPlay(CardPlay? cardPlay, CardModel? cardSource,
        TriggerType triggerType) {
        if (Amount <= 0m || cardSource?.Owner.Creature != Owner)
            return 0m;

        if (cardPlay is null)
            return Amount;

        if (_triggeredCardPlay is null) {
            _triggeredCardPlay = cardPlay;
            _triggeredAmount = Amount;
            _triggerType = triggerType;
        }

        if (!ReferenceEquals(_triggeredCardPlay, cardPlay) || _triggerType != triggerType)
            return 0m;

        return _triggeredAmount;
    }

    private enum TriggerType {
        None,
        Damage,
        Block
    }
}
