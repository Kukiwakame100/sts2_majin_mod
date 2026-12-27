using Majin.MajinCode.Cards.Common;
using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace Majin.MajinCode.Powers;

public class FluffyPower() : MajinPower {
    private bool _upgraded;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromCard<TerryNail>()];

    public override PowerType Type => PowerType.Buff;

    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task AfterApplied(Creature? applier, CardModel? cardSource) {
        _upgraded |= cardSource?.CurrentUpgradeLevel > 0;
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        if (play.Player.Creature != Owner ||
            play.Card is TerryNail ||
            !ZeroCostCardPlayCounter.WasPlayedAtZeroCost(play))
            return;

        var combatState = Owner.CombatState ??
            throw new InvalidOperationException("FluffyPower can only trigger during combat.");
        var cards = new List<CardModel>();
        for (var i = 0; i < Amount; i++) {
            var card = combatState.CreateCard<TerryNail>(play.Player);
            if (_upgraded && card.IsUpgradable)
                CardCmd.Upgrade(card, CardPreviewStyle.HorizontalLayout);
            cards.Add(card);
        }
        await CardPileCmd.AddGeneratedCardsToCombat(
            cards, PileType.Hand, play.Player);
    }
}
