using DaemonMC.Network.Enumerations;
using VanillaCommands.Core;

namespace VanillaCommands.Functions
{
    public class Hud
    {
        public static readonly Dictionary<string, HudElements> Elements = new(StringComparer.OrdinalIgnoreCase)
        {
            ["paperdoll"] = HudElements.PaperDoll,
            ["armor"] = HudElements.Armor,
            ["tooltips"] = HudElements.ToolTips,
            ["touch_controls"] = HudElements.TouchControls,
            ["crosshair"] = HudElements.Crosshair,
            ["hotbar"] = HudElements.HotBar,
            ["health"] = HudElements.Health,
            ["progress_bar"] = HudElements.ProgressBar,
            ["hunger"] = HudElements.Hunger,
            ["air_bubbles"] = HudElements.AirBubbles,
            ["horse_health"] = HudElements.HorseHealth,
            ["status_effects"] = HudElements.StatusEffects,
            ["item_text"] = HudElements.ItemText,
        };

        public static void Action(CommandContext ctx, ArgReader args)
        {
            var targets = args.Players(ctx, "target");
            bool visible = args.Choice("visible", "hide", "reset") == "reset";
            var elementName = args.HasNext ? args.Next("hud_element") : "all";
            args.End();

            Dictionary<HudElements, bool> changes;
            if (elementName.Equals("all", StringComparison.OrdinalIgnoreCase))
            {
                changes = Elements.Values.ToDictionary(e => e, _ => visible);
            }
            else if (Elements.TryGetValue(elementName, out var element))
            {
                changes = new Dictionary<HudElements, bool> { [element] = visible };
            }
            else
            {
                throw new CommandException($"Unknown HUD element: {elementName}");
            }

            foreach (var target in targets)
            {
                target.SendHud(changes);
            }
            ctx.Reply($"Changed HUD visibility for {string.Join(", ", targets.Select(t => t.Username))}");
        }
    }
}
