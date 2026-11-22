using VanillaCommands.Core;

namespace VanillaCommands.Util
{
    public static class GameModes
    {
        public static readonly string[] Names = { "survival", "creative", "adventure", "spectator", "default", "s", "c", "a", "d" };

        public static int Parse(string value)
        {
            return value.ToLowerInvariant() switch
            {
                "0" or "s" or "survival" => 0,
                "1" or "c" or "creative" => 1,
                "2" or "a" or "adventure" => 2,
                "6" or "spectator" => 6,
                "5" or "d" or "default" => global::DaemonMC.DaemonMC.GameMode,
                _ => throw new CommandException($"Unknown game mode: {value}"),
            };
        }

        public static string Name(int mode)
        {
            return mode switch
            {
                0 => "Survival",
                1 => "Creative",
                2 => "Adventure",
                6 => "Spectator",
                _ => mode.ToString(),
            };
        }
    }
}
