using VanillaCommands.Core;
using VanillaCommands.Util;

namespace VanillaCommands.Functions
{
    public class Time
    {
        private static readonly Dictionary<string, int> Named = new(StringComparer.OrdinalIgnoreCase)
        {
            ["day"] = 1000, ["noon"] = 6000, ["sunset"] = 12000, ["night"] = 13000, ["midnight"] = 18000, ["sunrise"] = 23000,
        };

        public static void Action(CommandContext ctx, ArgReader args)
        {
            var state = WorldState.Of(ctx.World);
            var mode = args.Choice("mode", "add", "set", "query");

            switch (mode)
            {
                case "add":
                    int amount = args.Int("amount", 0);
                    args.End();
                    state.SetTime(state.Time + amount);
                    ctx.Reply($"Added {amount} to the time");
                    break;

                case "set":
                    var token = args.Next("time");
                    args.End();
                    if (!Named.TryGetValue(token, out var time) && (!int.TryParse(token, out time) || time < 0))
                    {
                        throw new CommandException($"\"{token}\" is not a valid time. Expected a number or: {string.Join(" | ", Named.Keys)}");
                    }
                    // Vanilla keeps the day counter when setting the time of day.
                    state.SetTime(state.Time / 24000 * 24000 + time);
                    ctx.Reply($"Set the time to {time}");
                    break;

                case "query":
                    var what = args.Choice("time", "daytime", "gametime", "day");
                    args.End();
                    long now = state.Time;
                    long value = what switch { "daytime" => now % 24000, "day" => now / 24000, _ => now };
                    ctx.Reply($"Time is {value}");
                    break;
            }
        }
    }

    public class WeatherCommand
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            var state = WorldState.Of(ctx.World);
            var type = args.Choice("type", "clear", "rain", "thunder", "query");

            if (type == "query")
            {
                args.End();
                ctx.Reply($"Weather state is: {state.Weather.ToString().ToLowerInvariant()}");
                return;
            }

            int duration = args.HasNext ? args.Int("duration", 1, 1000000) : 0;
            args.End();

            var weather = type switch { "rain" => Weather.Rain, "thunder" => Weather.Thunder, _ => Weather.Clear };
            state.SetWeather(weather, duration);
            ctx.Reply(weather switch
            {
                Weather.Rain => "Changing to rainy weather",
                Weather.Thunder => "Changing to rain and thunder",
                _ => "Changing to clear weather",
            });
        }
    }

    public class Gamerule
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            if (!args.HasNext)
            {
                ctx.Reply(string.Join(", ", GameRules.All.Select(r => $"{r.Name} = {Format(GameRules.Get(ctx.World, r))}")));
                return;
            }

            var name = args.Next("rule");
            var rule = GameRules.Find(name) ?? throw new CommandException($"Unknown game rule: {name}");

            if (!args.HasNext)
            {
                ctx.Reply($"{rule.Name} = {Format(GameRules.Get(ctx.World, rule))}");
                return;
            }

            object value = rule.IsBool ? args.Bool("value") : args.Int("value", 0);
            args.End();

            GameRules.Set(ctx.World, rule.Name, value);
            ctx.Reply($"Game rule {rule.Name} has been updated to {Format(value)}");
        }

        private static string Format(object value) => value is bool b ? (b ? "true" : "false") : value.ToString() ?? "";
    }
}
