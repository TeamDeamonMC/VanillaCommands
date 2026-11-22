using DaemonMC.Utils.Game;
using fNbt;
using VanillaCommands.Core;
using VanillaCommands.Util;

namespace VanillaCommands.Functions
{
    public class Enchant
    {
        public static readonly (string Name, int MaxLevel)[] Enchantments =
        {
            ("protection", 4), ("fire_protection", 4), ("feather_falling", 4), ("blast_protection", 4),
            ("projectile_protection", 4), ("thorns", 3), ("respiration", 3), ("depth_strider", 3),
            ("aqua_affinity", 1), ("sharpness", 5), ("smite", 5), ("bane_of_arthropods", 5),
            ("knockback", 2), ("fire_aspect", 2), ("looting", 3), ("efficiency", 5),
            ("silk_touch", 1), ("unbreaking", 3), ("fortune", 3), ("power", 5),
            ("punch", 2), ("flame", 1), ("infinity", 1), ("luck_of_the_sea", 3),
            ("lure", 3), ("frost_walker", 2), ("mending", 1), ("binding", 1),
            ("vanishing", 1), ("impaling", 5), ("riptide", 3), ("loyalty", 3),
            ("channeling", 1), ("multishot", 1), ("piercing", 4), ("quick_charge", 3),
            ("soul_speed", 3), ("swift_sneak", 3), ("wind_burst", 3), ("density", 5),
            ("breach", 4),
        };

        public static void Action(CommandContext ctx, ArgReader args)
        {
            var targets = args.Players(ctx, "player");
            var token = args.Next("enchantmentName");
            int id = Array.FindIndex(Enchantments, e => e.Name.Equals(token, StringComparison.OrdinalIgnoreCase));
            if (id < 0 && (!int.TryParse(token, out id) || id < 0 || id >= Enchantments.Length))
            {
                throw new CommandException($"Unknown enchantment: {token}");
            }
            var (name, maxLevel) = Enchantments[id];
            int level = args.HasNext ? args.Int("level", 1) : 1;
            args.End();

            if (level > maxLevel)
            {
                throw new CommandException($"{level} is higher than the maximum level of {maxLevel} supported by {name}");
            }

            foreach (var target in targets)
            {
                var inventory = target.Inventory;
                var held = inventory.GetHand();
                if (ItemLookup.IsAir(held))
                {
                    ctx.Reply($"§c{target.Username} is not holding an item");
                    continue;
                }

                var item = held.Clone();
                var data = item.Data != null ? (NbtCompound)item.Data.Clone() : new NbtCompound("");
                if (data.Get<NbtList>("ench") is not { } list)
                {
                    list = new NbtList("ench", NbtTagType.Compound);
                    data.Add(list);
                }

                foreach (var existing in list.OfType<NbtCompound>().Where(c => c.Get<NbtShort>("id")?.Value == id).ToList())
                {
                    list.Remove(existing);
                }
                list.Add(new NbtCompound { new NbtShort("id", (short)id), new NbtShort("lvl", (short)level) });

                item.Data = data;
                inventory.Set(ContainerId.Inventory, inventory.HandSlot, item);
                ctx.Reply($"Enchanting succeeded for {target.Username}");
            }
        }
    }
}
