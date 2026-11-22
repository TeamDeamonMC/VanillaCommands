using VanillaCommands.Core;
using VanillaCommands.Util;

namespace VanillaCommands.Functions
{
    public class Alwaysday
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            bool lockCycle = !args.HasNext || args.Bool("lock");
            args.End();

            GameRules.Set(ctx.World, "dodaylightcycle", !lockCycle);
            if (lockCycle)
            {
                WorldState.Of(ctx.World).SetTime(5000);
            }

            ctx.Reply(lockCycle ? "Day-Night cycle locked" : "Day-Night cycle unlocked");
        }
    }
}
