using Majin.MajinCode.Cards;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Uncommon;

public class Shangrila() : MajinCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.None) {
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(2, ValueProp.Move),
        new DynamicVar("BlockPerCard", 2)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        var handCount = PileType.Hand.GetPile(Owner).Cards.Count;
        var extraBlock = handCount * DynamicVars["BlockPerCard"].BaseValue;
        if (extraBlock > 0m)
            DynamicVars.Block.UpgradeValueBy(extraBlock);

        try {
            await CommonActions.CardBlock(this, play);
        }
        finally {
            if (extraBlock > 0m)
                DynamicVars.Block.UpgradeValueBy(-extraBlock);
        }
    }

    protected override void OnUpgrade() {
        DynamicVars["BlockPerCard"].UpgradeValueBy(1);
    }
}