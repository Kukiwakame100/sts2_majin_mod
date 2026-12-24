using BaseLib.Utils;
using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Uncommon;

public class BecomeFriend() : MajinCard(1, CardType.Skill,
    CardRarity.Rare, TargetType.AllEnemies) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<RegenPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new BlockVar(6, ValueProp.Move),
        new PowerVar<RegenPower>("Regen", 2m)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await CommonActions.CardBlock(this, play);
        await PowerCmd.Apply<RegenPower>(
            choiceContext, Owner.Creature, DynamicVars["Regen"].BaseValue,
            Owner.Creature, this);

        var enemies = Owner.Creature.CombatState?.HittableEnemies;
        if (enemies is null)
            return;

        foreach (var enemy in enemies)
            await PowerCmd.Apply<RegenPower>(
                choiceContext, enemy, DynamicVars["Regen"].BaseValue,
                Owner.Creature, this);
    }

    protected override void OnUpgrade() {
        DynamicVars.Block.UpgradeValueBy(3);
    }
}
