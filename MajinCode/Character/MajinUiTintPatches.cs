using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Screens.Map;
using MegaCrit.Sts2.Core.Nodes.Vfx;

namespace Majin.MajinCode.Character;

[HarmonyPatch(typeof(NCardTrailVfx), "_Ready")]
public static class MajinCardFlyTrailTintPatch {
    [HarmonyPostfix]
    private static void TintCardFlyTrail(NCardTrailVfx __instance) =>
        TintTrailNodes(__instance);

    private static void TintTrailNodes(Node node) {
        if ((node is Line2D or Sprite2D or CpuParticles2D or GpuParticles2D) &&
            node is CanvasItem canvasItem) {
            var existingColor = canvasItem.Modulate;
            canvasItem.Modulate = new Color(
                MajinUiTint.AccentColor.R,
                MajinUiTint.AccentColor.G,
                MajinUiTint.AccentColor.B,
                existingColor.A);
        }

        foreach (var child in node.GetChildren())
            TintTrailNodes(child);

        if (node is CpuParticles2D cpuParticles && cpuParticles.ColorRamp is { } cpuGradient)
            cpuParticles.ColorRamp = TintGradient(cpuGradient);

        if (node is GpuParticles2D gpuParticles &&
            gpuParticles.ProcessMaterial is ParticleProcessMaterial processMaterial &&
            processMaterial.ColorRamp is GradientTexture1D gpuRamp) {
            var tintedProcessMaterial = (ParticleProcessMaterial)processMaterial.Duplicate(true);
            tintedProcessMaterial.ColorRamp = TintRamp(gpuRamp);
            gpuParticles.ProcessMaterial = tintedProcessMaterial;
        }
    }

    private static GradientTexture1D TintRamp(GradientTexture1D source) {
        var ramp = source.Duplicate(true) as GradientTexture1D
            ?? throw new InvalidOperationException("Failed to duplicate the card trail color ramp.");
        if (ramp.Gradient is { } gradient)
            ramp.Gradient = TintGradient(gradient);

        return ramp;
    }

    private static Gradient TintGradient(Gradient source) {
        var gradient = source.Duplicate(true) as Gradient
            ?? throw new InvalidOperationException("Failed to duplicate the card trail gradient.");
        for (var i = 0; i < gradient.GetPointCount(); i++) {
            var color = gradient.GetColor(i);
            var brightness = Mathf.Max(color.R, Mathf.Max(color.G, color.B));
            gradient.SetColor(i, new Color(
                MajinUiTint.AccentColor.R * brightness,
                MajinUiTint.AccentColor.G * brightness,
                MajinUiTint.AccentColor.B * brightness,
                color.A));
        }

        return gradient;
    }
}

[HarmonyPatch(typeof(NMapMarker), nameof(NMapMarker.Initialize))]
public static class MajinMapMarkerTintPatch {
    [HarmonyPostfix]
    private static void TintMapMarker(NMapMarker __instance, Player player) {
        if (player.Character is Majin)
            __instance.Material = MajinUiTint.Material;
    }
}

[HarmonyPatch(typeof(NMapDrawings), "_Ready")]
public static class MajinMapPenInitialColorPatch {
    [HarmonyPostfix]
    private static void TintExistingMapPenLines(NMapDrawings __instance) =>
        MajinMapPenTint.Apply(__instance);
}

[HarmonyPatch(typeof(NMapDrawings), nameof(NMapDrawings.BeginLineLocal))]
public static class MajinMapPenColorPatch {
    [HarmonyPostfix]
    private static void TintNewMapPenLines(NMapDrawings __instance) =>
        MajinMapPenTint.Apply(__instance);
}

internal static class MajinMapPenTint {
    private const string DrawLineShaderPath = "res://shaders/map_drawing/line_draw.gdshader";

    public static void Apply(NMapDrawings drawings) {
        foreach (var node in drawings.FindChildren("*", nameof(Line2D), true, false)) {
            if (node is Line2D line &&
                line.Material is ShaderMaterial material &&
                material.Shader?.ResourcePath == DrawLineShaderPath) {
                line.DefaultColor = MajinUiTint.AccentColor;
            }
        }
    }
}

internal static class MajinUiTint {
    private static ShaderMaterial? _material;
    private static ShaderMaterial? _energyMaterial;

    public static readonly Color AccentColor = new("7d3baf");

    public static ShaderMaterial Material {
        get {
            if (_material is not null)
                return _material;

            _material = CreateMaterial();
            return _material;
        }
    }

    public static ShaderMaterial EnergyMaterial {
        get {
            if (_energyMaterial is not null)
                return _energyMaterial;

            _energyMaterial = CreateMaterial();
            _energyMaterial.SetShaderParameter("target_hue", EnergyHue);
            _energyMaterial.SetShaderParameter("saturation_scale", EnergySaturation);
            _energyMaterial.SetShaderParameter("brightness_scale", EnergyBrightness);
            return _energyMaterial;
        }
    }

    private const float EnergyHue = 0.67f;
    private const float EnergySaturation = 1f;
    private const float EnergyBrightness = 3f;

    public static Color ParticleColor =>
        Color.FromHsv(EnergyHue, EnergySaturation, EnergyBrightness, 0.72f);

    private static ShaderMaterial CreateMaterial() {
        var shader = GD.Load<Shader>($"{MainFile.ResPath}/shaders/majin_energy_tint.gdshader");
        if (shader is null)
            throw new InvalidOperationException("Failed to load the Majin UI tint shader.");

        return new ShaderMaterial { Shader = shader };
    }
}
