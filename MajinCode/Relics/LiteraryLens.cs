using System.Threading.Tasks;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Models;

namespace Majin.MajinCode.Relics;

public class LiteraryLens : MajinRelic {
    private bool _grantingBonus;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<MagicPower>()];

    public override RelicRarity Rarity => RelicRarity.Common;

    public override async Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource) {
        if (_grantingBonus || power is not MagicPower ||
            power.Owner != Owner.Creature || amount <= 0m)
            return;

        _grantingBonus = true;
        try {
            await PowerCmd.Apply<MagicPower>(
                choiceContext, Owner.Creature, 1m, Owner.Creature, cardSource);
        }
        finally {
            _grantingBonus = false;
        }
    }
}
