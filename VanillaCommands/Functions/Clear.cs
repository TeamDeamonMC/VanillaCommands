using DaemonMC;
using VanillaCommands.Parameters;

namespace VanillaCommands.Functions
{
    public class Clear
    {
        public static void Action(CommandAction action)
        {
            var targets = PlayerParameter.Get(action, 0);
            var item = ItemParameter.Get(action, 1);
            var data = IntParameter.Get(action, 2); // ??
            var maxCount = IntParameter.Get(action, 3); // todo

            foreach (var target in targets)
            {
                target.Inventory.Clear(item);
            }

            if (targets.Count() > 0)
            {
                action.Player.SendMessage($"Cleared the inventory of {string.Join(", ", targets.Select(i => i.Username))}");
            }
        }
    }
}
