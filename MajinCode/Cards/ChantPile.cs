using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Models;

namespace Majin.MajinCode.Cards;

public class ChantPile : CustomPile {
    public ChantPile() : base(ChantEnums.ChantPile) {
    }

    public override bool CardShouldBeVisible(CardModel card) => true;
    public override bool NeedsCustomTransitionVisual => false;
}
