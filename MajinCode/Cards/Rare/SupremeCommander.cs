using Majin.MajinCode.Cards;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Rare;

public class SupremeCommander() : MajinCard(1,
    CardType.Attack, CardRarity.Rare,
    TargetType.AllEnemies) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(ChantEnums.Chant)];

    protected override bool ShouldGlowGoldInternal =>
        ChantTracker.HasActiveChant(Owner.Creature);

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(8, ValueProp.Move),
        new DynamicVar("Amount", 3)
    ];
    
    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        var wasChanting = ChantTracker.HasActiveChant(Owner.Creature);
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        if (wasChanting)
            DynamicVars.Damage.UpgradeValueBy(DynamicVars["Amount"].IntValue);
    }

    protected override void OnUpgrade() {
        DynamicVars["Amount"].UpgradeValueBy(1);
    }
}