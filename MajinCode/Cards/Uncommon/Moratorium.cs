using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Majin.MajinCode.Cards.Uncommon;

public class Moratorium() : MajinCard(1, CardType.Skill,
    CardRarity.Uncommon, TargetType.None) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<RegenPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new PowerVar<RegenPower>("Regen", 2m),
        new DynamicVar("Multiplier", 2)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await PowerCmd.Apply<RegenPower>(
            choiceContext, Owner.Creature, DynamicVars["Regen"].BaseValue,
            Owner.Creature, this);

        var regen = Owner.Creature.GetPower<RegenPower>();
        if (regen is null || regen.Amount <= 0)
            return;

        var amountToConsume = regen.Amount;
        await PowerCmd.ModifyAmount(
            choiceContext, regen, -amountToConsume, Owner.Creature, this, true);
        await CreatureCmd.Heal(
            Owner.Creature, amountToConsume * DynamicVars["Multiplier"].IntValue);
    }

    protected override void OnUpgrade() {
        DynamicVars["Regen"].UpgradeValueBy(1);
    }
}