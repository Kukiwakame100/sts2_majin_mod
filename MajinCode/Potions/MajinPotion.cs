using BaseLib.Abstracts;
using BaseLib.Extensions;
using BaseLib.Utils;
using Majin.MajinCode.Character;
using Majin.MajinCode.Extensions;

namespace Majin.MajinCode.Potions;

[Pool(typeof(MajinPotionPool))]
public abstract class MajinPotion : CustomPotionModel {
    public override string? CustomPackedImagePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionImagePath();

    public override string? CustomPackedOutlinePath =>
        $"{Id.Entry.RemovePrefix().ToLowerInvariant()}.png".PotionOutlineImagePath();
}