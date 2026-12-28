using System.Linq;
using System.Threading.Tasks;
using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;

namespace Majin.MajinCode.Relics;

public class EliteMic : MajinRelic {
    private bool _triggeredThisCombat;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(ChantEnums.Chant)];

    public override RelicRarity Rarity => RelicRarity.Uncommon;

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
        var candidates = PileType.Draw.GetPile(Owner).Cards
            .OfType<ChantCard>()
            .ToList();
        if (candidates.Count == 0)
            return;

        var card = Owner.RunState!.Rng.Shuffle.NextItem(candidates);
        if (card is null)
            return;

        await CardPileCmd.Add(
            card, PileType.Hand, CardPilePosition.Top, this, false);
    }
}
