using BaseLib.Utils;
using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Common;


public class EliteStrike() : MajinCard(1, CardType.Attack,
    CardRarity.Common, TargetType.AnyEnemy) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<MagicPower>()];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(7, ValueProp.Move),
        new DynamicVar("Magic", 3)
    ];
    
    protected override HashSet<CardTag> CanonicalTags => [CardTag.Strike];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await CommonActions.CardAttack(this, play).Execute(choiceContext);
        await PowerCmd.Apply<MagicPower>(choiceContext, Owner.Creature,
            DynamicVars["Magic"].IntValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() {
        DynamicVars.Damage.UpgradeValueBy(2m);
        DynamicVars["Magic"].UpgradeValueBy(1);
    }
}