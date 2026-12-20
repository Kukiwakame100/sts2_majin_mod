using System;
using System.Collections.Generic;
using System.Reflection;
using System.Reflection.Emit;
using Godot;
using HarmonyLib;
using MegaCrit.Sts2.addons.mega_text;
using MegaCrit.Sts2.Core.Assets;
using MegaCrit.Sts2.Core.Entities.Text;

namespace Majin.MajinCode.Localization;

[HarmonyPatch]
internal static class ChantIconAutoSizePatch {
    private const string PreviousAttackIconPath =
        "res://images/atlases/intent_atlas.sprites/attack/intent_attack_2.tres";

    [HarmonyTargetMethod]
    private static MethodBase TargetMethod() =>
        AccessTools.Method(
            typeof(MegaLabelHelper),
            nameof(MegaLabelHelper.EstimateTextSize),
            [
                typeof(TextParagraph),
                typeof(List<BbcodeObject>),
                typeof(Font),
                typeof(int),
                typeof(float),
                typeof(float)
            ]) ?? throw new MissingMethodException(
                typeof(MegaLabelHelper).FullName,
                nameof(MegaLabelHelper.EstimateTextSize));

    [HarmonyTranspiler]
    private static IEnumerable<CodeInstruction> Transpiler(
        IEnumerable<CodeInstruction> instructions) {
        var getSize = AccessTools.Method(typeof(Texture2D), nameof(Texture2D.GetSize))
            ?? throw new MissingMethodException(typeof(Texture2D).FullName, nameof(Texture2D.GetSize));
        var measureImage = AccessTools.Method(
            typeof(ChantIconAutoSizePatch),
            nameof(GetAutosizeImageSize))
            ?? throw new MissingMethodException(
                typeof(ChantIconAutoSizePatch).FullName,
                nameof(GetAutosizeImageSize));
        var replacedGetSize = false;

        foreach (var instruction in instructions) {
            if (instruction.Calls(getSize)) {
                instruction.opcode = OpCodes.Call;
                instruction.operand = measureImage;
                replacedGetSize = true;
            }

            yield return instruction;
        }

        if (!replacedGetSize) {
            throw new InvalidOperationException(
                $"Could not find {nameof(Texture2D.GetSize)} in {nameof(MegaLabelHelper.EstimateTextSize)}.");
        }
    }

    private static Vector2 GetAutosizeImageSize(Texture2D texture) =>
        IsChantIcon(texture.ResourcePath)
            ? new Vector2(ChantIconFormatter.IconSize, ChantIconFormatter.IconSize)
            : texture.GetSize();

    private static bool IsChantIcon(string path) =>
        path == ChantIconFormatter.AttackIconPath
        || path == ChantIconFormatter.BlockIconPath
        || path == PreviousAttackIconPath;
}
