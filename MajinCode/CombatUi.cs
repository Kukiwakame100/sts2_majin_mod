using Godot;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace Majin.MajinCode;

internal static class CombatUi {
    internal static async Task RefreshIntentsAndHealthBars() {
        if (Engine.GetMainLoop() is not SceneTree sceneTree)
            return;

        foreach (var node in sceneTree.Root.FindChildren(
                     "*", typeof(NCreature).Name, true, false)) {
            if (node is NCreature creature)
                await creature.RefreshIntents();
        }

        foreach (var node in sceneTree.Root.FindChildren(
                     "*", typeof(NHealthBar).Name, true, false)) {
            if (node is NHealthBar healthBar)
                healthBar.CallDeferred("refresh_values");
        }
    }

    internal static void RefreshHealthBars() {
        if (Engine.GetMainLoop() is not SceneTree sceneTree)
            return;

        foreach (var node in sceneTree.Root.FindChildren(
                     "*", typeof(NHealthBar).Name, true, false)) {
            if (node is NHealthBar healthBar)
                healthBar.CallDeferred("refresh_values");
        }
    }
}
