using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Screens.Map;
using MegaCrit.Sts2.Core.Nodes.Vfx;

namespace Majin.MajinCode.Character;

[HarmonyPatch(typeof(NEnergyCounter), "RefreshLabel")]
public static class MajinEnergyCounterTintPatch {
    [HarmonyPostfix]
    private static void TintEnergyCounter(NEnergyCounter __instance) {
        var player = Traverse.Create(__instance).Field("_player").GetValue<Player>();
        if (player.Character is not Majin)
            return;

        var material = MajinUiTint.EnergyMaterial;
        ApplyToTextureLayers(__instance.GetNode<Control>("%Layers"), material);
        ApplyToTextureLayers(__instance.GetNode<Control>("%RotationLayers"), material);
        var burstBack = __instance.GetNodeOrNull<CpuParticles2D>("%BurstBack");
        if (burstBack is not null)
            burstBack.Color = MajinUiTint.ParticleColor;

        var burstFront = __instance.GetNodeOrNull<CpuParticles2D>("%BurstFront");
        if (burstFront is not null)
            burstFront.Color = MajinUiTint.ParticleColor;
    }

    private static void ApplyToTextureLayers(Control parent, Material material) {
        foreach (var child in parent.GetChildren()) {
            if (child is TextureRect layer)
                layer.Material = material;
        }
    }
}

[HarmonyPatch(typeof(NCardFlyVfx), "_Ready")]
public static class MajinCardFlyTrailTintPatch {
    [HarmonyPostfix]
    private static void TintCardFlyTrail(NCardFlyVfx __instance) {
        var trail = Traverse.Create(__instance).Field("_vfx").GetValue<Node>();
        if (trail is not null)
            TintTrailCanvasItems(trail, MajinUiTint.CardTrailColor);
    }

    private static void TintTrailCanvasItems(Node node, Color color) {
        if (node is CanvasItem canvasItem)
            canvasItem.SelfModulate = color;

        foreach (var child in node.GetChildren())
            TintTrailCanvasItems(child, color);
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
    public static void Apply(NMapDrawings drawings) {
        foreach (var node in drawings.FindChildren("*", nameof(Line2D), true, false)) {
            if (node is Line2D line && line.Material is null)
                line.DefaultColor = Majin.Color;
        }
    }
}

internal static class MajinUiTint {
    private static ShaderMaterial? _material;
    private static ShaderMaterial? _energyMaterial;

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

    private const float CardTrailHue = 0.905f;
    private const float CardTrailSaturation = 0.19f;
    private const float CardTrailBrightness = 0.66f;

    public static Color CardTrailColor =>
        Color.FromHsv(CardTrailHue, CardTrailSaturation, CardTrailBrightness);

    public static Color ParticleColor =>
        Color.FromHsv(EnergyHue, EnergySaturation, EnergyBrightness, 0.72f);

    private static ShaderMaterial CreateMaterial() {
        var shader = GD.Load<Shader>($"{MainFile.ResPath}/shaders/majin_energy_tint.gdshader");
        if (shader is null)
            throw new InvalidOperationException("Failed to load the Majin UI tint shader.");

        return new ShaderMaterial { Shader = shader };
    }
}
