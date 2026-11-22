using DaemonMC;
using DaemonMC.Network.Bedrock;
using VanillaCommands.Core;
using VanillaCommands.Util;

namespace VanillaCommands.Functions
{
    public class Say
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            var message = TextUtil.ExpandSelectors(args.Rest("message"), ctx);
            Broadcast($"[{ctx.ExecutorName}] {message}");
        }

        internal static void Broadcast(string message)
        {
            foreach (var player in Server.OnlinePlayers.Values.ToList())
            {
                player.SendMessage(message);
            }
        }
    }

    public class Me
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            var message = TextUtil.ExpandSelectors(args.Rest("message"), ctx);
            Say.Broadcast($"* {ctx.ExecutorName} {message}");
        }
    }

    public class Msg
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            var targets = args.Players(ctx, "target");
            var message = TextUtil.ExpandSelectors(args.Rest("message"), ctx);

            foreach (var target in targets)
            {
                target.SendMessage($"§7§o{ctx.ExecutorName} whispers to you: {message}");
                ctx.Reply($"§7§oYou whisper to {target.Username}: {message}");
            }
        }
    }

    public class Tellraw
    {
        private const byte TextObject = 10;

        public static void Action(CommandContext ctx, ArgReader args)
        {
            var targets = args.Players(ctx, "target");
            var json = TextUtil.ResolveRawText(args.Rest("raw json message"), ctx);

            foreach (var target in targets)
            {
                target.Send(new TextMessage { MessageType = TextObject, Message = json });
            }
        }
    }

    public class ListCommand
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            args.End();
            var players = Server.OnlinePlayers.Values.ToList();
            var max = global::DaemonMC.DaemonMC.MaxOnline;
            ctx.Reply($"There are {players.Count}/{max} players online:");
            ctx.Reply(string.Join(", ", players.Select(p => p.Username)));
        }
    }

    public class Kick
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            var token = args.Next("name");
            var reason = args.HasNext ? args.Rest("reason") : "";

            var targets = Selector.Resolve(token, ctx).Where(t => t.IsPlayer).Select(t => t.Player!).ToList();
            if (targets.Count == 0)
            {
                throw new CommandException($"Could not find player {token}");
            }

            foreach (var target in targets)
            {
                target.Kick(reason.Length > 0 ? reason : "You were kicked from the game");
                ctx.Reply(reason.Length > 0 ? $"Kicked {target.Username} from the game: '{reason}'" : $"Kicked {target.Username} from the game");
            }
        }
    }

    public class Setmaxplayers
    {
        public static void Action(CommandContext ctx, ArgReader args)
        {
            int max = args.Int("maxPlayers", 1, 30);
            args.End();

            global::DaemonMC.DaemonMC.MaxOnline = max.ToString();
            ctx.Reply($"Set max players to {max}.");
        }
    }
}
