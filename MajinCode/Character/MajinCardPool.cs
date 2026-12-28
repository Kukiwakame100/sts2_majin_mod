using BaseLib.Abstracts;
using Majin.MajinCode.Extensions;
using Godot;

namespace Majin.MajinCode.Character;

public class MajinCardPool : CustomCardPoolModel {
    public override string Title => Majin.CharacterId; //This is not a display name.

    public override string BigEnergyIconPath => "charui/big_energy.png".ImagePath();
    public override string TextEnergyIconPath => "charui/text_energy.png".ImagePath();


    public override Color ShaderColor => MajinColorSettings.CardFrame;

    //Alternatively, leave these values at 1 and provide a custom frame image.
    /*public override Texture2D CustomFrame(CustomCardModel card)
    {
        //This will attempt to load Majin/images/cards/frame.png
        return PreloadManager.Cache.GetTexture2D("cards/frame.png".ImagePath());
    }*/

    //Color of small card icons
    public override Color DeckEntryCardColor => new("ffffff");

    public override bool IsColorless => false;
}