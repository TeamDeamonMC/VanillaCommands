using DaemonMC;
using DaemonMC.Network.Enumerations;
using VanillaCommands.Core;

namespace VanillaCommands.Functions
{
    public class Effect
    {
        public static readonly string[] Names =
        {
            "", "speed", "slowness", "haste", "mining_fatigue", "strength", "instant_health", "instant_damage",
            "jump_boost", "nausea", "regeneration", "resistance", "fire_resistance", "water_breathing", "invisibility",
            "blindness", "night_vision", "hunger", "weakness", "poison", "wither", "health_boost", "absorption",
            "saturation", "levitation", "fatal_poison", "conduit_power", "slow_falling", "bad_omen", "village_hero",
            "darkness", "infested", "oozing", "weaving", "wind_charged", "raid_omen", "trial_omen", "breath_of_the_nautilus"
        };

        private static readonly Dictionary<(long, Effects), int> Generations = new();

        public static void Action(CommandContext ctx, ArgReader args)
        {
            var targets = args.Players(ctx, "player");

            if (args.NextIs("clear"))
            {
                args.Next("mode");
                Effects? only = args.HasNext ? Parse(args.Next("effect")) : null;
                args.End();

                foreach (var target in targets)
                {
                    var effects = only is { } e ? new List<Effects> { e } : target.AllEffects.Keys.ToList();
                    if (effects.Count == 0 || (only != null && !target.AllEffects.ContainsKey(only.Value)))
                    {
                        ctx.Reply($"§cCouldn't take {(only != null ? Names[(int)only] : "any effects")} from {target.Username} as they do not have the effect");
                        continue;
                    }
                    foreach (var effect in effects)
                    {
                        Remove(target, effect);
                    }
                    ctx.Reply(only != null ? $"Took {Names[(int)only]} from {target.Username}" : $"Took all effects from {target.Username}");
                }
                return;
            }

            var id = Parse(args.Next("effect"));
            int seconds = 30;
            bool infinite = false;
            if (args.HasNext)
            {
                if (args.NextIs("infinite")) { args.Next("seconds"); infinite = true; }
                else seconds = args.Int("seconds", 0, 1000000);
            }
            int amplifier = args.HasNext ? args.Int("amplifier", 0, 255) : 0;
            bool hideParticles = args.HasNext && args.Bool("hideParticles");
            args.End();

            foreach (var target in targets)
            {
                if (!infinite && seconds == 0)
                {
                    if (target.AllEffects.ContainsKey(id)) Remove(target, id);
                    ctx.Reply($"Took {Names[(int)id]} from {target.Username}");
                    continue;
                }

                Apply(target, id, infinite ? -1 : seconds * 20, amplifier, !hideParticles);
                ctx.Reply(infinite
                    ? $"Gave {Names[(int)id]} * {amplifier} to {target.Username} for infinite seconds"
                    : $"Gave {Names[(int)id]} * {amplifier} to {target.Username} for {seconds} seconds");
            }
        }

        private static Effects Parse(string name)
        {
            var key = name.StartsWith("minecraft:") ? name["minecraft:".Length..] : name;
            int index = Array.FindIndex(Names, n => n.Length > 0 && n.Equals(key, StringComparison.OrdinalIgnoreCase));
            if (index < 0 && int.TryParse(key, out var numeric) && numeric > 0 && numeric < Names.Length) index = numeric;
            if (index < 0) throw new CommandException($"Unknown effect: {name}");
            return (Effects)index;
        }

        // Player.AddEffect() has no amplifier parameter and refuses to re-apply. todo when fixed
        private static void Apply(Player player, Effects effect, int durationTicks, int amplifier, bool showParticles)
        {
            player.AddEffect(effect, durationTicks, showParticles);
        }

        private static void Remove(Player player, Effects effect)
        {
            NextGeneration(player, effect);
            player.RemoveEffect(effect);
        }

        private static int NextGeneration(Player player, Effects effect)
        {
            lock (Generations)
            {
                var key = (player.EntityID, effect);
                Generations[key] = Generations.TryGetValue(key, out var g) ? g + 1 : 1;
                return Generations[key];
            }
        }
    }
}
