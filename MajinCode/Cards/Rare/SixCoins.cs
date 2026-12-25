using Majin.MajinCode.Cards;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Rare;

public class SixCoins() : MajinCard(1, CardType.Attack,
    CardRarity.Rare, TargetType.AnyEnemy) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(ChantEnums.Chant)];

    protected override bool ShouldGlowGoldInternal =>
        ChantTracker.HasActiveChant(Owner.Creature);

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(4, ValueProp.Move),
        new DynamicVar("Gold", 6)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        var wasChanting = ChantTracker.HasActiveChant(Owner.Creature);
        for (var hit = 0; hit < 2; hit++)
            await CommonActions.CardAttack(this, play).Execute(choiceContext);
        if (wasChanting)
            await PlayerCmd.GainGold(DynamicVars["Gold"].BaseValue, Owner, false);
    }

    protected override void OnUpgrade() {
        DynamicVars.Damage.UpgradeValueBy(2);
    }
}