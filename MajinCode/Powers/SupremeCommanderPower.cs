using System.Threading.Tasks;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.Entities.Creatures;
using MegaCrit.Sts2.Core.Entities.Powers;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models;

namespace Majin.MajinCode.Powers;

public class SupremeCommanderPower() : MajinPower {
    public override PowerType Type => PowerType.Buff;
    public override PowerStackType StackType => PowerStackType.Counter;

    public override Task AfterPowerAmountChanged(
        PlayerChoiceContext choiceContext,
        PowerModel power,
        decimal amount,
        Creature? applier,
        CardModel? cardSource) {
        if (power is SupremeCommanderPower && amount > 0m &&
            Owner.Player is { } player) {
            foreach (var card in PileType.Hand.GetPile(player).Cards)
                card.UpdateDynamicVarPreview(
                    CardPreviewMode.Normal, null, card.DynamicVars);
            return Task.CompletedTask;
        }

        if (power is not MagicPower || power.Owner != Owner || amount <= 0m ||
            cardSource?.Owner.Creature != Owner)
            return Task.CompletedTask;

        return PowerCmd.Apply<MagicPower>(
            choiceContext, Owner, Amount, Owner, null);
    }
}
