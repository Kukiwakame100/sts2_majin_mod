using System;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Nodes.Combat;

namespace Majin.MajinCode.Character;

[HarmonyPatch(typeof(NCreature), nameof(NCreature.StartDeathAnim))]
internal static class MajinDefeatAnimationPatch {
    [HarmonyPostfix]
    private static void Postfix(NCreature __instance, ref float __result) {
        if (__instance.Entity.Player?.Character is not Majin)
            return;

        var animationPlayer = GetAnimationPlayer(__instance);
        if (!animationPlayer.HasAnimation("defeat"))
            throw new InvalidOperationException("The Majin combat scene is missing its defeat animation.");

        if (animationPlayer.CurrentAnimation != "defeat" || !animationPlayer.IsPlaying())
            PlayAnimation(animationPlayer, "defeat");

        __result = Mathf.Max(__result, animationPlayer.GetAnimation("defeat").Length);
    }

    internal static AnimationPlayer GetAnimationPlayer(NCreature creature) =>
        creature.Visuals.FindChild("AnimationPlayer", recursive: true, owned: false) as AnimationPlayer
        ?? throw new InvalidOperationException("The Majin combat scene is missing its AnimationPlayer.");

    internal static void PlayAnimation(AnimationPlayer animationPlayer, string animationName) {
        if (!animationPlayer.HasAnimation(animationName))
            throw new InvalidOperationException($"The Majin combat scene is missing its '{animationName}' animation.");

        animationPlayer.Stop();
        animationPlayer.Play(animationName);
    }
}

[HarmonyPatch(typeof(CreatureCmd), nameof(CreatureCmd.TriggerAnim))]
internal static class MajinCombatAnimationPatch {
    [HarmonyPrefix]
    private static void Prefix(Creature creature, string triggerName) {
        if (!creature.IsPlayer || creature.Player?.Character is not Majin)
            return;

        var animationName = triggerName switch {
            "Attack" => "attack",
            "Hit" => "hurt",
            _ => null
        };
        if (animationName is null)
            return;

        var creatureNode = creature.GetCreatureNode();
        if (creatureNode is null)
            return;

        MajinDefeatAnimationPatch.PlayAnimation(
            MajinDefeatAnimationPatch.GetAnimationPlayer(creatureNode),
            animationName);
    }
}
