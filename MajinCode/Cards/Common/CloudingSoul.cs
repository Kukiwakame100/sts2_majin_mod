using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Majin.MajinCode.Cards.Common;


public class CloudingSoul() : MajinCard(0, CardType.Skill,
    CardRarity.Common, TargetType.None) {
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Magic", 6),
        new DynamicVar("Karma", 1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await PowerCmd.Apply<MagicPower>(choiceContext, Owner.Creature,
            DynamicVars["Magic"].IntValue, Owner.Creature, this);
        await KarmaPower.Gain(choiceContext, Owner.Creature, DynamicVars["Karma"].IntValue, this);
    }

    protected override void OnUpgrade() {
        DynamicVars["Magic"].UpgradeValueBy(3);
    }
}