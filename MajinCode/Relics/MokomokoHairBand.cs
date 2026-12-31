using System.Threading.Tasks;
using BaseLib.Utils;
using Majin.MajinCode.Cards;
using Majin.MajinCode.Extensions;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Relics;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Majin.MajinCode.Relics;

public class MokomokoHairBand : MajinRelic {
    private int _triggersThisCombat;

    protected override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromKeyword(ChantEnums.Chant)];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(2),
        new EnergyVar(1)
    ];

    public override RelicRarity Rarity => RelicRarity.Starter;
    


    public override Task BeforeCombatStart() {
        _triggersThisCombat = 0;
        return Task.CompletedTask;
    }

    public override async Task AfterCardPlayed(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        if (play.Player != Owner ||
            play.Card is not ChantCard ||
            _triggersThisCombat >= 3)
            return;

        _triggersThisCombat++;
        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, Owner);
        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, Owner);
    }
}
