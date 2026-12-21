using BaseLib.Utils;
using Majin.MajinCode.Cards;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models.Powers;

namespace Majin.MajinCode.Cards.Rare;

public class Rehabilitation() : MajinCard(1,
    CardType.Power, CardRarity.Rare,
    TargetType.Self) {
    protected override IEnumerable<IHoverTip> ExtraHoverTips => [
        HoverTipFactory.FromPower<RehabilitationPower>(),
        HoverTipFactory.FromPower<KarmaPower>(),
        HoverTipFactory.FromPower<RegenPower>()
    ];

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DynamicVar("Karma", 1),
        new DynamicVar("Regen", 1)
    ];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        await CommonActions.ApplySelf<RehabilitationPower>(choiceContext, this, DynamicVars["Regen"].IntValue);
    }

    protected override void OnUpgrade() {
        AddKeyword(CardKeyword.Innate);
    }
}