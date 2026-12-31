using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Majin.MajinCode.Cards.Rare;

public class PandoraBox() : MajinCard(0, CardType.Skill,
    CardRarity.Rare, TargetType.None) {
    protected override bool ShouldGlowGoldInternal =>
        KarmaPower.GetAmount(Owner.Creature) >= DynamicVars["Karma"].IntValue;

    protected override bool IsPlayable =>
        base.IsPlayable && KarmaPower.GetAmount(Owner.Creature) >= DynamicVars["Karma"].IntValue;

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<KarmaPower>(),
        HoverTipFactory.FromPower<StrengthPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Strength", 3),
        new DynamicVar("Karma", 4)
    ];

    public override IEnumerable<CardKeyword> CanonicalKeywords => [
        CardKeyword.Exhaust
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        var enemies = Owner.Creature.CombatState?.HittableEnemies;
        if (enemies is null)
            return;

        foreach (var enemy in enemies)
            await PowerCmd.Apply<StrengthPower>(
                choiceContext, enemy, -DynamicVars["Strength"].IntValue,
                Owner.Creature, this);
    }

    protected override void OnUpgrade() {
        DynamicVars["Strength"].UpgradeValueBy(2);
    }
}
