using DaemonMC;
using VanillaCommands.Core;
using VanillaCommands.Util;

namespace VanillaCommands.Functions
{
    public class Gamemode
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            int mode = GameModes.Parse(args.Next("gameMode"));
            var targets = args.HasNext ? args.Players(ctx, "player") : new List<Player> { ctx.ExecutorPlayer() };
            args.End();

            var name = GameModes.Name(mode);
            foreach (var target in targets)
            {
                target.SetGameMode(mode);

                if (target == ctx.Sender)
                {
                    ctx.Reply($"Set own game mode to {name}");
                }
                else
                {
                    ctx.Reply($"Set {target.Username}'s game mode to {name}");
                    target.SendMessage($"Your game mode has been updated to {name}");
                }
            }
        }
    }
}
