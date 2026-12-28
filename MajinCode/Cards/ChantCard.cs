using System.Collections.Generic;
using System.Threading.Tasks;
using Majin.MajinCode.Powers;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.Entities.Cards;
using MegaCrit.Sts2.Core.GameActions.Multiplayer;
using MegaCrit.Sts2.Core.Models.Powers;
using MegaCrit.Sts2.Core.ValueProps;

namespace Majin.MajinCode.Cards;

public abstract class ChantCard : MajinCard {
    protected ChantCard(int cost, CardType type, CardRarity rarity, TargetType target)
        : base(cost, type, rarity, target) {
    }

    protected override bool IsPlayable =>
        base.IsPlayable &&
        !ChantTracker.HasActiveChant(Owner.Creature) &&
        !ChantPile.HasChantingCard(Owner);

    public override IEnumerable<CardKeyword> CanonicalKeywords => [ChantEnums.Chant];

    public abstract IReadOnlyList<ChantStep> ChantSequence { get; }

    protected abstract Task OnChant(PlayerChoiceContext choiceContext);

    protected decimal GetSnapshottedValue(string variableName, decimal fallback) =>
        ChantTracker.GetValueSnapshot(this, variableName, fallback);

    protected async Task ApplySnapshottedBlock(string variableName) {
        var fallback = DynamicVars[variableName].BaseValue;
        var amount = GetSnapshottedValue(variableName, fallback);
        await CreatureCmd.GainBlock(
            Owner.Creature, amount, ValueProp.Unpowered, null, false);
    }

    internal async Task EnterChant(PlayerChoiceContext choiceContext) {
        if (ChantTracker.HasActiveChant(Owner.Creature) ||
            ChantPile.HasChantingCard(Owner))
            return;

        var reservedMagic = MagicPower.GetChantReservationAmount(Owner.Creature);
        var valueSnapshot = new Dictionary<string, decimal>();
        ChantTracker.Register(this, Owner, reservedMagic, valueSnapshot);
        CaptureValueSnapshot(valueSnapshot);
        SfxCmd.Play("event:/sfx/ui/enchant_shimmer", 1f);
        await MagicPower.ConsumeChantReservation(choiceContext, this);
        await PowerCmd.Apply<Majin.MajinCode.Powers.ChantPower>(
            choiceContext, Owner.Creature, 1m, Owner.Creature, this);
        if (!Owner.Creature.HasPower<ParadichlorobenzenePower>())
            await PowerCmd.Apply<ParadichlorobenzenePower>(
                choiceContext, Owner.Creature, 1m, Owner.Creature, this);
        await CardPileCmd.Add(this, ChantPile.Chant,
            CardPilePosition.Bottom, this, false);
        ChantPile.RefreshCardText(this);
        var guitarPerformancePower =
            Owner.Creature.GetPower<GuitarPerformancePower>();
        if (guitarPerformancePower is not null)
            await guitarPerformancePower.OnChantPlayed(
                choiceContext, Owner, this);
    }

    private void CaptureValueSnapshot(IDictionary<string, decimal> snapshot) {
        CaptureValue("Damage", snapshot);
        CaptureValue("Block", snapshot);
    }

    private void CaptureValue(string variableName, IDictionary<string, decimal> snapshot) {
        if (DynamicVars.TryGetValue(variableName, out var variable)) {
            variable.UpdateCardPreview(this, CardPreviewMode.Normal, null, true);
            snapshot[variableName] = variable.PreviewValue;
        }
    }

    internal void ApplyValueSnapshotToCardText() {
        foreach (var (variableName, variable) in DynamicVars) {
            if (ChantTracker.TryGetValueSnapshot(this, variableName, out var value))
                variable.PreviewValue = value;
        }

        if (DynamicVars.TryGetValue("Chant", out var chantVariable))
            chantVariable.PreviewValue = ChantTracker.GetIconValue(this);
    }

    internal async Task ActivateChant(
        PlayerChoiceContext choiceContext,
        int activationCount = 1) {

        try {
            for (var i = 0; i < activationCount; i++)
                await OnChant(choiceContext);
        }
        finally {
            try {
                await CardPileCmd.Add(this, PileType.Discard,
                    CardPilePosition.Bottom, this, true);
            }
            finally {
                ChantPile.HideCompletedCard(this);
            }
        }
    }
}
