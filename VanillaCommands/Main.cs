using DaemonMC;
using DaemonMC.Network.Bedrock;
using DaemonMC.Plugin;
using DaemonMC.Plugin.Events;
using VanillaCommands.Core;
using VanillaCommands.Util;

namespace VanillaCommands
{
    [PluginInfo("VanillaCommands", "1.2.0")]
    public class VanillaCommands : Plugin
    {
        public override void OnLoad()
        {
            Registry.RegisterCommands();
        }

        public override void OnUnload()
        {
            Dispatcher.UnregisterAll();
        }

        public override void OnPacketReceived(PacketEvent ev)
        {
            if (ev.GetPacket() is not CommandRequest request)
            {
                return;
            }

            var line = request.Command.TrimStart('/');
            var name = line.Split(' ', 2)[0];
            if (!Dispatcher.Handles(name))
            {
                return;
            }

            var endPoint = ev.GetEndPoint();
            var player = Server.OnlinePlayers.Values.FirstOrDefault(p => Equals(p.ep, endPoint));
            if (player == null || player.CurrentWorld == null)
            {
                return;
            }

            ev.Cancel();
            Dispatcher.Run(player, line);
        }

        public override void OnPlayerJoined(PlayerJoinedEvent ev)
        {
            var player = ev.GetPlayer();
            if (player.CurrentWorld != null)
            {
                WorldState.Of(player.CurrentWorld).Sync(player);
            }
        }
    }
}
