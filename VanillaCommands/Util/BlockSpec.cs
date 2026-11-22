using DaemonMC.Blocks;
using VanillaCommands.Core;

namespace VanillaCommands.Util
{
    public sealed class BlockSpec
    {
        private static Dictionary<string, Type>? _types;

        public Block Block { get; }
        public IReadOnlyDictionary<string, object> SpecifiedStates { get; }

        private BlockSpec(Block block, Dictionary<string, object> specified)
        {
            Block = block;
            SpecifiedStates = specified;
        }

        public bool Matches(Block other)
        {
            if (!other.Name.Equals(Block.Name, StringComparison.OrdinalIgnoreCase)) return false;
            return SpecifiedStates.All(s => other.States.TryGetValue(s.Key, out var v) && Equals(v, s.Value));
        }

        public static Block? Create(string id)
        {
            if (!id.Contains(':')) id = "minecraft:" + id;

            _types ??= BlockPalette.blockHashes.Values
                .GroupBy(b => b.Name, StringComparer.OrdinalIgnoreCase)
                .ToDictionary(g => g.Key, g => g.First().GetType(), StringComparer.OrdinalIgnoreCase);

            return _types.TryGetValue(id, out var type) ? (Block)Activator.CreateInstance(type)! : null;
        }

        public static BlockSpec Parse(string id, string? statesToken)
        {
            var block = Create(id) ?? throw new CommandException($"Unknown block: {id}");
            var specified = new Dictionary<string, object>();

            if (!string.IsNullOrWhiteSpace(statesToken))
            {
                var inner = statesToken.Trim();
                if (!inner.StartsWith('[') || !inner.EndsWith(']'))
                {
                    throw new CommandException($"Invalid block states: {statesToken}");
                }
                inner = inner[1..^1];

                foreach (var entry in Selector.SplitTopLevel(inner, ','))
                {
                    if (string.IsNullOrWhiteSpace(entry)) continue;

                    var sep = entry.IndexOfAny(new[] { '=', ':' });
                    if (sep <= 0) throw new CommandException($"Invalid block state: {entry.Trim()}");

                    var key = Unquote(entry[..sep].Trim());
                    var rawValue = entry[(sep + 1)..].Trim();

                    if (!block.States.TryGetValue(key, out var existing))
                    {
                        throw new CommandException($"{block.Name} has no block state \"{key}\". Valid states: {string.Join(", ", block.States.Keys)}");
                    }

                    var value = Convert(key, rawValue, existing);
                    block.States[key] = value;
                    specified[key] = value;
                }

                if (!BlockPalette.blockHashes.ContainsKey(block.GetHash()))
                {
                    throw new CommandException($"Invalid block state combination for {block.Name}: {statesToken}");
                }
            }

            return new BlockSpec(block, specified);
        }

        private static object Convert(string key, string raw, object existing)
        {
            bool quoted = raw.Length >= 2 && raw.StartsWith('"') && raw.EndsWith('"');
            var text = quoted ? raw[1..^1] : raw;

            switch (existing)
            {
                case string:
                    return text;
                case byte:
                    if (text.Equals("true", StringComparison.OrdinalIgnoreCase)) return (byte)1;
                    if (text.Equals("false", StringComparison.OrdinalIgnoreCase)) return (byte)0;
                    if (byte.TryParse(text, out var b)) return b;
                    break;
                case int:
                    if (int.TryParse(text, out var i)) return i;
                    break;
            }
            throw new CommandException($"Invalid value {raw} for block state \"{key}\"");
        }

        private static string Unquote(string s) => s.Length >= 2 && s.StartsWith('"') && s.EndsWith('"') ? s[1..^1] : s;
    }
}
