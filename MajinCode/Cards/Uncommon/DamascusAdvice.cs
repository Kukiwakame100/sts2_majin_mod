using Majin.MajinCode.Cards;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Localization;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Uncommon;

public class DamascusAdvice() : MajinCard(1,
    CardType.Skill, CardRarity.Uncommon,
    TargetType.None) {
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(8, ValueProp.Move)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await CommonActions.CardBlock(this, play);

        var selected = await CommonActions.SelectSingleCard(
            this,
            LocString.KeyPathToLocString("cards/MAJIN-DAMASCUS_ADVICE.selection"),
            choiceContext,
            PileType.Hand);

        if (selected is not null)
            selected.AddKeyword(CardKeyword.Retain);
    }

    protected override void OnUpgrade() {
        DynamicVars.Block.UpgradeValueBy(3);
    }
}