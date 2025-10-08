using DaemonMC;
using DaemonMC.Utils.Game;
using VanillaCommands.Functions;

namespace VanillaCommands
{
    public class Registry
    {
        public static void RegisterCommands()
        {
            CommandManager.Register(new Command("alwaysday", "Locks and unlocks day-night cycle.", 0, new List<Parameter>() { new BoolP("lock", true) }), Alwaysday.Action);
            //CommandManager.Register(new Command("camerashake", "Applies shaking to the player's camera with a specified intensity and duration"), ability);
            CommandManager.Register(new Command("clear", "Clears items from player inventory.", 0, new List<Parameter>() { new PlayerP("player"), new ItemP("ItemName", true), new IntP("data", true), new IntP("maxCount", true) }), Clear.Action);
            CommandManager.Register(new Command("clearspawnpoint", "Removes the spawn point for a player.", 0, new List<Parameter>() { new PlayerP("player")}), Clear.Action);

            CommandManager.Register(new Command("give", "Gives an item to a player.", 0, new List<Parameter>() { new PlayerP("player"), new ItemP("ItemName"), new IntP("amount", true), new IntP("data", true), new JsonP("conponents", true) }), Give.Action);
        }
    }
}
