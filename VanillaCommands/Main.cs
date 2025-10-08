using DaemonMC.Plugin;

namespace VanillaCommands
{
    [PluginInfo("VanillaCommands", "1.0.0")]
    public class VanillaCommands : Plugin
    {
        public override void OnLoad()
        {
            Registry.RegisterCommands();
        }
    }
}
