using Mirror;
using Players;

namespace Utils.EventCore.Events
{
    /// <summary>
    /// Player join event, called upon player connection to the server and control hub creation
    /// </summary>
    public class PlayerJoinEvent
    {
        public Player Player { get; }
        public NetworkConnectionToClient Connection { get; }

        public PlayerJoinEvent(Player player, NetworkConnectionToClient connection)
        {
            Player = player;
            Connection = connection;
        }
    }
}