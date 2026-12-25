using Godot;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Combat;
using System.Threading.Tasks;

namespace Majin.MajinCode;

internal static class CombatUi {
    internal static async Task RefreshEnemyIntents(
        IReadOnlyCollection<Creature> enemies) {
        if (Engine.GetMainLoop() is not SceneTree sceneTree)
            return;

        await RefreshEnemyNodes(sceneTree, enemies);

        await sceneTree.ToSignal(
            sceneTree.CreateTimer(0.05),
            SceneTreeTimer.SignalName.Timeout);

        await RefreshEnemyNodes(sceneTree, enemies);
    }

    private static async Task RefreshEnemyNodes(
        SceneTree sceneTree,
        IReadOnlyCollection<Creature> enemies) {
        foreach (var node in sceneTree.Root.FindChildren(
                     "*", typeof(NCreature).Name, true, false)) {
            if (node is NCreature creatureNode &&
                enemies.Contains(creatureNode.Entity))
                await creatureNode.RefreshIntents();
        }
    }
}
