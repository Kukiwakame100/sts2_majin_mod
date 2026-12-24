using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Majin.MajinCode.Cards.Uncommon;

public class Inexhaustible() : MajinCard(1,
    CardType.Power, CardRarity.Uncommon,
    TargetType.Self) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<InexhaustiblePower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Cards", 5)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await PowerCmd.Apply<InexhaustiblePower>(
            choiceContext, Owner.Creature, DynamicVars["Cards"].IntValue,
            Owner.Creature, this);
    }

    protected override void OnUpgrade() {
        DynamicVars["Cards"].UpgradeValueBy(-1);
    }
}