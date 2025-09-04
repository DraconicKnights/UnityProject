using Mirror;
using Players;

namespace Utils.EventCore.Events
{
    /// <summary>
    /// Player leave event called upon players disconnecting from the server
    /// </summary>
    public class PlayerLeaveEvent
    {
        public Player Player { get; }
        public NetworkConnectionToClient Connection { get; }

        public PlayerLeaveEvent(Player player, NetworkConnectionToClient connection)
        {
            Player = player;
            Connection = connection;
        }
    }
}