using DaemonMC;
using DaemonMC.Utils.Game;
using DaemonMC.Utils.Text;

namespace VanillaCommands.Core
{
    public delegate void CommandHandler(CommandContext ctx, ArgReader args);

    public static class Dispatcher
    {
        private static readonly Dictionary<string, CommandHandler> Handlers = new(StringComparer.OrdinalIgnoreCase);

        public static void Register(string name, string description, CommandHandler handler, params List<Parameter>[] overloads)
        {
            Handlers[name] = handler;

            if (overloads.Length == 0)
            {
                overloads = new[] { new List<Parameter>() };
            }

            foreach (var overload in overloads)
            {
                CommandManager.Register(new Command(name, description, 0, overload), _ => { });
            }
        }

        public static void UnregisterAll()
        {
            foreach (var name in Handlers.Keys)
            {
                CommandManager.Unregister(name);
            }
            Handlers.Clear();
        }

        public static bool Handles(string commandName) => Handlers.ContainsKey(commandName);

        public static void Execute(CommandContext ctx, string line)
        {
            line = line.Trim().TrimStart('/');
            var space = line.IndexOf(' ');
            var name = space < 0 ? line : line[..space];
            var rest = space < 0 ? "" : line[(space + 1)..];

            if (!Handlers.TryGetValue(name, out var handler))
            {
                throw new CommandException($"Unknown command: {name}. Please check that the command exists and that you have permission to use it.");
            }

            handler(ctx, new ArgReader(rest));
        }

        public static void Run(Player player, string line)
        {
            try
            {
                Execute(CommandContext.From(player), line);
            }
            catch (CommandException e)
            {
                player.SendMessage("§c" + e.Message);
            }
            catch (Exception e)
            {
                Log.error($"[VanillaCommands] {line} failed: {e}");
                player.SendMessage("§cAn internal error occurred while running this command. See the server log.");
            }
        }
    }
}
