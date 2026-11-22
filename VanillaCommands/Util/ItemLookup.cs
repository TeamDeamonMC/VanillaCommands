using DaemonMC.Items;

namespace VanillaCommands.Util
{
    public static class ItemLookup
    {
        public const string AirName = "minecraft:air";

        public static Item? Find(string id)
        {
            return ItemPalette.GetItem(id) ?? (id.Contains(':') ? null : ItemPalette.GetItem("minecraft:" + id));
        }

        public static Item Air() => new DaemonMC.Items.VanillaItems.Air();

        public static bool IsAir(Item? item) => item == null || item.Name == AirName || item.Count == 0;

        public static string ShortName(Item item) => item.Name.StartsWith("minecraft:") ? item.Name["minecraft:".Length..] : item.Name;
    }
}
