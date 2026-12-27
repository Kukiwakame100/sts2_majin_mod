using Majin.MajinCode.Cards;
using BaseLib.Utils;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Rare;

public class SupremeCommander() : MajinCard(1,
    CardType.Skill, CardRarity.Rare,
    TargetType.None) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<MagicPower>(), 
        HoverTipFactory.FromKeyword(ChantEnums.Chant)];

    protected override bool ShouldGlowGoldInternal =>
        ChantTracker.HasActiveChant(Owner.Creature);

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Magic", 1),
        new DynamicVar("Amount", 2)
    ];
    
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        var wasChanting = ChantTracker.HasActiveChant(Owner.Creature);
        await PowerCmd.Apply<MagicPower>(
            choiceContext, Owner.Creature, DynamicVars["Magic"].IntValue,
            Owner.Creature, this);
        if (wasChanting)
            DynamicVars["Magic"].UpgradeValueBy(DynamicVars["Amount"].IntValue);
    }

    protected override void OnUpgrade() {
        DynamicVars["Amount"].UpgradeValueBy(1);
    }
}