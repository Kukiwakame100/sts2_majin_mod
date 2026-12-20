using System.Collections.Generic;
using BaseLib.Patches.Content;
using MegaCrit.Sts2.Core.Entities.Cards;

namespace Majin.MajinCode.Cards;

public enum ChantStep {
    Attack,
    Block
}

public static class ChantEnums {
    [CustomEnum("Chant")]
    public static CardKeyword Chant;

    [CustomEnum("ChantPile")]
    public static PileType ChantPile;
}
