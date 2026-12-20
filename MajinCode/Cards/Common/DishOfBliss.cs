using BaseLib.Utils;
using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Common;

public class DishOfBliss() : MajinCard(1, CardType.Skill,
    CardRarity.Common, TargetType.None) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
    [
        HoverTipFactory.FromPower<RegenPower>()
    ];

    
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(7, ValueProp.Move),
        new PowerVar<RegenPower>("Regen", 1m),
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await CommonActions.CardBlock(this, play);
        await PowerCmd.Apply<RegenPower>(choiceContext, Owner.Creature, DynamicVars["Regen"].BaseValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() {
        DynamicVars.Block.UpgradeValueBy(1m);
        DynamicVars["Regen"].UpgradeValueBy(1m);
    }
}