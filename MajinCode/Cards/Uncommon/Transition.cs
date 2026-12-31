using BaseLib.Utils;
using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Uncommon;

public class Transition() : MajinCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.None) {
    protected override bool ShouldGlowGoldInternal =>
        KarmaPower.GetAmount(Owner.Creature) >= DynamicVars["Karma"].IntValue;

    protected override bool ShouldGlowRedInternal =>
        !ShouldGlowGoldInternal;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<KarmaPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(12, ValueProp.Move),
        new DynamicVar("Karma", 2)
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Retain];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        if (KarmaPower.GetAmount(Owner.Creature) >= DynamicVars["Karma"].IntValue) {
            await KarmaPower.Consume(choiceContext, Owner.Creature, DynamicVars["Karma"].IntValue, this);
            await CommonActions.CardBlock(this, play);
        }
    }

    protected override void OnUpgrade() {
        DynamicVars.Block.UpgradeValueBy(3);
    }
}