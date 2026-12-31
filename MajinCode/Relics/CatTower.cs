using System.Collections.Generic;
using System.Threading.Tasks;
using Majin.MajinCode.Cards.Common;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Relics;

public class CatTower : MajinRelic {
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromCard<TerryNail>()];

    public override RelicRarity Rarity => RelicRarity.Uncommon;

    public override async Task BeforeCombatStart() {
        var card = Owner.Creature.CombatState!.CreateCard<TerryNail>(Owner);
        await CardPileCmd.AddGeneratedCardsToCombat(
            [card], PileType.Hand, Owner);
    }

    public override decimal ModifyDamageAdditive(
        Creature? target,
        decimal amount,
        ValueProp props,
        Creature? dealer,
        CardModel? cardSource,
        CardPlay? cardPlay) {
        if (dealer != Owner.Creature || cardSource is not TerryNail)
            return 0m;

        return 4m;
    }
}
