using System.Text.RegularExpressions;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using VanillaCommands.Core;

namespace VanillaCommands.Util
{
    public static class TextUtil
    {
        private static readonly Regex SelectorPattern = new(@"@[aeprsn](\[[^\]]*\])?", RegexOptions.Compiled);

        public static string ExpandSelectors(string message, CommandContext ctx)
        {
            return SelectorPattern.Replace(message, m =>
            {
                try
                {
                    var targets = Selector.Resolve(m.Value, ctx);
                    return targets.Count == 0 ? m.Value : string.Join(", ", targets.Select(t => t.Name));
                }
                catch (CommandException)
                {
                    return m.Value;
                }
            });
        }

        public static string ResolveRawText(string json, CommandContext ctx)
        {
            JObject root;
            try
            {
                root = JObject.Parse(json);
            }
            catch (JsonException e)
            {
                throw new CommandException($"Invalid JSON: {e.Message}");
            }

            if (root["rawtext"] is not JArray)
            {
                throw new CommandException("Invalid raw text: expected an object with a \"rawtext\" array");
            }

            Resolve(root, ctx);
            return root.ToString(Formatting.None);
        }

        private static void Resolve(JToken token, CommandContext ctx)
        {
            switch (token)
            {
                case JObject obj:
                    if (obj["selector"] is JValue selector)
                    {
                        var names = Selector.Resolve(selector.ToString(), ctx).Select(t => t.Name);
                        obj.Remove("selector");
                        obj["text"] = string.Join(", ", names);
                    }
                    if (obj.ContainsKey("score"))
                    {
                        throw new CommandException("Raw text \"score\" components need scoreboard support, which DaemonMC doesn't have yet");
                    }
                    foreach (var property in obj.Properties().ToList())
                    {
                        Resolve(property.Value, ctx);
                    }
                    break;
                case JArray array:
                    foreach (var item in array)
                    {
                        Resolve(item, ctx);
                    }
                    break;
            }
        }

        public static string JoinNames(IEnumerable<Target> targets) => string.Join(", ", targets.Select(t => t.Name));
    }
}
