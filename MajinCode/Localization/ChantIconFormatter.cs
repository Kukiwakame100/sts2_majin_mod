using System.Collections.Generic;
using System.Numerics;
using System.Text;
using BaseLib.Abstracts;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using SmartFormat.Core.Extensions;

namespace Majin.MajinCode.Localization;

public class ChantIconFormatter : IAutoRegisterFormatSpecifier {
    public const int IconSize = 24;
    public const string AttackIconPath =
        "res://images/atlases/intent_atlas.sprites/attack/intent_attack_3.tres";
    public const string BlockIconPath =
        "res://images/atlases/intent_atlas.sprites/defend/intent_defend_00.tres";

    private static readonly string AttackIconTag =
        $"[img width={IconSize} height={IconSize}]{AttackIconPath}[/img]";
    private static readonly string BlockIconTag =
        $"[img width={IconSize} height={IconSize}]{BlockIconPath}[/img]";

    public ChantIconFormatter() {
    }

    public string Name { get; set; } = "chantIcon";
    public bool CanAutoDetect { get; set; }

    public bool TryEvaluateFormat(IFormattingInfo formattingInfo) {
        if (!TryGetNonNegativeInteger(formattingInfo.CurrentValue, out var value)) {
            return false;
        }

        if (value.IsZero) {
            formattingInfo.Write(AttackIconTag);
            return true;
        }

        var bits = new Stack<bool>();
        while (value > BigInteger.Zero) {
            bits.Push(!value.IsEven);
            value >>= 1;
        }
        bits.Pop(); // The leading one is a sentinel; remaining bits may start with zero.

        var icons = new StringBuilder();
        while (bits.Count > 0) {
            if (icons.Length > 0) {
                icons.Append(' ');
            }

            icons.Append(bits.Pop() ? BlockIconTag : AttackIconTag);
        }

        formattingInfo.Write(icons.ToString());
        return true;
    }

    private static bool TryGetNonNegativeInteger(object? value, out BigInteger integer) {
        switch (value) {
            case DynamicVar dynamicVar:
                var previewValue = dynamicVar.PreviewValue;
                return TryGetNonNegativeInteger(
                    previewValue != 0 ? previewValue : dynamicVar.BaseValue,
                    out integer);
            case BigInteger number when number >= BigInteger.Zero:
                integer = number;
                return true;
            case byte number:
                integer = number;
                return true;
            case sbyte number when number >= 0:
                integer = number;
                return true;
            case short number when number >= 0:
                integer = number;
                return true;
            case ushort number:
                integer = number;
                return true;
            case int number when number >= 0:
                integer = number;
                return true;
            case uint number:
                integer = number;
                return true;
            case long number when number >= 0:
                integer = number;
                return true;
            case ulong number:
                integer = number;
                return true;
            case decimal number when number >= 0 && decimal.Truncate(number) == number:
                integer = new BigInteger(number);
                return true;
            case float number when float.IsFinite(number) && number >= 0 && MathF.Truncate(number) == number:
                integer = new BigInteger(number);
                return true;
            case double number when double.IsFinite(number) && number >= 0 && Math.Truncate(number) == number:
                integer = new BigInteger(number);
                return true;
            default:
                integer = BigInteger.Zero;
                return false;
        }
    }
}
