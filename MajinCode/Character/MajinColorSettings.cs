using Godot;
using Majin.MajinCode.Extensions;

namespace Majin.MajinCode.Character;

internal static class MajinColorSettings {
    public static readonly Color CardFrame = new("511a91");
    public static readonly Vector3 CardCostIcon = new Vector3(0.67f, 1, 3);
    public static readonly Color TextEnergyIcon = new Color(0, 0, 0);
}
internal static class MajinTextEnergyIcon {
    private static string? _generatedPath;

    public static string GetPath() {
        if (_generatedPath is not null)
            return _generatedPath;

        var imagePath = "charui/text_energy.png".ImagePath();
        var image = Image.LoadFromFile(imagePath);
        if (image.IsEmpty())
            throw new InvalidOperationException($"Failed to load the text energy icon at '{imagePath}'.");

        var tint = MajinColorSettings.TextEnergyIcon;
        for (var y = 0; y < image.GetHeight(); y++) {
            for (var x = 0; x < image.GetWidth(); x++) {
                var pixel = image.GetPixel(x, y);
                if (pixel.A <= 0f)
                    continue;

                image.SetPixel(x, y, Color.FromHsv(tint.H, tint.S, pixel.V * tint.V, pixel.A));
            }
        }

        const string outputPath = "user://majin_text_energy_icon.png";
        var error = image.SavePng(outputPath);
        if (error != Error.Ok)
            throw new IOException($"Failed to save the tinted text energy icon: {error}.");

        _generatedPath = outputPath;
        return _generatedPath;
    }
}
