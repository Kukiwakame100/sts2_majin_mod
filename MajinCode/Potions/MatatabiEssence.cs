using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using Majin.MajinCode.Cards.Common;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.CommonUi;

namespace Majin.MajinCode.Potions;

public class MatatabiEssence : MajinPotion {
    public override PotionRarity Rarity => PotionRarity.Uncommon;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.AnyPlayer;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(3)
    ];

    public override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromCard<TerryNail>()];

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target) {
        var targetCreature = target ?? throw new ArgumentNullException(nameof(target));
        PotionModel.AssertValidForTargetedPotion(targetCreature);
        var player = targetCreature.Player ??
            throw new InvalidOperationException("MatatabiEssence requires a player target.");
        var combatState = targetCreature.CombatState ??
            throw new InvalidOperationException("MatatabiEssence can only be used during combat.");
        var cards = new List<CardModel>();

        for (var i = 0; i < DynamicVars.Cards.IntValue; i++) {
            var card = combatState.CreateCard<TerryNail>(player);
            if (card.IsUpgradable)
                CardCmd.Upgrade(card, CardPreviewStyle.HorizontalLayout);
            cards.Add(card);
        }

        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, player);
    }
}
