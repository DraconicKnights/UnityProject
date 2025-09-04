using Mirror;
using Players;

namespace Utils.EventCore.Events
{
    /// <summary>
    /// Player kick event, called upon a player being kicked from the server
    /// </summary>
    public class PlayerKickEvent
    {
        public Player Target { get; }
        public Player Actor { get; }
        public NetworkConnectionToClient Connection { get; }

        public PlayerKickEvent(Player target, Player actor, NetworkConnectionToClient connection)
        {
            Target = target;
            Actor = actor;
            Connection = connection;
        }
    }
}