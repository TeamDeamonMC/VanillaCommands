using DaemonMC.Level;
using DaemonMC.Network.Bedrock;
using DaemonMC.Utils.Game;

namespace VanillaCommands.Util
{
    public static class GameRules
    {
        public sealed record Definition(string Name, object Default)
        {
            public bool IsBool => Default is bool;
        }

        public static readonly Definition[] All =
        {
            new("commandblockoutput", true),
            new("commandblocksenabled", true),
            new("dodaylightcycle", true),
            new("doentitydrops", true),
            new("dofiretick", true),
            new("doimmediaterespawn", false),
            new("doinsomnia", true),
            new("dolimitedcrafting", false),
            new("domobloot", true),
            new("domobspawning", true),
            new("dotiledrops", true),
            new("doweathercycle", true),
            new("drowningdamage", true),
            new("falldamage", true),
            new("firedamage", true),
            new("freezedamage", true),
            new("functioncommandlimit", 10000),
            new("keepinventory", false),
            new("locatorbar", true),
            new("maxcommandchainlength", 65535),
            new("mobgriefing", true),
            new("naturalregeneration", true),
            new("playerssleepingpercentage", 100),
            new("projectilescanbreakblocks", true),
            new("pvp", true),
            new("randomtickspeed", 1),
            new("recipesunlock", true),
            new("respawnblocksexplode", true),
            new("sendcommandfeedback", true),
            new("showbordereffect", true),
            new("showcoordinates", false),
            new("showdaysplayed", false),
            new("showdeathmessages", true),
            new("showrecipemessages", true),
            new("showtags", true),
            new("spawnradius", 5),
            new("tntexplodes", true),
            new("tntexplosiondropdecay", false),
        };

        public static Definition? Find(string name) => All.FirstOrDefault(d => d.Name.Equals(name, StringComparison.OrdinalIgnoreCase));

        public static object Get(World world, Definition rule)
        {
            var key = KeyOf(world, rule.Name);
            return key != null ? world.GameRules[key].Value : rule.Default;
        }

        public static bool GetBool(World world, string name)
        {
            var rule = Find(name)!;
            return Get(world, rule) is bool b ? b : (bool)rule.Default;
        }

        public static void Set(World world, string name, object value)
        {
            if (name.Equals("dodaylightcycle", StringComparison.OrdinalIgnoreCase))
            {
                WorldState.Of(world).BeforeDaylightCycleChange();
            }

            var key = KeyOf(world, name) ?? name.ToLowerInvariant();
            var rule = new GameRule(value);
            world.GameRules[key] = rule;

            world.Send(new GameRulesChanged { GameRules = new Dictionary<string, GameRule> { [key] = rule } });

            if (name.Equals("dodaylightcycle", StringComparison.OrdinalIgnoreCase))
            {
                WorldState.Of(world).BroadcastTime();
            }
        }

        private static string? KeyOf(World world, string name)
        {
            return world.GameRules.Keys.FirstOrDefault(k => k.Equals(name, StringComparison.OrdinalIgnoreCase));
        }
    }
}
