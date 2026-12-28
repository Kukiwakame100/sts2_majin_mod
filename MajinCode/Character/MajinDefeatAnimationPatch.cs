using System;
using Godot;
using HarmonyLib;
using Majin.MajinCode.Character;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace Majin.MajinCode.Character;

[HarmonyPatch(typeof(NCreature), nameof(NCreature.StartDeathAnim))]
internal static class MajinDefeatAnimationPatch {
    private static readonly PackedScene DefeatVisualScene =
        GD.Load<PackedScene>("res://Majin/scenes/creature_visuals/majin_defeated.tscn")
        ?? throw new InvalidOperationException("The Majin defeat visual scene is missing.");

    [HarmonyPostfix]
    private static void Postfix(NCreature __instance) {
    }
}
