using Majin.MajinCode.Cards.Common;
using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;

namespace Majin.MajinCode.Cards.Uncommon;

public class LittleBodyguard() : MajinCard(1,
    CardType.Power, CardRarity.Uncommon,
    TargetType.Self) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<LittleBodyguardPower>(),
        HoverTipFactory.FromCard<TerryNail>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await PowerCmd.Apply<LittleBodyguardPower>(
            choiceContext, Owner.Creature, DynamicVars.Cards.IntValue,
            Owner.Creature, this);
    }

    protected override void OnUpgrade() {
        AddKeyword(CardKeyword.Innate);
    }
}