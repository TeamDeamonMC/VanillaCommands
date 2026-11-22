using DaemonMC;
using DaemonMC.Network.Bedrock;
using VanillaCommands.Core;
using VanillaCommands.Util;

namespace VanillaCommands.Functions
{
    public class Title
    {
        private const int Clear = 0, Reset = 1, TitleType = 2, Subtitle = 3, Actionbar = 4, Times = 5;
        private const int TitleJson = 6, SubtitleJson = 7, ActionbarJson = 8;
        private static readonly Dictionary<string, (int FadeIn, int Stay, int FadeOut)> PlayerTimes = new();
        private static readonly (int, int, int) DefaultTimes = (10, 70, 20);
        public static void Action(CommandContext ctx, ArgReader args) => Run(ctx, args, raw: false);
        public static void RawAction(CommandContext ctx, ArgReader args) => Run(ctx, args, raw: true);

        private static void Run(CommandContext ctx, ArgReader args, bool raw)
        {
            var targets = args.Players(ctx, "player");
            var mode = args.Choice("mode", "clear", "reset", "title", "subtitle", "actionbar", "times");

            switch (mode)
            {
                case "clear":
                case "reset":
                    args.End();
                    foreach (var p in targets)
                    {
                        if (mode == "reset") lock (PlayerTimes) PlayerTimes.Remove(p.Username);
                        Send(p, mode == "clear" ? Clear : Reset, "");
                    }
                    ctx.Reply(mode == "clear" ? $"Cleared titles for {Names(targets)}" : $"Reset title options for {Names(targets)}");
                    return;

                case "times":
                    int fadeIn = args.Int("fadeIn", 0), stay = args.Int("stay", 0), fadeOut = args.Int("fadeOut", 0);
                    args.End();
                    foreach (var p in targets)
                    {
                        lock (PlayerTimes) PlayerTimes[p.Username] = (fadeIn, stay, fadeOut);
                        Send(p, Times, "");
                    }
                    ctx.Reply($"Changed title display times for {Names(targets)}");
                    return;
            }

            var text = raw ? TextUtil.ResolveRawText(args.Rest("raw json titleText"), ctx) : TextUtil.ExpandSelectors(args.Rest("titleText"), ctx);
            int type = mode switch
            {
                "title" => raw ? TitleJson : TitleType,
                "subtitle" => raw ? SubtitleJson : Subtitle,
                _ => raw ? ActionbarJson : Actionbar,
            };

            foreach (var p in targets)
            {
                Send(p, type, text);
            }
            ctx.Reply($"Title command successfully sent to {Names(targets)}");
        }

        private static void Send(Player player, int type, string text)
        {
            (int fadeIn, int stay, int fadeOut) times;
            lock (PlayerTimes)
            {
                times = PlayerTimes.TryGetValue(player.Username, out var t) ? t : DefaultTimes;
            }

            player.Send(new SetTitle
            {
                Type = type,
                Text = text,
                FadeIn = times.fadeIn,
                Stay = times.stay,
                FadeOut = times.fadeOut,
                XUID = player.XUID ?? ""
            });
        }

        private static string Names(List<Player> players) => string.Join(", ", players.Select(p => p.Username));
    }
}
