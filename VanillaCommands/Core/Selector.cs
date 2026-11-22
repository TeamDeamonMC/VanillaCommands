using System.Numerics;
using DaemonMC;
using VanillaCommands.Util;

namespace VanillaCommands.Core
{
    public static class Selector
    {
        private static readonly Random Rng = new();

        private static readonly HashSet<string> Unsupported = new(StringComparer.OrdinalIgnoreCase)
        {
            "scores", "hasitem", "family", "l", "lm", "rx", "rxm", "ry", "rym", "haspermission", "has_property"
        };

        public static List<Target> Resolve(string token, CommandContext ctx)
        {
            if (!token.StartsWith('@'))
            {
                var player = Server.OnlinePlayers.Values.FirstOrDefault(p => p.Username.Equals(token, StringComparison.OrdinalIgnoreCase));
                return player == null ? new List<Target>() : new List<Target> { new Target(player) };
            }

            if (token.Length < 2)
            {
                throw new CommandException($"Invalid selector \"{token}\"");
            }

            char kind = char.ToLowerInvariant(token[1]);
            var argText = token[2..];
            if (argText.Length > 0)
            {
                if (!argText.StartsWith('[') || !argText.EndsWith(']'))
                {
                    throw new CommandException($"Invalid selector \"{token}\"");
                }
                argText = argText[1..^1];
            }
            var args = ParseArgs(argText);

            foreach (var arg in args)
            {
                if (Unsupported.Contains(arg.Key))
                {
                    throw new CommandException($"Selector argument \"{arg.Key}\" is not supported on DaemonMC yet");
                }
            }

            bool hasType = args.Any(a => a.Key == "type");
            IEnumerable<Target> pool = kind switch
            {
                'a' or 'p' => AllPlayers(),
                'r' => hasType ? AllPlayers().Concat(AllEntities()) : AllPlayers(),
                'e' or 'n' => AllPlayers().Concat(AllEntities()),
                's' => ctx.Executor != null ? new[] { ctx.Executor } : Array.Empty<Target>(),
                _ => throw new CommandException($"Unknown selector type \"@{kind}\""),
            };

            var origin = new Vector3(
                Get(args, "x") is { } x ? ArgReader.Relative(x, ctx.Position.X) : ctx.Position.X,
                Get(args, "y") is { } y ? ArgReader.Relative(y, ctx.Position.Y) : ctx.Position.Y,
                Get(args, "z") is { } z ? ArgReader.Relative(z, ctx.Position.Z) : ctx.Position.Z);

            var list = pool.Where(t => Matches(t, args, ctx, origin)).ToList();

            int? count = Get(args, "c") is { } c ? ParseInt("c", c) : null;
            bool farthest = count < 0;
            if (count < 0) count = -count;

            switch (kind)
            {
                case 'p':
                case 'n':
                    list = list.Where(t => t.World == ctx.World).ToList();
                    list = Sort(list, origin, farthest);
                    count ??= 1;
                    break;
                case 'r':
                    list = list.OrderBy(_ => Rng.Next()).ToList();
                    count ??= 1;
                    break;
                default:
                    if (count != null)
                    {
                        list = Sort(list.Where(t => t.World == ctx.World).ToList(), origin, farthest);
                    }
                    break;
            }

            return count is { } n ? list.Take(n).ToList() : list;
        }

        private static List<Target> Sort(List<Target> list, Vector3 origin, bool farthest)
        {
            return farthest
                ? list.OrderByDescending(t => Vector3.DistanceSquared(t.Position, origin)).ToList()
                : list.OrderBy(t => Vector3.DistanceSquared(t.Position, origin)).ToList();
        }

        public static IEnumerable<Target> AllPlayers()
        {
            return Server.OnlinePlayers.Values.ToList().Where(p => p.CurrentWorld != null).Select(p => new Target(p));
        }

        public static IEnumerable<Target> AllEntities()
        {
            return Server.Levels.ToList().SelectMany(w => w.Entities.Values.ToList()).Select(e => new Target(e));
        }

        private static bool Matches(Target t, List<SelectorArg> args, CommandContext ctx, Vector3 origin)
        {
            bool positional = false;

            foreach (var arg in args)
            {
                switch (arg.Key)
                {
                    case "type":
                        if (IdEquals(t.TypeId, arg.Value) == arg.Negated) return false;
                        break;

                    case "name":
                        if (t.Name.Equals(arg.Value, StringComparison.OrdinalIgnoreCase) == arg.Negated) return false;
                        break;

                    case "tag":
                        var tags = TagStore.Get(t);
                        bool has = arg.Value.Length == 0 ? tags.Count > 0 : tags.Contains(arg.Value);
                        if (arg.Value.Length == 0) has = !has;
                        if (has == arg.Negated) return false;
                        break;

                    case "m":
                        if (t.Player == null) return arg.Negated;
                        bool sameMode = t.Player.GameMode == GameModes.Parse(arg.Value);
                        if (sameMode == arg.Negated) return false;
                        break;

                    case "r":
                    case "rm":
                    case "dx":
                    case "dy":
                    case "dz":
                        positional = true;
                        break;
                }
            }

            if (!positional)
            {
                return true;
            }

            if (t.World != ctx.World)
            {
                return false;
            }

            var pos = t.Position;
            float distance = Vector3.Distance(pos, origin);

            if (Get(args, "r") is { } r && distance > ParseFloat("r", r)) return false;
            if (Get(args, "rm") is { } rm && distance < ParseFloat("rm", rm)) return false;

            var dx = Get(args, "dx");
            var dy = Get(args, "dy");
            var dz = Get(args, "dz");
            if (dx != null || dy != null || dz != null)
            {
                var d = new Vector3(dx != null ? ParseFloat("dx", dx) : 0, dy != null ? ParseFloat("dy", dy) : 0, dz != null ? ParseFloat("dz", dz) : 0);
                var min = Vector3.Min(origin, origin + d);
                var max = Vector3.Max(origin, origin + d) + Vector3.One;
                if (pos.X < min.X || pos.Y < min.Y || pos.Z < min.Z || pos.X > max.X || pos.Y > max.Y || pos.Z > max.Z) return false;
            }

            return true;
        }

        private static bool IdEquals(string actual, string expected)
        {
            if (!expected.Contains(':')) expected = "minecraft:" + expected;
            return actual.Equals(expected, StringComparison.OrdinalIgnoreCase);
        }

        private static string? Get(List<SelectorArg> args, string key) => args.FirstOrDefault(a => a.Key == key)?.Value;

        private static int ParseInt(string key, string value)
        {
            return int.TryParse(value, out var v) ? v : throw new CommandException($"Invalid value for selector argument \"{key}\": {value}");
        }

        private static float ParseFloat(string key, string value)
        {
            return float.TryParse(value, System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out var v)
                ? v
                : throw new CommandException($"Invalid value for selector argument \"{key}\": {value}");
        }

        private sealed record SelectorArg(string Key, string Value, bool Negated);

        private static List<SelectorArg> ParseArgs(string text)
        {
            var result = new List<SelectorArg>();
            if (string.IsNullOrWhiteSpace(text)) return result;

            foreach (var part in SplitTopLevel(text, ','))
            {
                var eq = part.IndexOf('=');
                if (eq <= 0) throw new CommandException($"Invalid selector argument \"{part.Trim()}\"");

                var key = part[..eq].Trim().ToLowerInvariant();
                var value = part[(eq + 1)..].Trim();
                bool negated = value.StartsWith('!');
                if (negated) value = value[1..].Trim();
                if (value.Length >= 2 && value.StartsWith('"') && value.EndsWith('"')) value = value[1..^1];

                result.Add(new SelectorArg(key, value, negated));
            }
            return result;
        }

        internal static IEnumerable<string> SplitTopLevel(string text, char separator)
        {
            int depth = 0, start = 0;
            bool inQuote = false;
            for (int i = 0; i < text.Length; i++)
            {
                char c = text[i];
                if (c == '"') inQuote = !inQuote;
                else if (inQuote) continue;
                else if (c is '{' or '[') depth++;
                else if (c is '}' or ']') depth--;
                else if (c == separator && depth == 0)
                {
                    yield return text[start..i];
                    start = i + 1;
                }
            }
            if (start < text.Length) yield return text[start..];
        }
    }
}
