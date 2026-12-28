using System.Collections.Generic;
using System.Threading.Tasks;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Majin.MajinCode.Relics;

public class MajinBeads : MajinRelic {
    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<MagicPower>()];

    public override RelicRarity Rarity => RelicRarity.Rare;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Magic", 6)
    ];

    public override Task AfterPlayerTurnStart(
        PlayerChoiceContext choiceContext,
        Player player) {
        if (player != Owner)
            return Task.CompletedTask;

        return PowerCmd.Apply<MagicPower>(
            choiceContext, Owner.Creature,
            DynamicVars["Magic"].IntValue, Owner.Creature, null);
    }
}
