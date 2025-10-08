using DaemonMC;

namespace VanillaCommands.Parameters
{
    public class IntParameter
    {
        public static int Get(CommandAction action, int index)
        {
            if (action.Data[index] == null)
            {
                return 0;
            }
            var cmdValue = action.Data[index].ToString();

            if (!int.TryParse(cmdValue, out int value))
            {
                return 0;
            }

            return value;
        }
    }
}
