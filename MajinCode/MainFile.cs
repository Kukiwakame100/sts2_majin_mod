using System.Reflection;
using Godot;
using HarmonyLib;
using BaseLib.Patches.UI;
using BaseLib.Extensions;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Nodes.Screens.Shops;
using Majin.MajinCode.Cards;
using Majin.MajinCode.Character;

namespace Majin.MajinCode;

//You're recommended but not required to keep all your code in this package and all your assets in the Majin folder.
[ModInitializer(nameof(Initialize))]
public partial class MainFile : Node {
    public const string ModId = "Majin"; //Used for resource filepath
    public const string ResPath = $"res://{ModId}";

    public static MegaCrit.Sts2.Core.Logging.Logger Logger { get; } =
        new(ModId, MegaCrit.Sts2.Core.Logging.LogType.Generic);

    public static void Initialize() {
        var assembly = Assembly.GetExecutingAssembly();

        //If you want to use scripts defined in your mod for Godot scenes, uncomment the following line.
        //Godot.Bridge.ScriptManagerBridge.LookupScriptsInAssembly(assembly);

        Harmony harmony = new(ModId);

        harmony.PatchAll(assembly);
        $"{ResPath}/scenes/merchant/characters/majin_merchant.tscn"
            .RegisterSceneForConversion<NMerchantCharacter>(MajinMerchantCharacterPatch.MarkCustomCharacter);

        ExtraCombatUi.RegisterCombatUiElement(
            (combatUi, player, combatState) => {
                var existing = combatUi.FindChild("MajinChantUi", recursive: false);
                if (existing is null)
                    combatUi.AddChild(new NChantUi(player));
            });
    }
}