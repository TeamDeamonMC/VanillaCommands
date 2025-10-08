using DaemonMC;
using DaemonMC.Blocks;
using DaemonMC.Items;

namespace VanillaCommands.Parameters
{
    public class ItemParameter
    {
        public static Item? Get(CommandAction action, int index)
        {
            var cmdSender = action.Player;
            var currentWorld = action.Player.CurrentWorld;
            if (action.Data[index] == null)
            {
                return null;
            }
            var cmdItem = action.Data[index].ToString();

            if (cmdItem == null)
            {
                return null;
            }

            var item = ItemPalette.GetItem(cmdItem);

            if (item == null)
            {
                item = ItemPalette.GetItem($"minecraft:{cmdItem}");
            }

            if (item == null)
            {
                cmdSender.SendMessage($"Couldn't get item {cmdItem}");
            }

            return item;
        }
    }
}
