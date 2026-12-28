using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using BaseLib.Utils;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Potions;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.HoverTips;
using MegaCrit.Sts2.Core.Localization.DynamicVars;
using MegaCrit.Sts2.Core.Models;

namespace Majin.MajinCode.Potions;

public class DominationSoup : MajinPotion {
    public override PotionRarity Rarity => PotionRarity.Rare;
    public override PotionUsage Usage => PotionUsage.CombatOnly;
    public override TargetType TargetType => TargetType.AnyPlayer;

    protected override IEnumerable<DynamicVar> CanonicalVars => [
        new CardsVar(4),
        new EnergyVar(2),
        new DynamicVar("Karma", 1)
    ];

    public override IEnumerable<IHoverTip> ExtraHoverTips =>
        [HoverTipFactory.FromPower<KarmaPower>(), HoverTipFactory.ForEnergy(this)];

    protected override async Task OnUse(PlayerChoiceContext choiceContext, Creature? target) {
        var targetCreature = target ?? throw new ArgumentNullException(nameof(target));
        PotionModel.AssertValidForTargetedPotion(targetCreature);
        var player = targetCreature.Player ??
            throw new InvalidOperationException("DominationSoup requires a player target.");

        await CardPileCmd.Draw(choiceContext, DynamicVars.Cards.IntValue, player);
        await PlayerCmd.GainEnergy(DynamicVars.Energy.IntValue, player);
        await KarmaPower.Gain(
            choiceContext, player.Creature, DynamicVars["Karma"].IntValue, null);
    }
}
