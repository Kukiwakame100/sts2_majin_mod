using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Majin.MajinCode.Cards.Rare;

public class DownToEarth() : MajinCard(1, CardType.Power,
    CardRarity.Rare, TargetType.Self) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<DownToEarthPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Karma", 1),
        new DynamicVar("Block", 7)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await PowerCmd.Apply<DownToEarthPower>(
            choiceContext, Owner.Creature, DynamicVars["Block"].IntValue,
            Owner.Creature, this);
    }

    protected override void OnUpgrade() {
        DynamicVars["Block"].UpgradeValueBy(2);
    }
}