using Majin.MajinCode.Cards;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Uncommon;

public class Shangrila() : MajinCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.None) {
    private bool _blockBonusApplied;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(2, ValueProp.Move),
        new DynamicVar("BlockPerCard", 2)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        var handCount = PileType.Hand.GetPile(Owner).Cards.Count;
        var extraBlock = handCount * DynamicVars["BlockPerCard"].BaseValue;
        _blockBonusApplied = true;
        try {
            if (extraBlock > 0m)
                DynamicVars.Block.UpgradeValueBy(extraBlock);
            await CommonActions.CardBlock(this, play);
        }
        finally {
            if (extraBlock > 0m)
                DynamicVars.Block.UpgradeValueBy(-extraBlock);
            _blockBonusApplied = false;
        }
    }

    internal decimal GetBlockBonusPreview() {
        if (IsCanonical || _blockBonusApplied || Owner is null || CombatState is null)
            return 0m;

        var handCount = PileType.Hand.GetPile(Owner).Cards.Count(
            card => !ReferenceEquals(card, this));
        return handCount * DynamicVars["BlockPerCard"].BaseValue;
    }

    protected override void OnUpgrade() {
        DynamicVars.Block.UpgradeValueBy(3);
        //DynamicVars["BlockPerCard"].UpgradeValueBy(1);
    }
}