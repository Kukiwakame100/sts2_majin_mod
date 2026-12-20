using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;
using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Rooms;

namespace Majin.MajinCode.Powers;

public class ChantPower : MajinPower {
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.None;

    public override Task AfterBlockGained(Creature creature, decimal amount,
        ValueProp props, CardModel? cardSource) {
        if (amount <= 0 || creature != Owner)
            return Task.CompletedTask;
        return ChantTracker.Progress(ChantStep.Block, CurrentChoiceContext, Owner);
    }

    public override Task AfterDamageGiven(PlayerChoiceContext choiceContext,
        Creature? dealer, DamageResult result, ValueProp props,
        Creature target, CardModel? cardSource) {
        if (dealer != Owner)
            return Task.CompletedTask;
        return ChantTracker.Progress(ChantStep.Attack, choiceContext, Owner);
    }

    public override Task AfterCardPlayed(PlayerChoiceContext choiceContext,
        CardPlay play) {
        CurrentChoiceContext = choiceContext;
        return Task.CompletedTask;
    }

    public override Task AfterCombatEnd(CombatRoom room) {
        ChantTracker.Clear();
        return Task.CompletedTask;
    }

    private PlayerChoiceContext CurrentChoiceContext { get; set; } = null!;
}
