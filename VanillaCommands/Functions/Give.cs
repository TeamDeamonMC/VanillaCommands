using DaemonMC;
using VanillaCommands.Parameters;

namespace VanillaCommands.Functions
{
    public class Give
    {
        public static void Action(CommandAction action)
        {
            var targets = PlayerParameter.Get(action, 0);
            var item = ItemParameter.Get(action, 1);
            var count = IntParameter.Get(action, 2);
            var data = IntParameter.Get(action, 3); //is this even still used? legacy item metadata
            var json = action.Data[4]; //poitless rn

            if (item == null)
            {
                return;
            }

            if (count != 0)
            {
                item.Count = (ushort)count;
            }

            foreach (var target in targets)
            {
                target.Inventory.Add(item);
            }

            if (targets.Count() > 0)
            {
                action.Player.SendMessage($"Gave {string.Join(", ", targets.Select(i => i.Username))} * {item.Count} to {action.Data[0].ToString()}");
            }
        }
    }
}
