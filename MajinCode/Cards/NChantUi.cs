using System.Collections.Generic;
using System.Linq;
using Godot;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Rooms;
using Majin.MajinCode.Localization;

namespace Majin.MajinCode.Cards;

public partial class NChantUi : Control {
    private static readonly Texture2D AttackIcon =
        GD.Load<Texture2D>(ChantIconFormatter.AttackIconPath);
    private static readonly Texture2D BlockIcon =
        GD.Load<Texture2D>(ChantIconFormatter.BlockIconPath);
    private static readonly Shader CompletedIconGlowShader = new() {
        Code = @"shader_type canvas_item;
render_mode blend_add;

void fragment() {
    float source_alpha = texture(TEXTURE, UV).a;
    float glow_alpha = 0.0;
    for (int x = -3; x <= 3; x++) {
        for (int y = -3; y <= 3; y++) {
            float radius = length(vec2(float(x), float(y)));
            if (radius == 0.0 || radius > 3.0) {
                continue;
            }

            vec2 offset = vec2(float(x), float(y)) * TEXTURE_PIXEL_SIZE * 2.0;
            float sample_alpha = texture(TEXTURE, UV + offset).a;
            float falloff = 1.0 - radius / 3.5;
            glow_alpha = max(glow_alpha, sample_alpha * falloff);
        }
    }

    float outline_alpha = max(glow_alpha - source_alpha, 0.0);
    COLOR = vec4(0.65, 0.2, 1.0, outline_alpha * 0.9);
}"
    };

    private readonly Player _player;
    private readonly ChantMagicCircle _magicCircle = new();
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

        AddChild(_magicCircle);
        AddChild(_sequence);
        _sequence.Position = new Vector2(220, -10);
        _sequence.CustomMinimumSize = new Vector2(350, 120);
        _sequence.Size = new Vector2(350, 120);
        _sequence.Alignment = BoxContainer.AlignmentMode.Begin;
        _sequence.AddThemeConstantOverride("separation", 4);
        UpdateMagicCircle();
        RefreshSequence();
    }

    public override void _EnterTree() {
        base._EnterTree();
        ChantTracker.Changed += RefreshSequence;
        UpdatePosition();
        PositionMagicCircle();
        UpdateMagicCircle();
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
        UpdateMagicCircle();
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

    private void PositionMagicCircle() {
        _magicCircle.Position = new Vector2(-25, -80);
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
        UpdateMagicCircle();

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
                var texture = sequence[index] == ChantStep.Attack ? AttackIcon : BlockIcon;
                if (index < progress) {
                    slot.AddChild(new TextureRect {
                        Texture = texture,
                        Position = new Vector2(4, 4),
                        Material = new ShaderMaterial {
                            Shader = CompletedIconGlowShader
                        },
                        ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
                        StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
                        CustomMinimumSize = new Vector2(56, 56),
                        Size = new Vector2(56, 56),
                        MouseFilter = MouseFilterEnum.Ignore
                    });
                }

                var icon = new TextureRect {
                    Texture = texture,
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

    private void UpdateMagicCircle() {
        var isChanting = ChantPile.HasChantingCard(_player) ||
                         ChantTracker.HasActiveChant(_player.Creature);
        Visible = true;
        _magicCircle.Visible = isChanting;
        _magicCircle.SetChanting(isChanting);
    }
}
