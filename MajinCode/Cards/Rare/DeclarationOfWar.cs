using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Majin.MajinCode.Cards.Uncommon;

public class DeclarationOfWar() : MajinCard(1,
    CardType.Skill, CardRarity.Rare, TargetType.None) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<KarmaPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Karma", 2)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        var hand = PileType.Hand.GetPile(Owner);
        var cardsToDraw = CardPile.MaxCardsInHand - hand.Cards.Count;
        if (cardsToDraw > 0)
            await CardPileCmd.Draw(choiceContext, cardsToDraw, Owner);

        var karma = DynamicVars["Karma"].IntValue;
        await KarmaPower.Gain(choiceContext, Owner.Creature, karma, this);

        var enemies = Owner.Creature.CombatState?.HittableEnemies;
        if (enemies is null)
            return;

        foreach (var enemy in enemies)
            await KarmaPower.Gain(choiceContext, enemy, karma, this);
    }

    protected override void OnUpgrade() {
        DynamicVars["Karma"].UpgradeValueBy(1);
    }
}