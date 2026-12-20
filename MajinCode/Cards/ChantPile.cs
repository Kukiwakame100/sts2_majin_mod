using BaseLib.Abstracts;
using Godot;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;

namespace Majin.MajinCode.Cards;

public class ChantPile : CustomPile {
    public ChantPile() : base(ChantEnums.ChantPile) {
    }

    public override bool CardShouldBeVisible(CardModel card) => true;
    public override bool NeedsCustomTransitionVisual => false;
    
    public override Vector2 GetTargetPosition(CardModel card, Vector2 screenCenter) =>
        NChantUi.GetCardPosition(card.Owner);

    public override bool CustomTween(Tween tween, CardModel card, NCard cardNode,
        CardPile? oldPile) {
        var target = NChantUi.GetCardPosition(card.Owner);
        var scale = new Vector2(0.22f, 0.22f);
        var transparency = new Color(1, 1, 1, 0.4f);
        var size = cardNode.GetCurrentSize();
        target -= size * scale * 0.5f;

        cardNode.Scale = scale;
        cardNode.Modulate = transparency;
        tween.TweenProperty(cardNode, "global_position", target, 0.3);
        return true;
    }
}
