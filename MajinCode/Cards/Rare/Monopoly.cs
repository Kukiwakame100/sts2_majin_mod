using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Majin.MajinCode.Cards.Rare;

public class Monopoly() : MajinCard(3, CardType.Power,
    CardRarity.Rare, TargetType.Self) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<MonopolyPower>(),
        HoverTipFactory.FromPower<MagicPower>(),
        HoverTipFactory.FromKeyword(ChantEnums.Chant)
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Chant", 5)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        var alreadyHadPower = Owner.Creature.HasPower<MonopolyPower>();
        await PowerCmd.Apply<MonopolyPower>(
            choiceContext, Owner.Creature, DynamicVars["Chant"].BaseValue, Owner.Creature, this);
        if (!alreadyHadPower)
            ChantTracker.ApplyMonopolyEffect(Owner.Creature);
    }

    protected override void OnUpgrade() {
        EnergyCost.UpgradeBy(-1);
    }
}