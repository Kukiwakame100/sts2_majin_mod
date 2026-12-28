using System;
using System.IO;
using Godot;

namespace Majin.MajinCode.Cards;

public partial class ChantMagicCircle : Control {
    private const float CircleSize = 240f;
    private const float RotationSpeed = 0.18f;

    private static readonly Texture2D SigilTexture = LoadSigilTexture();
    private static readonly Shader AdditiveShader = new() {
        Code = @"shader_type canvas_item;
render_mode blend_add;

void fragment() {
    vec4 sigil = texture(TEXTURE, UV);
    float glow_alpha = 0.0;
    for (int x = -3; x <= 3; x++) {
        for (int y = -3; y <= 3; y++) {
            float radius = length(vec2(float(x), float(y)));
            if (radius == 0.0 || radius > 3.0) {
                continue;
            }

            vec2 offset = vec2(float(x), float(y)) * TEXTURE_PIXEL_SIZE * 6.0;
            float sample_alpha = texture(TEXTURE, UV + offset).a;
            glow_alpha = max(glow_alpha, sample_alpha * (1.0 - radius / 4.0));
        }
    }

    float alpha = max(sigil.a, glow_alpha * 0.6);
    vec3 tint = sigil.rgb * vec3(1.15, 0.8, 1.4);
    COLOR = vec4(tint, alpha) * COLOR;
}"
    };

    private readonly TextureRect _sigil;
    private bool _isChanting;

    public ChantMagicCircle() {
        Name = "ChantMagicCircle";
        CustomMinimumSize = new Vector2(CircleSize, CircleSize);
        Size = CustomMinimumSize;
        PivotOffset = Size * 0.5f;
        MouseFilter = MouseFilterEnum.Ignore;
        ZIndex = 0;
        Visible = true;

        _sigil = new TextureRect {
            Texture = SigilTexture,
            Material = new ShaderMaterial {
                Shader = AdditiveShader
            },
            Position = Vector2.Zero,
            Size = Size,
            Modulate = new Color(1f, 1f, 1f, 0.12f),
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCentered,
            MouseFilter = MouseFilterEnum.Ignore
        };
        AddChild(_sigil);
    }

    public override void _Process(double delta) {
        if (!_isChanting)
            return;

        Rotation = Mathf.PosMod(Rotation + (float)delta * RotationSpeed, Mathf.Tau);
    }

    public void SetChanting(bool isChanting) {
        if (_isChanting == isChanting)
            return;

        _isChanting = isChanting;
        _sigil.Modulate = new Color(
            1f, 1f, 1f, _isChanting ? 0.65f : 0.12f);
    }

    private static Texture2D LoadSigilTexture() {
        using var stream = typeof(ChantMagicCircle).Assembly.GetManifestResourceStream(
            "Majin.images.chanting.magic_circle.png");
        if (stream is null)
            throw new InvalidOperationException("The embedded chant magic circle texture is missing.");

        using var buffer = new MemoryStream();
        stream.CopyTo(buffer);
        var image = new Image();
        var error = image.LoadPngFromBuffer(buffer.ToArray());
        if (error != Error.Ok)
            throw new InvalidOperationException(
                $"Failed to load the chant magic circle texture: {error}.");

        return ImageTexture.CreateFromImage(image);
    }
}
