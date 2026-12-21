using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.Combat;
using MegaCrit.Sts2.Core.Nodes.Screens.Map;

namespace Majin.MajinCode.Character;

[HarmonyPatch(typeof(NEnergyCounter), "RefreshLabel")]
public static class MajinEnergyCounterTintPatch {
    [HarmonyPostfix]
    private static void TintEnergyCounter(NEnergyCounter __instance) {
        var player = Traverse.Create(__instance).Field("_player").GetValue<Player>();
        if (player.Character is not Majin)
            return;

        var material = MajinUiTint.Material;
        ApplyToTextureLayers(__instance.GetNode<Control>("%Layers"), material);
        ApplyToTextureLayers(__instance.GetNode<Control>("%RotationLayers"), material);
        __instance.GetNode<CpuParticles2D>("%BurstBack").Color = MajinUiTint.ParticleColor;
        __instance.GetNode<CpuParticles2D>("%BurstFront").Color = MajinUiTint.ParticleColor;
    }

    private static void ApplyToTextureLayers(Control parent, Material material) {
        foreach (var child in parent.GetChildren()) {
            if (child is TextureRect layer)
                layer.Material = material;
        }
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

internal static class MajinUiTint {
    private static ShaderMaterial? _material;

    public static ShaderMaterial Material {
        get {
            if (_material is not null)
                return _material;

            var shader = GD.Load<Shader>($"{MainFile.ResPath}/shaders/majin_energy_tint.gdshader");
            if (shader is null)
                throw new InvalidOperationException("Failed to load the Majin UI tint shader.");

            _material = new ShaderMaterial { Shader = shader };
            return _material;
        }
    }

    public static Color ParticleColor => new(0.72f, 0.48f, 0.66f, 0.72f);
}
