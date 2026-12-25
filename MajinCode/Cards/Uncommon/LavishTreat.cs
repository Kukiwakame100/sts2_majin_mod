using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Majin.MajinCode.Cards.Uncommon;

public class LavishTreat() : MajinCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.None) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<MagicPower>(),
        HoverTipFactory.FromPower<RegenPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Magic", 6),
        new DynamicVar("Regen", 1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await PowerCmd.Apply<MagicPower>(
            choiceContext, Owner.Creature, DynamicVars["Magic"].IntValue,
            Owner.Creature, this);
        await PowerCmd.Apply<RegenPower>(
            choiceContext, Owner.Creature, DynamicVars["Regen"].IntValue,
            Owner.Creature, this);
    }

    protected override void OnUpgrade() {
        DynamicVars["Magic"].UpgradeValueBy(3);
    }
}