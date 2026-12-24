using BaseLib.Utils;
using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using Majin.MajinCode;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Majin.MajinCode.Cards.Uncommon;

public class RichGas() : MajinCard(0, CardType.Skill,
    CardRarity.Uncommon, TargetType.AllEnemies) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<WeakPower>(),
        HoverTipFactory.FromPower<KarmaPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Weak", 2),
        new DynamicVar("Karma", 1)
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        var enemies = Owner.Creature.CombatState?.HittableEnemies;
        if (enemies is null)
            return;

        foreach (var enemy in enemies)
            await CommonActions.Apply<WeakPower>(
                choiceContext, enemy, this, DynamicVars["Weak"].IntValue);
        await CombatUi.RefreshIntentsAndHealthBars();
        await KarmaPower.Gain(choiceContext, Owner.Creature, DynamicVars["Karma"].IntValue, this);
    }

    protected override void OnUpgrade() {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}