using System.Numerics;
using DaemonMC;
using DaemonMC.Level;

namespace VanillaCommands.Core
{
    public sealed record CommandContext(Player Sender, Target? Executor, World World, Vector3 Position, Vector2 Rotation, bool AnchorEyes = false)
    {
        public static CommandContext From(Player player)
        {
            return new CommandContext(player, new Target(player), player.CurrentWorld, Target.FeetOf(player), player.Rotation);
        }

        public string ExecutorName => Executor?.Name ?? Sender.Username;

        public void Reply(string message) => Sender.SendMessage(message);

        public Player ExecutorPlayer()
        {
            return Executor?.Player ?? throw new CommandException("This command needs a player target when run by a non-player entity");
        }
    }
}
