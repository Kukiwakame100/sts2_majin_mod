using BaseLib.Utils;
using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Common;


public class Reinforcement() : MajinCard(1,
    CardType.Attack, CardRarity.Common,
    TargetType.AnyEnemy) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromCard<TerryNail>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(6, ValueProp.Move),
        new CardsVar(1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        var cards = new List<CardModel>();
        for (int i = 0; i < DynamicVars.Cards.IntValue; i++) {
        var card = CombatState.CreateCard<TerryNail>(Owner);
            cards.Add(card);
        }
        await CardPileCmd.AddGeneratedCardsToCombat(cards, PileType.Hand, creator: Owner);
    }

    protected override void OnUpgrade() {
        DynamicVars.Damage.UpgradeValueBy(1);
        DynamicVars.Cards.UpgradeValueBy(1);
    }
}