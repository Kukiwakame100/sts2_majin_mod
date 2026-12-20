using System.Collections.Generic;
using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Majin.MajinCode.Cards;

public abstract class ChantCard : MajinCard {
    protected ChantCard(int cost, CardType type, CardRarity rarity, TargetType target)
        : base(cost, type, rarity, target) {
    }

    public override IEnumerable<CardKeyword> CanonicalKeywords => [ChantEnums.Chant];

    public abstract IReadOnlyList<ChantStep> ChantSequence { get; }

    protected abstract Task OnChant(PlayerChoiceContext choiceContext);

    internal async Task EnterChant(PlayerChoiceContext choiceContext) {
        if (ChantTracker.HasActiveChant(Owner.Creature))
            return;

        ChantTracker.Register(this, Owner);
        await PowerCmd.Apply<Majin.MajinCode.Powers.ChantPower>(
            choiceContext, Owner.Creature, 1m, Owner.Creature, this);
        await CardPileCmd.Add(this, ChantPile.Chant,
            CardPilePosition.Bottom, this, false);
    }

    internal async Task ActivateChant(PlayerChoiceContext choiceContext) {

        try {
            await OnChant(choiceContext);
        }
        finally {
            try {
                await CardPileCmd.Add(this, PileType.Discard,
                    CardPilePosition.Bottom, this, true);
            }
            finally {
                ChantPile.HideCompletedCard(this);
            }
        }
    }
}
