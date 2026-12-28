using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Relics;

public class HandmadeCurry : MajinRelic {
    private bool _triggeredThisCombat;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<RegenPower>()];

    public override RelicRarity Rarity => RelicRarity.Rare;

    public override Task BeforeCombatStart() {
        _triggeredThisCombat = false;
        return Task.CompletedTask;
    }

    public override async Task AfterDamageReceived(
        PlayerChoiceContext choiceContext,
        Creature target,
        DamageResult result,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource) {
        var healthLost = result.UnblockedDamage - result.OverkillDamage;
        var halfwayHp = target.MaxHp / 2m;
        if (_triggeredThisCombat || target != Owner.Creature ||
            healthLost <= 0m || target.CurrentHp > halfwayHp ||
            target.CurrentHp + healthLost <= halfwayHp)
            return;

        _triggeredThisCombat = true;
        await PowerCmd.Apply<RegenPower>(
            choiceContext, target, 3m, target, cardSource);
    }
}
