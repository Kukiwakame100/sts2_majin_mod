using BaseLib.Abstracts;
using BaseLib.Patches.Content;
using Godot;
using System.Collections.Generic;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Nodes.Cards;

namespace Majin.MajinCode.Cards;

public class ChantPile : CustomPile {
    private static readonly HashSet<NCard> TrackedCardNodes = [];
    private static readonly Dictionary<CardModel, NCard> NodesByCard = [];
    private static readonly Dictionary<CardModel, Tween> FloatingTweens = [];

    [CustomEnum] public static PileType Chant;

    public ChantPile() : base(ChantEnums.ChantPile) {
    }

    public static bool HasChantingCard(Player player) {
        return Chant.GetPile(player).Cards.Count > 0;
    }

    public override bool CardShouldBeVisible(CardModel card) => true;
    public override bool NeedsCustomTransitionVisual => false;

    internal static void RefreshCardText(CardModel card) {
        if (NodesByCard.TryGetValue(card, out var cardNode)) {
            if (card is ChantCard chantCard)
                chantCard.ApplyValueSnapshotToCardText();
            cardNode.UpdateVisuals(ChantEnums.ChantPile, CardPreviewMode.None);
        }
    }
    
    public override Vector2 GetTargetPosition(CardModel card, Vector2 screenCenter) =>
        NChantUi.GetCardPosition(card.Owner);

    public override bool CustomTween(Tween tween, CardModel card, NCard cardNode,
        CardPile? oldPile) {
        var target = NChantUi.GetCardPosition(card.Owner);
        var scale = new Vector2(0.5f, 0.5f);
        var transparency = new Color(1, 1, 1, 1f);
        var size = cardNode.GetCurrentSize();
        target -= size * scale * 0.5f;

        cardNode.Scale = scale;
        cardNode.Modulate = transparency;
        cardNode.MouseFilter = Control.MouseFilterEnum.Stop;
        NodesByCard[card] = cardNode;
        if (TrackedCardNodes.Add(cardNode)) {
            cardNode.TreeExited += () => {
                TrackedCardNodes.Remove(cardNode);
                if (NodesByCard.TryGetValue(card, out var currentNode) && currentNode == cardNode) {
                    NodesByCard.Remove(card);
                    if (FloatingTweens.Remove(card, out var floatingTween))
                        floatingTween.Kill();
                }
            };
        }

        tween.TweenProperty(cardNode, "global_position", target, 0.3);
        if (card is ChantCard chantCard)
            tween.TweenCallback(Callable.From(() => RefreshCardText(chantCard)));
        StartFloating(card, cardNode, target);
        return true;
    }

    private static void StartFloating(CardModel card, NCard cardNode, Vector2 target) {
        if (FloatingTweens.Remove(card, out var previousTween))
            previousTween.Kill();
        var tween = cardNode.CreateTween();
        FloatingTweens[card] = tween;
        tween.TweenInterval(0.35);
        tween.TweenProperty(cardNode, "global_position", target + new Vector2(0, -5), 0.9)
            .SetTrans(Tween.TransitionType.Sine)
            .SetEase(Tween.EaseType.InOut);
        tween.TweenProperty(cardNode, "global_position", target + new Vector2(0, 5), 1.8)
            .SetTrans(Tween.TransitionType.Sine)
            .SetEase(Tween.EaseType.InOut);
        tween.TweenProperty(cardNode, "global_position", target, 0.9)
            .SetTrans(Tween.TransitionType.Sine)
            .SetEase(Tween.EaseType.InOut);
        tween.SetLoops();
    }

    internal static void HideCompletedCard(CardModel card) {
        if (FloatingTweens.Remove(card, out var tween))
            tween.Kill();

        if (!NodesByCard.Remove(card, out var cardNode))
            return;

        cardNode.Visible = false;
        cardNode.MouseFilter = Control.MouseFilterEnum.Ignore;
    }
    
}
