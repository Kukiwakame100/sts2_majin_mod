using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Rooms;

namespace Majin.MajinCode.Powers;

public class ChantPower : MajinPower {
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(ChantEnums.Chant)];

    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.None;

    protected override bool IsVisibleInternal => false;

    public override Task AfterBlockGained(Creature creature, decimal amount,
        ValueProp props, CardModel? cardSource) {
        if (amount <= 0 || creature != Owner || cardSource is null)
            return Task.CompletedTask;
        return ChantTracker.Progress(ChantStep.Block, Owner, cardSource);
    }

    public override Task AfterDamageGiven(PlayerChoiceContext choiceContext,
        Creature? dealer, DamageResult result, ValueProp props,
        Creature target, CardModel? cardSource) {
        if (dealer != Owner || target == Owner || cardSource is null)
            return Task.CompletedTask;
        return ChantTracker.Progress(ChantStep.Attack, Owner, cardSource);
    }

    public override async Task AfterCardPlayed(PlayerChoiceContext choiceContext,
        CardPlay play) {
        await ChantTracker.ActivatePending(choiceContext, Owner);
    }

    public override Task AfterCombatEnd(CombatRoom room) {
        ChantTracker.Clear();
        return Task.CompletedTask;
    }
}
