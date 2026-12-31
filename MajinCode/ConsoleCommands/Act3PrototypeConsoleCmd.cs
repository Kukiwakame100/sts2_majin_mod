using System.Text.Json;
using MegaCrit.Sts2.Core.Combat;
using MegaCrit.Sts2.Core.Commands;
using MegaCrit.Sts2.Core.DevConsole;
using MegaCrit.Sts2.Core.DevConsole.ConsoleCommands;
using MegaCrit.Sts2.Core.Entities.Players;
using MegaCrit.Sts2.Core.Map;
using MegaCrit.Sts2.Core.Models;
using MegaCrit.Sts2.Core.Rooms;
using MegaCrit.Sts2.Core.Runs;

namespace Majin.MajinCode.ConsoleCommands;

public sealed class Act3PrototypeConsoleCmd : AbstractConsoleCmd {
    private const string PrototypeResourceName = "Majin.testing.act3-prototypes.json";
    private static readonly JsonSerializerOptions JsonOptions = new() {
        PropertyNameCaseInsensitive = true
    };

    public override string CmdName => "majin_test";
    public override string Args => "<archetype:string>";
    public override string Description => "Starts an Act 3 boss fight with a configured Majin prototype.";
    public override bool IsNetworked => true;

    public override CmdResult Process(Player? issuingPlayer, string[] args) {
        if (args.Length != 1) {
            return new CmdResult(success: false, "Expected one archetype: chant, karma, magic, regen, or zeroCost.");
        }

        if (!RunManager.Instance.IsInProgress || issuingPlayer is null) {
            return new CmdResult(success: false, "Start a run before loading an Act 3 prototype.");
        }

        if (CombatManager.Instance.IsInProgress) {
            return new CmdResult(success: false, "Load an Act 3 prototype outside of combat.");
        }

        var runState = RunManager.Instance.DebugOnlyGetState();
        if (runState is null) {
            return new CmdResult(success: false, "The active run state is unavailable.");
        }

        var prototypes = LoadPrototypes();
        if (prototypes is null) {
            return new CmdResult(success: false, "Could not read the embedded Act 3 prototype definitions.");
        }

        Prototype? prototype = null;
        var archetypeName = "";
        foreach (var pair in prototypes.Archetypes) {
            if (!string.Equals(pair.Key, args[0], StringComparison.OrdinalIgnoreCase)) {
                continue;
            }

            archetypeName = pair.Key;
            prototype = pair.Value;
            break;
        }

        if (prototype is null) {
            var available = string.Join(", ", prototypes.Archetypes.Keys);
            return new CmdResult(success: false, $"Unknown archetype '{args[0]}'. Available: {available}.");
        }

        if (prototype.Deck.Count == 0 || prototype.Relics.Count == 0) {
            return new CmdResult(success: false, $"The '{archetypeName}' prototype has no configured deck or relics yet.");
        }

        if (prototypes.Act != 3) {
            return new CmdResult(success: false, $"Prototype file targets Act {prototypes.Act}, not Act 3.");
        }

        var cardModels = new List<(CardModel Model, CardEntry Entry)>();
        foreach (var entry in prototype.Deck) {
            if (entry.Copies < 1 || entry.UpgradedCopies < 0 || entry.UpgradedCopies > entry.Copies) {
                return new CmdResult(success: false, $"Invalid copy counts for card '{entry.CardClass}'.");
            }

            var model = ModelDb.AllCards.FirstOrDefault(card => card.GetType().Name == entry.CardClass);
            if (model is null) {
                return new CmdResult(success: false, $"Card model '{entry.CardClass}' was not found.");
            }
            cardModels.Add((model, entry));
        }

        var relicModels = new List<RelicModel>();
        foreach (var entry in prototype.Relics) {
            var model = entry.Source switch {
                "Majin" => ModelDb.AllRelics.FirstOrDefault(relic => relic.GetType().Name == entry.Id),
                "BaseGame" => ModelDb.AllRelics.FirstOrDefault(
                    relic => relic.Id.Entry == entry.Name.Replace(' ', '_').ToUpperInvariant()),
                "Ancient" => ModelDb.AllRelics.FirstOrDefault(relic => relic.Id.Entry == entry.Id),
                _ => null
            };
            if (model is null) {
                var identifier = entry.Source == "BaseGame" ? entry.Name : entry.Id;
                return new CmdResult(success: false, $"Relic model '{identifier}' was not found.");
            }

            relicModels.Add(model.ToMutable());
        }

        var task = ConfigureAndStartBossFight(runState, issuingPlayer, cardModels, relicModels, prototypes.Act);
        return new CmdResult(task, success: true, $"Loaded the '{archetypeName}' prototype and started the Act 3 boss fight.");
    }

    private static PrototypeFile? LoadPrototypes() {
        using var stream = typeof(Act3PrototypeConsoleCmd).Assembly.GetManifestResourceStream(PrototypeResourceName);
        if (stream is null) {
            return null;
        }

        try {
            var prototypes = JsonSerializer.Deserialize<PrototypeFile>(stream, JsonOptions);
            return prototypes?.Archetypes is null ? null : prototypes;
        }
        catch (JsonException) {
            return null;
        }
    }

    private static async Task ConfigureAndStartBossFight(
        RunState runState,
        Player player,
        IReadOnlyList<(CardModel Model, CardEntry Entry)> cardModels,
        IReadOnlyList<RelicModel> relicModels,
        int act) {
        var oldCards = player.Deck.Cards.ToArray();
        player.Deck.Clear();
        foreach (var card in oldCards) {
            runState.RemoveCard(card);
        }

        foreach (var (model, entry) in cardModels) {
            for (var i = 0; i < entry.Copies; i++) {
                var card = runState.CreateCard(model, player);
                if (i < entry.UpgradedCopies) {
                    card.UpgradeInternal(false);
                }
                player.Deck.AddInternal(card);
            }
        }

        foreach (var relic in player.Relics.ToArray()) {
            await RelicCmd.Remove(relic);
        }
        foreach (var relic in relicModels) {
            await RelicCmd.Obtain(relic, player);
        }

        await RunManager.Instance.SetActInternal(act - 1);
        var bossEncounter = runState.Act.BossEncounter.ToMutable();
        bossEncounter.DebugRandomizeRng();
        await RunManager.Instance.EnterRoomDebug(RoomType.Boss, MapPointType.Boss, bossEncounter);
    }

    private sealed class PrototypeFile {
        public int Act { get; init; }
        public Dictionary<string, Prototype> Archetypes { get; init; } = [];
    }

    private sealed class Prototype {
        public List<CardEntry> Deck { get; init; } = [];
        public List<RelicEntry> Relics { get; init; } = [];
    }

    private sealed class CardEntry {
        public string CardClass { get; init; } = "";
        public int Copies { get; init; }
        public int UpgradedCopies { get; init; }
    }

    private sealed class RelicEntry {
        public string Source { get; init; } = "";
        public string Id { get; init; } = "";
        public string Name { get; init; } = "";
    }
}
