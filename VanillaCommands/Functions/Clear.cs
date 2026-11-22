using DaemonMC;
using DaemonMC.Items;
using DaemonMC.Utils.Game;
using VanillaCommands.Core;
using VanillaCommands.Util;

namespace VanillaCommands.Functions
{
    public class Clear
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            var targets = args.HasNext ? args.Players(ctx, "player") : new List<Player> { ctx.ExecutorPlayer() };
            Item? filter = args.HasNext ? args.Item("itemName") : null;
            int data = args.HasNext ? args.Int("data", -1) : -1;
            int maxCount = args.HasNext ? args.Int("maxCount", -1) : -1;
            args.End();

            foreach (var target in targets)
            {
                int removed = ClearFrom(target, filter, data, maxCount);

                if (removed == 0)
                {
                    ctx.Reply($"§cNo items were found on player {target.Username}");
                }
                else if (maxCount == 0)
                {
                    ctx.Reply($"{target.Username} has {removed} items that match the criteria");
                }
                else
                {
                    ctx.Reply($"Cleared the inventory of {target.Username}, removing {removed} items");
                }
            }
        }

        private static int ClearFrom(Player player, Item? filter, int data, int maxCount)
        {
            var inventory = player.Inventory;
            int total = 0;

            bool Matches(Item item) => !ItemLookup.IsAir(item)
                && (filter == null || item.Name.Equals(filter.Name, StringComparison.OrdinalIgnoreCase))
                && (data == -1 || item.Aux == data);

            int Take(Item item, Action<Item> set)
            {
                if (!Matches(item)) return 0;

                int take = maxCount < 0 ? item.Count : Math.Min(item.Count, maxCount - total);
                if (maxCount == 0) return item.Count;
                if (take <= 0) return 0;

                if (take >= item.Count)
                {
                    set(ItemLookup.Air());
                }
                else
                {
                    var rest = item.Clone();
                    rest.Count = (ushort)(item.Count - take);
                    set(rest);
                }
                return take;
            }

            foreach (var slot in inventory.Inventory.Keys.OrderBy(k => k).ToList())
            {
                total += Take(inventory.Get(slot), item => inventory.Set(ContainerId.Inventory, slot, item));
            }

            var armor = new[] { inventory.Head, inventory.Chest, inventory.Legs, inventory.Feets };
            for (byte i = 0; i < armor.Length; i++)
            {
                byte armorSlot = i;
                total += Take(armor[i], item => inventory.Set(ContainerId.Armor, armorSlot, item));
            }

            return total;
        }
    }
}
