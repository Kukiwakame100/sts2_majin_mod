using System.Threading.Tasks;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace Majin.MajinCode.Relics;

public class File22377 : MajinRelic {
    private bool _triggeredThisCombat;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<KarmaPower>()];

    public override RelicRarity Rarity => RelicRarity.Rare;

    public override Task BeforeCombatStart() {
        _triggeredThisCombat = false;
        return Task.CompletedTask;
    }

    public override async Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player) {
        if (player != Owner || _triggeredThisCombat)
            return;

        _triggeredThisCombat = true;
        var enemies = Owner.Creature.CombatState?.HittableEnemies;
        if (enemies is null)
            return;

        foreach (var enemy in enemies)
            await KarmaPower.Gain(choiceContext, enemy, 4m, null);
    }
}
