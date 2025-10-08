using DaemonMC;

namespace VanillaCommands.Parameters
{
    public class PlayerParameter
    {
        public static List<Player> Get(CommandAction action, int index)
        {
            List<Player> players = new List<Player>();

            var cmdSender = action.Player;
            var currentWorld = action.Player.CurrentWorld;
            if (action.Data[index] == null)
            {
                return players;
            }
            var cmdPlayer = action.Data[index].ToString();

            if (cmdPlayer == null)
            {
                return players;
            }

            if (cmdPlayer == "@a" || cmdPlayer == "@e") // all players. And entities
            {
                foreach (var target in currentWorld.OnlinePlayers)
                {
                    players.Add(target.Value);
                }
            }
            else if (cmdPlayer == "@n") // nearest entities
            {

            }
            else if (cmdPlayer == "@p") // closest player
            {

            }
            else if (cmdPlayer == "@r") // random player
            {

            }
            else if (cmdPlayer == "@s") // yourself
            {
                players.Add(cmdSender);
            }
            else
            {
                var player = Server.GetPlayer(cmdPlayer);
                if (player == null)
                {
                    cmdSender.SendMessage($"Couldn't find player {cmdPlayer}");
                    return players;
                }
                players.Add(player);
            }

            return players;
        }
    }
}
