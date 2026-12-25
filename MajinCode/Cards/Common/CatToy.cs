using Godot.Collections;
using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Majin.MajinCode.Cards.Common;


public class CatToy() : MajinCard(1, CardType.Skill,
    CardRarity.Common, TargetType.None) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromCard<TerryNail>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Cards", 3)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {

        var cards = new List<CardModel>();
        for (int i = 0; i < DynamicVars["Cards"].IntValue; i++) {
            var card = Owner.Creature.CombatState!.CreateCard<TerryNail>(Owner);
            cards.Add(card);
        }
        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, Owner);
    }

    protected override void OnUpgrade() {
        EnergyCost.UpgradeBy(-1);
    }
}