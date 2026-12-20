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
    private readonly Line2D _sequenceBrushLine = new();

    public NChantUi(Player player) {
        _player = player;
        Name = "MajinChantUi";
        CustomMinimumSize = new Vector2(480, 140);
        Size = CustomMinimumSize;
        Scale = new Vector2(1.25f, 1.25f);
        PivotOffset = Size * 0.5f;
        MouseFilter = MouseFilterEnum.Ignore;
        ZIndex = -1;
        ClipContents = false;
        Visible = false;

        AddChild(_sequence);
        _sequence.Position = new Vector2(125, 10);
        _sequence.CustomMinimumSize = new Vector2(350, 120);
        _sequence.Size = new Vector2(350, 120);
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
        var room = NCombatRoom.Instance;
        if (room is null || !room.IsInsideTree() || room.GetCreatureNode(_player.Creature) is null) {
            QueueFree();
            return;
        }

        UpdatePosition();
    }

    public static Vector2 GetCardPosition(Player player) {
        var room = NCombatRoom.Instance;
        var creatureNode = room?.GetCreatureNode(player.Creature);
        if (creatureNode is null) {
            return new Vector2(780, 80);
        }
        var top = creatureNode.GlobalPosition;
        top.X -= 50;
        top.Y -= 400;
        return top;

    }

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
        top.X -= 240;
        top.Y -= 550;
        return top;
    }

    private void RefreshSequence() {
        Visible = ChantTracker.HasActiveChant(_player.Creature);

        foreach (var child in _sequence.GetChildren().ToArray()) {
            _sequence.RemoveChild(child);
            child.QueueFree();
        }

        var sequence = ChantTracker.DisplayedSequence(_player.Creature);
        var progress = ChantTracker.DisplayedProgress(_player.Creature);
        var slotCount = ChantTracker.HasActiveChant(_player.Creature)
            ? sequence.Count
            : ChantTracker.MaximumSequenceLength;
        for (var index = 0; index < slotCount; index++) {
            var slot = new Control {
                CustomMinimumSize = new Vector2(64, 64),
                Size = new Vector2(64, 64),
                MouseFilter = MouseFilterEnum.Ignore
            };

            if (ChantTracker.HasActiveChant(_player.Creature)) {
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
