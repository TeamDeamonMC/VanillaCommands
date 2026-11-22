using System.Globalization;
using System.Numerics;
using System.Text;
using DaemonMC;
using DaemonMC.Items;
using VanillaCommands.Util;

namespace VanillaCommands.Core
{
    public sealed class ArgReader
    {
        private readonly string _input;
        private readonly List<(string Text, int Start)> _tokens;
        private int _index;

        public ArgReader(string input)
        {
            _input = input;
            _tokens = Tokenize(input);
        }

        public bool HasNext => _index < _tokens.Count;

        public string? Peek(int offset = 0) => _index + offset < _tokens.Count ? _tokens[_index + offset].Text : null;

        public string Next(string name)
        {
            if (!HasNext) throw new CommandException($"Missing argument <{name}>");
            return _tokens[_index++].Text;
        }

        public string Rest(string name)
        {
            if (!HasNext) throw new CommandException($"Missing argument <{name}>");
            var rest = _input[_tokens[_index].Start..].Trim();
            _index = _tokens.Count;
            return rest;
        }

        public void End()
        {
            if (HasNext) throw new CommandException($"Unexpected argument \"{Peek()}\"");
        }

        public int Int(string name, int min = int.MinValue, int max = int.MaxValue)
        {
            var token = Next(name);
            if (!int.TryParse(token, NumberStyles.Integer, CultureInfo.InvariantCulture, out var value))
            {
                throw new CommandException($"\"{token}\" is not a valid whole number for <{name}>");
            }
            if (value < min || value > max)
            {
                throw new CommandException($"<{name}> must be between {min} and {max}, got {value}");
            }
            return value;
        }

        public float Float(string name)
        {
            var token = Next(name);
            if (!float.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
            {
                throw new CommandException($"\"{token}\" is not a valid number for <{name}>");
            }
            return value;
        }

        public bool Bool(string name)
        {
            var token = Next(name);
            if (token.Equals("true", StringComparison.OrdinalIgnoreCase)) return true;
            if (token.Equals("false", StringComparison.OrdinalIgnoreCase)) return false;
            throw new CommandException($"\"{token}\" is not valid for <{name}>. Expected: true | false");
        }

        public bool NextIs(params string[] options)
        {
            var token = Peek();
            return token != null && options.Any(o => o.Equals(token, StringComparison.OrdinalIgnoreCase));
        }

        public string Choice(string name, params string[] options)
        {
            var token = Next(name);
            return options.FirstOrDefault(o => o.Equals(token, StringComparison.OrdinalIgnoreCase))
                ?? throw new CommandException($"\"{token}\" is not valid for <{name}>. Expected: {string.Join(" | ", options)}");
        }

        public bool NextIsCoordinate => Peek() is { } t && IsCoordinate(t);

        public bool NextIsNumber => Peek() is { } t && float.TryParse(t, NumberStyles.Float, CultureInfo.InvariantCulture, out _);

        public static bool IsCoordinate(string token)
        {
            return token.StartsWith('~') || token.StartsWith('^') || float.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out _);
        }

        public string[] RawPosition()
        {
            return new[] { Next("x"), Next("y"), Next("z") };
        }

        public Vector3 Position(CommandContext ctx, bool centerBlocks = false)
        {
            return ResolvePosition(RawPosition(), ctx, centerBlocks);
        }

        public (int X, int Y, int Z) BlockPos(CommandContext ctx)
        {
            return ToBlock(Position(ctx));
        }

        public static (int X, int Y, int Z) ToBlock(Vector3 v)
        {
            return ((int)MathF.Floor(v.X), (int)MathF.Floor(v.Y), (int)MathF.Floor(v.Z));
        }

        public static Vector3 ResolvePosition(string[] t, CommandContext ctx, bool centerBlocks = false)
        {
            bool lx = t[0].StartsWith('^'), ly = t[1].StartsWith('^'), lz = t[2].StartsWith('^');
            if (lx || ly || lz)
            {
                if (!(lx && ly && lz))
                {
                    throw new CommandException("Cannot mix world & local coordinates (everything must either use ^ or not)");
                }
                return Local(ctx, Offset(t[0]), Offset(t[1]), Offset(t[2]));
            }
            return new Vector3(Axis(t[0], ctx.Position.X, centerBlocks), Axis(t[1], ctx.Position.Y, false), Axis(t[2], ctx.Position.Z, centerBlocks));
        }

        public static float Relative(string token, float origin)
        {
            return Axis(token, origin, false);
        }

        private static float Axis(string token, float origin, bool center)
        {
            if (token.StartsWith('~'))
            {
                return origin + Offset(token);
            }
            if (!float.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
            {
                throw new CommandException($"\"{token}\" is not a valid coordinate");
            }
            if (center && !token.Contains('.'))
            {
                value += 0.5f;
            }
            return value;
        }

        private static float Offset(string token)
        {
            var rest = token[1..];
            if (rest.Length == 0) return 0;
            if (!float.TryParse(rest, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
            {
                throw new CommandException($"\"{token}\" is not a valid coordinate");
            }
            return value;
        }

        private static Vector3 Local(CommandContext ctx, float left, float up, float forward)
        {
            const float rad = MathF.PI / 180f;
            float yaw = ctx.Rotation.Y, pitch = ctx.Rotation.X;

            float f = MathF.Cos((yaw + 90) * rad), f1 = MathF.Sin((yaw + 90) * rad);
            float f2 = MathF.Cos(-pitch * rad), f3 = MathF.Sin(-pitch * rad);
            float f4 = MathF.Cos((-pitch + 90) * rad), f5 = MathF.Sin((-pitch + 90) * rad);

            var forwardV = new Vector3(f * f2, f3, f1 * f2);
            var upV = new Vector3(f * f4, f5, f1 * f4);
            var leftV = -Vector3.Cross(forwardV, upV);

            var origin = ctx.Position;
            if (ctx.AnchorEyes && ctx.Executor?.IsPlayer == true)
            {
                origin += new Vector3(0, Target.PlayerEyeHeight, 0);
            }
            return origin + forwardV * forward + upV * up + leftV * left;
        }

        public List<Target> Targets(CommandContext ctx, string name, bool allowEmpty = false)
        {
            var targets = Selector.Resolve(Next(name), ctx);
            if (targets.Count == 0 && !allowEmpty)
            {
                throw new CommandException("No targets matched selector");
            }
            return targets;
        }

        public List<Player> Players(CommandContext ctx, string name)
        {
            var players = Targets(ctx, name).Where(t => t.IsPlayer).Select(t => t.Player!).ToList();
            if (players.Count == 0)
            {
                throw new CommandException("No targets matched selector (this argument only accepts players)");
            }
            return players;
        }

        public Item Item(string name)
        {
            var id = Next(name);
            return ItemLookup.Find(id) ?? throw new CommandException($"Unknown item: {id}");
        }

        public BlockSpec Block(string name)
        {
            var id = Next(name);
            string? states = null;

            var bracket = id.IndexOf('[');
            if (bracket > 0)
            {
                states = id[bracket..];
                id = id[..bracket];
            }
            else if (Peek() is { } next && next.StartsWith('['))
            {
                states = Next(name + "States");
            }

            return BlockSpec.Parse(id, states);
        }

        private static List<(string, int)> Tokenize(string input)
        {
            var tokens = new List<(string, int)>();
            int i = 0;

            while (i < input.Length)
            {
                if (char.IsWhiteSpace(input[i])) { i++; continue; }

                int start = i;
                var sb = new StringBuilder();

                if (input[i] == '"')
                {
                    i++;
                    while (i < input.Length && input[i] != '"')
                    {
                        if (input[i] == '\\' && i + 1 < input.Length) i++;
                        sb.Append(input[i++]);
                    }
                    i++;
                    tokens.Add((sb.ToString(), start));
                    continue;
                }

                int depth = 0;
                bool inQuote = false;
                while (i < input.Length)
                {
                    char c = input[i];
                    if (inQuote)
                    {
                        if (c == '\\' && i + 1 < input.Length) { sb.Append(c); i++; c = input[i]; }
                        else if (c == '"') inQuote = false;
                    }
                    else if (c == '"') inQuote = true;
                    else if (c is '[' or '{') depth++;
                    else if (c is ']' or '}') depth = Math.Max(0, depth - 1);
                    else if (char.IsWhiteSpace(c) && depth == 0) break;

                    sb.Append(c);
                    i++;
                }

                SplitCoordinates(sb.ToString(), start, tokens);
            }

            return tokens;
        }

        private static void SplitCoordinates(string token, int start, List<(string, int)> tokens)
        {
            if (token.Length > 1 && (token[0] == '~' || token[0] == '^') && token.IndexOfAny(new[] { '~', '^' }, 1) > 0)
            {
                int partStart = 0;
                for (int i = 1; i <= token.Length; i++)
                {
                    if (i == token.Length || token[i] == '~' || token[i] == '^')
                    {
                        tokens.Add((token[partStart..i], start + partStart));
                        partStart = i;
                    }
                }
                return;
            }
            tokens.Add((token, start));
        }
    }
}
