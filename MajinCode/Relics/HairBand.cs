using System.Threading.Tasks;
using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Majin.MajinCode.Relics;

public class HairBand : MajinRelic {
    private bool _triggeredThisCombat;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(ChantEnums.Chant)];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(2),
        new EnergyVar(1),
    ];
    
    public override RelicRarity Rarity => RelicRarity.Starter;
    
    public override RelicModel? GetUpgradeReplacement()
        => ModelDb.Relic<MokomokoHairBand>();

    public override Task BeforeCombatStart() {
        _triggeredThisCombat = false;
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext, CardPlay play) {
        if (_triggeredThisCombat || play.Player != Owner || play.Card is not ChantCard)
            return;

        _triggeredThisCombat = true;
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, Owner, false);
        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, play.Player);
    }
}
