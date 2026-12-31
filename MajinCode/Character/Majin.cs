using BaseLib.Abstracts;
using BaseLib.Utils.NodeFactories;
using Majin.MajinCode.Extensions;
using Majin.MajinCode.Relics;
using Godot;
using Majin.MajinCode.Cards.Ancient;
using Majin.MajinCode.Cards.Basic;
using Majin.MajinCode.Cards.Common;
using Majin.MajinCode.Cards.Rare;
using Majin.MajinCode.Cards.Uncommon;
using MegaCrit.Sts2.Core.Entities.Characters;
using MegaCrit.Sts2.Core.Modding;
using MegaCrit.Sts2.Core.Models;

namespace Majin.MajinCode.Character;

public class Majin : PlaceholderCharacterModel {
    public const string CharacterId = "Majin";

    public static readonly Color Color = new("705b67");

    public override Color NameColor => Color;
    public override CharacterGender Gender => CharacterGender.Masculine;
    public override int StartingHp => 80;

    public override IEnumerable<CardModel> StartingDeck => [
        ModelDb.Card<StrikeMajin>(),
        ModelDb.Card<StrikeMajin>(),
        ModelDb.Card<StrikeMajin>(),
        ModelDb.Card<StrikeMajin>(),
        ModelDb.Card<StrikeMajin>(),
        ModelDb.Card<DefendMajin>(),
        ModelDb.Card<DefendMajin>(),
        ModelDb.Card<DefendMajin>(),
        ModelDb.Card<DefendMajin>(),
        ModelDb.Card<DemonicRoar>(),
    ];

    public override IReadOnlyList<RelicModel> StartingRelics => [
        ModelDb.Relic<HairBand>(),
    ];

    public override CardPoolModel CardPool => ModelDb.CardPool<MajinCardPool>();
    public override RelicPoolModel RelicPool => ModelDb.RelicPool<MajinRelicPool>();
    public override PotionPoolModel PotionPool => ModelDb.PotionPool<MajinPotionPool>();
    public override string CustomEnergyCounterPath =>
        $"{MainFile.ResPath}/scenes/combat/majin_energy_counter.tscn";

    /*  PlaceholderCharacterModel will utilize placeholder basegame assets for most of your character assets until you
        override all the other methods that define those assets.
        These are just some of the simplest assets, given some placeholders to differentiate your character with.
        You don't have to, but you're suggested to rename these images. */
    public override Control CustomIcon {
        get {
            var icon = NodeFactory<Control>.CreateFromResource(CustomIconTexturePath);
            icon.SetAnchorsAndOffsetsPreset(Control.LayoutPreset.FullRect);
            return icon;
        }
    }

    public override string CustomIconTexturePath => "character_icon_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectIconPath => "char_select_char_name.png".CharacterUiPath();
    public override string CustomCharacterSelectLockedIconPath => "char_select_char_name_locked.png".CharacterUiPath();
    public override string CustomMapMarkerPath => "res://images/packed/map/icons/map_marker_ironclad.png";
    public override string CustomCharacterSelectBg =>
        $"{MainFile.ResPath}/scenes/screens/char_select/char_select_bg_majin.tscn";
    public override string CustomVisualPath =>
        $"{MainFile.ResPath}/scenes/creature_visuals/majin_combat.tscn";
    public override string CustomRestSiteAnimPath =>
        $"{MainFile.ResPath}/scenes/creature_visuals/majin_rest.tscn";
}