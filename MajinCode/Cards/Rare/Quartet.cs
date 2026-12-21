using BaseLib.Utils;
using Majin.MajinCode.Cards;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards.Rare;

public class Quartet() : MajinCard(1, CardType.Attack,
    CardRarity.Rare, TargetType.AnyEnemy) {
    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new DamageVar(1, ValueProp.Move),
        new BlockVar(1, ValueProp.Move)
    ];
    public override IEnumerable<CardKeyword> CanonicalKeywords => [CardKeyword.Exhaust];

    protected override async Task OnPlay(
        PlayerChoiceContext choiceContext,
        CardPlay play) {
        for (int i = 0; i < 4; i++) {
            if (play.Target == null) break;
            await CommonActions.CardAttack(this, play).Execute(choiceContext);
        }
        for (int i = 0; i < 4; i++) {
            await CommonActions.CardBlock(this, play);
        }
    }

    protected override void OnUpgrade() {
        RemoveKeyword(CardKeyword.Exhaust);
    }
}