using BaseLib.Utils;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Majin.MajinCode.Cards.Rare;

public class SupremeCommander() : MajinCard(1,
    CardType.Skill, CardRarity.Rare,
    TargetType.None) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [
            HoverTipFactory.FromPower<MagicPower>(),
            HoverTipFactory.FromPower<SupremeCommanderPower>()
        ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Magic", 4),
        new DynamicVar("Amount", 2)
    ];
    
    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await PowerCmd.Apply<MagicPower>(
            choiceContext, Owner.Creature, DynamicVars["Magic"].IntValue,
            Owner.Creature, this);

        await PowerCmd.Apply<SupremeCommanderPower>(
            choiceContext, Owner.Creature, DynamicVars["Amount"].IntValue, Owner.Creature, this);
    }

    protected override void OnUpgrade() {
        DynamicVars["Magic"].UpgradeValueBy(3);
    }
}
