using System.Collections.Generic;
using System.Linq;
using Godot;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Rooms;

namespace Majin.MajinCode.Cards;

public partial class NChantUi : Control {
    private static readonly Texture2D AttackIcon =
        GD.Load<Texture2D>("res://images/atlases/intent_atlas.sprites/attack/intent_attack_2.tres");
    private static readonly Texture2D BlockIcon =
        GD.Load<Texture2D>("res://images/atlases/intent_atlas.sprites/defend/intent_defend_00.tres");

    private readonly Player _player;
    private readonly HBoxContainer _sequence = new();

    public NChantUi(Player player) {
        _player = player;
        Name = "MajinChantUi";
        CustomMinimumSize = new Vector2(360, 140);
        Size = CustomMinimumSize;
        Scale = new Vector2(1.25f, 1.25f);
        PivotOffset = Size * 0.5f;
        MouseFilter = MouseFilterEnum.Ignore;
        ZIndex = 100;
        ClipContents = false;
        Visible = true;

        AddChild(_sequence);
        _sequence.Position = new Vector2(125, 10);
        _sequence.CustomMinimumSize = new Vector2(225, 120);
        _sequence.Alignment = BoxContainer.AlignmentMode.Center;
        _sequence.AddThemeConstantOverride("separation", 4);
        RefreshSequence();
    }

    public override void _EnterTree() {
        base._EnterTree();
        ChantTracker.Changed += RefreshSequence;
        UpdatePosition();
    }

    public override void _ExitTree() {
        ChantTracker.Changed -= RefreshSequence;
        base._ExitTree();
    }

    public override void _Process(double delta) {
        base._Process(delta);
        //UpdatePosition();
    }

    public static Vector2 GetCardPosition(Player player) =>
        GetUiPosition(player) + new Vector2(-100, -392);

    private void UpdatePosition() {
        GlobalPosition = GetUiPosition(_player);
    }

    private static Vector2 GetUiPosition(Player player) {
        var room = NCombatRoom.Instance;
        var creatureNode = room?.GetCreatureNode(player.Creature);
        if (creatureNode is null) {
            return new Vector2(780, 80);
        }

        var top = creatureNode.GlobalPosition;
        top.X -= 180;
        top.Y -= 400;
        return top;
    }

    private void RefreshSequence() {
        foreach (var child in _sequence.GetChildren().ToArray()) {
            _sequence.RemoveChild(child);
            child.QueueFree();
        }

        var sequence = ChantTracker.DisplayedSequence;
        var progress = ChantTracker.DisplayedProgress;
        for (var index = 0; index < sequence.Count; index++) {
            var slot = new Control {
                CustomMinimumSize = new Vector2(64, 64),
                Size = new Vector2(64, 64),
                MouseFilter = MouseFilterEnum.Ignore
            };

            var circle = new Panel {
                Position = new Vector2(4, 4),
                CustomMinimumSize = new Vector2(56, 56),
                Size = new Vector2(56, 56),
                MouseFilter = MouseFilterEnum.Ignore
            };
            var circleStyle = new StyleBoxFlat {
                BgColor = Colors.Black,
                CornerRadiusTopLeft = 28,
                CornerRadiusTopRight = 28,
                CornerRadiusBottomLeft = 28,
                CornerRadiusBottomRight = 28
            };
            circle.AddThemeStyleboxOverride("panel", circleStyle);
            slot.AddChild(circle);

            if (ChantTracker.HasActiveChant) {
                var icon = new TextureRect {
                    Texture = sequence[index] == ChantStep.Attack ? AttackIcon : BlockIcon,
                    Position = new Vector2(4, 4),
                    ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                    StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                    CustomMinimumSize = new Vector2(56, 56),
                    Size = new Vector2(56, 56),
                    MouseFilter = MouseFilterEnum.Ignore
                };

                if (index < progress) {
                    icon.Modulate = Colors.White;
                }
                else {
                    icon.Modulate = new Color(1, 1, 1, 0.28f);
                }

                slot.AddChild(icon);
            }

            _sequence.AddChild(slot);
        }
    }
}
