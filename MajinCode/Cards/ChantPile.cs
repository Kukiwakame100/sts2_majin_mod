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
    private static readonly Dictionary<NCard, CardModel> CardsByNode = [];
    private static readonly Dictionary<CardModel, NCard> NodesByCard = [];
    private static readonly Dictionary<NCard, Control.GuiInputEventHandler> InputHandlers = [];
    private static readonly Dictionary<NCard, Tween> FloatingTweens = [];
    private static readonly Dictionary<NCard, Vector2> FloatingPositions = [];
    private static CardPreviewState? _preview;

    [CustomEnum] public static PileType Chant;

    public ChantPile() : base(ChantEnums.ChantPile) {
    }

    public override bool CardShouldBeVisible(CardModel card) => true;
    public override bool NeedsCustomTransitionVisual => false;
    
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
                StopFloating(cardNode);
                FloatingPositions.Remove(cardNode);
                TrackedCardNodes.Remove(cardNode);
                if (NodesByCard.TryGetValue(card, out var currentNode) && currentNode == cardNode)
                    NodesByCard.Remove(card);
            };
        }

        tween.TweenProperty(cardNode, "global_position", target, 0.3);
        return true;
    }

    public static void StopFloating(CardModel card) {
        if (!NodesByCard.TryGetValue(card, out var cardNode))
            return;
        
        StopFloating(cardNode);
        FloatingPositions.Remove(cardNode);
    }

    public static void HideCard(CardModel card) {
        StopFloating(card);
        if (NodesByCard.TryGetValue(card, out var cardNode))
            cardNode.Visible = false;
    }

    public static void ShowCard(CardModel card) {
        if (NodesByCard.TryGetValue(card, out var cardNode))
            cardNode.Visible = true;
    }
    

    private static void StartFloating(NCard cardNode, Vector2 target) {
        StopFloating(cardNode);
        FloatingPositions[cardNode] = target;

        var tween = cardNode.CreateTween();
        FloatingTweens[cardNode] = tween;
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

    private static void StopFloating(NCard cardNode) {
        if (!FloatingTweens.TryGetValue(cardNode, out var tween))
            return;

        FloatingTweens.Remove(cardNode);
        if (GodotObject.IsInstanceValid(tween))
            tween.Kill();
    }

    private sealed class CardPreviewState {
        public CardPreviewState(NCard cardNode, Vector2 position) {
            CardNode = cardNode;
            Position = position;
            Scale = cardNode.Scale;
            Modulate = cardNode.Modulate;
            ZAsRelative = cardNode.ZAsRelative;
            ZIndex = cardNode.ZIndex;
        }

        public NCard CardNode { get; }
        public Vector2 Position { get; }
        public Vector2 Scale { get; }
        public Color Modulate { get; }
        public bool ZAsRelative { get; }
        public int ZIndex { get; }
    }
}
