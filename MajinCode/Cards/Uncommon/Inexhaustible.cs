using BaseLib.Utils;
using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Majin.MajinCode.Cards.Uncommon;

public class Inexhaustible() : MajinCard(2,
    CardType.Power, CardRarity.Uncommon,
    TargetType.Self) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<InexhaustiblePower>(),
        HoverTipFactory.FromPower<RegenPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Regen", 2),
        new DynamicVar("Amount", 1),
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await PowerCmd.Apply<RegenPower>(
            choiceContext, Owner.Creature, DynamicVars["Regen"].BaseValue,
            Owner.Creature, this);
        await PowerCmd.Apply<InexhaustiblePower>(
            choiceContext, Owner.Creature, DynamicVars["Amount"].BaseValue,
            Owner.Creature, this);
    }

    protected override void OnUpgrade() {
        DynamicVars["Regen"].UpgradeValueBy(1);
    }
}