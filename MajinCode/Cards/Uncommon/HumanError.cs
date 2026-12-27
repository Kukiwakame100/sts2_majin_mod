using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using BaseLib.Utils;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Majin.MajinCode.Cards.Uncommon;

public class HumanError() : ChantCard(2, CardType.Skill,
    CardRarity.Uncommon, TargetType.None) {
    public override IReadOnlyList<ChantStep> ChantSequence =>
        [ChantStep.Block, ChantStep.Attack, ChantStep.Block, ChantStep.Attack];

    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<VulnerablePower>(),
        HoverTipFactory.FromPower<KarmaPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Vulnerable", 2),
        new DynamicVar("Weak", 2),
        new DynamicVar("Karma", 2),
        new DynamicVar("Chant", 26)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await EnterChant(choiceContext);
    }

    protected override async Task OnChant(PlayerChoiceContext choiceContext) {
        var enemies = Owner.Creature.CombatState?.HittableEnemies;
        if (enemies is null)
            return;

        foreach (Creature enemy in enemies) {
            await CommonActions.Apply<VulnerablePower>(
                choiceContext, enemy, this, DynamicVars["Vulnerable"].IntValue);
            await CommonActions.Apply<WeakPower>(
                choiceContext, enemy, this, DynamicVars["Weak"].IntValue);
            await KarmaPower.Gain(
                choiceContext, enemy, DynamicVars["Karma"].IntValue, this);
        }
    }

    protected override void OnUpgrade() {
        DynamicVars["Vulnerable"].UpgradeValueBy(1);
        DynamicVars["Weak"].UpgradeValueBy(1);
        DynamicVars["Karma"].UpgradeValueBy(1);
    }
}