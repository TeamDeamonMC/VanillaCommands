using VanillaCommands.Core;

namespace VanillaCommands.Functions
{
    public class Give
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            var targets = args.Players(ctx, "player");
            var item = args.Item("itemName");
            int amount = args.HasNext ? args.Int("amount", 1, 32767) : 1;
            int data = args.HasNext ? args.Int("data", 0, 32767) : 0;
            bool hasComponents = args.HasNext && args.Rest("components").Length > 0;

            foreach (var target in targets)
            {
                var stack = item.Clone();
                stack.Count = (ushort)amount;
                if (data > 0)
                {
                    stack.Aux = data;
                }

                bool fits = target.Inventory.Add(stack);
                int given = amount - (fits ? 0 : stack.Count);

                foreach (var entity in targets)
                {
                    entity.Inventory.Add(item);
                }

                if (hasComponents)
                {
                    ctx.Reply("§eItem components (can_place_on, can_destroy, keep_on_death, item_lock) are ignored: DaemonMC has no item component API yet");
                }
            }
        }
    }

}