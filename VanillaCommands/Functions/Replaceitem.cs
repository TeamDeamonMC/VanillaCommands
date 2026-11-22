using DaemonMC.Utils.Game;
using VanillaCommands.Core;
using VanillaCommands.Util;

namespace VanillaCommands.Functions
{
    public class Replaceitem
    {
        public static readonly string[] SlotTypes =
        {
            "slot.hotbar", "slot.inventory", "slot.weapon.mainhand",
            "slot.armor.head", "slot.armor.chest", "slot.armor.legs", "slot.armor.feet"
        };

        public static void Action(CommandContext ctx, ArgReader args)
        {
            if (args.Choice("mode", "entity", "block") == "block")
            {
                throw new CommandException("replaceitem block is not supported: DaemonMC has no block container (chest, barrel...) API yet");
            }

            var targets = args.Targets(ctx, "target");
            var slotType = args.Choice("slotType", SlotTypes);
            int slotId = args.Int("slotId", 0);
            bool keep = false;
            if (args.NextIs("destroy", "keep"))
            {
                keep = args.Next("oldItemHandling").Equals("keep", StringComparison.OrdinalIgnoreCase);
            }
            var item = args.Item("itemName");
            int amount = args.HasNext ? args.Int("amount", 1, 64) : 1;
            int data = args.HasNext ? args.Int("data", 0, 32767) : 0;
            if (args.HasNext) args.Rest("components");

            foreach (var target in targets)
            {
                if (target.Player == null)
                {
                    ctx.Reply($"§c{target.Name}: only players are supported");
                    continue;
                }

                var inventory = target.Player.Inventory;
                var stack = item.Clone();
                stack.Count = (ushort)amount;
                if (data > 0) stack.Aux = data;

                ContainerId container = ContainerId.Inventory;
                byte slot;
                switch (slotType)
                {
                    case "slot.hotbar":
                        if (slotId > 8) throw new CommandException("slot.hotbar slotId must be between 0 and 8");
                        slot = (byte)slotId;
                        break;
                    case "slot.inventory":
                        if (slotId > 26) throw new CommandException("slot.inventory slotId must be between 0 and 26");
                        slot = (byte)(9 + slotId);
                        break;
                    case "slot.weapon.mainhand":
                        slot = inventory.HandSlot;
                        break;
                    default:
                        container = ContainerId.Armor;
                        slot = (byte)Array.IndexOf(new[] { "slot.armor.head", "slot.armor.chest", "slot.armor.legs", "slot.armor.feet" }, slotType);
                        break;
                }

                var current = container == ContainerId.Armor
                    ? new[] { inventory.Head, inventory.Chest, inventory.Legs, inventory.Feets }[slot]
                    : inventory.Get(slot);

                if (keep && !ItemLookup.IsAir(current))
                {
                    ctx.Reply($"§cCould not replace slot {slotType} {slotId} for {target.Name}: slot is not empty");
                    continue;
                }

                inventory.Set(container, slot, stack);
                ctx.Reply($"Replaced {slotType} slot {slotId} of {target.Name} with {ItemLookup.ShortName(item)} * {amount}");
            }
        }
    }
}
