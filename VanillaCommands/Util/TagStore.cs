using VanillaCommands.Core;

namespace VanillaCommands.Util
{
    public static class TagStore //todo tags
    {
        private static readonly Dictionary<string, HashSet<string>> Tags = new();

        public static IReadOnlyCollection<string> Get(Target target)
        {
            lock (Tags)
            {
                return Tags.TryGetValue(target.Key, out var set) ? set.ToList() : new List<string>();
            }
        }

        public static bool Add(Target target, string tag)
        {
            lock (Tags)
            {
                if (!Tags.TryGetValue(target.Key, out var set))
                {
                    Tags[target.Key] = set = new HashSet<string>();
                }
                return set.Add(tag);
            }
        }

        public static bool Remove(Target target, string tag)
        {
            lock (Tags)
            {
                return Tags.TryGetValue(target.Key, out var set) && set.Remove(tag);
            }
        }
    }
}
