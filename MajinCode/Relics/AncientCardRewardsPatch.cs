using System.Threading.Tasks;
using HarmonyLib;
using Majin.MajinCode.Cards.Ancient;
using Majin.MajinCode.Cards.Common;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Nodes.CommonUi;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Models.Relics;

namespace Majin.MajinCode.Relics;

[HarmonyPatch(typeof(RelicCmd), nameof(RelicCmd.Obtain),
    typeof(RelicModel), typeof(Player), typeof(int))]
internal static class AncientCardRewardsPatch {
    private static void Postfix(
        ref Task<RelicModel> __result,
        RelicModel relic,
        Player player) {
        __result = AddAncientCardReward(__result, relic, player);
    }

    private static async Task<RelicModel> AddAncientCardReward(
        Task<RelicModel> obtainTask,
        RelicModel relic,
        Player player) {
        var obtainedRelic = await obtainTask;
        var deck = player.Piles.First(pile => pile.Type == PileType.Deck);

        if (relic is TouchOfOrobas) {
            var starterHairBand = player.Relics
                .FirstOrDefault(ownedRelic => ownedRelic is HairBand);
            if (starterHairBand is not null)
                await RelicCmd.Replace(
                    starterHairBand,
                    ModelDb.Relic<MokomokoHairBand>());
        } else if (relic is ArchaicTooth) {
            if (deck.Cards.Any(card => card is Scream))
                return obtainedRelic;

            var starterRoar = deck.Cards.OfType<DemonicRoar>().FirstOrDefault();
            if (starterRoar is not null)
                await CardCmd.TransformTo<Scream>(
                    starterRoar, CardPreviewStyle.HorizontalLayout);
        } else if (relic is Storybook &&
                   !deck.Cards.Any(card => card is Lakshmi)) {
            await CardPileCmd.Add(
                ModelDb.Card<Lakshmi>(),
                PileType.Deck,
                CardPilePosition.Bottom,
                relic,
                true);
        }

        return obtainedRelic;
    }
}
