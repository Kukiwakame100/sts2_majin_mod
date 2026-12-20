using BaseLib.Abstracts;
using Majin.MajinCode.Extensions;
using Godot;

namespace Majin.MajinCode.Character;

public class MajinPotionPool : CustomPotionPoolModel {
    public override Color LabOutlineColor => Majin.Color;


    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();
}