using Mirror;
using Players;

namespace Utils.EventCore.Events
{
    public class PlayerBanEvent
    {
        public Player Target { get; }
        public Player Actor { get; }
        public NetworkConnectionToClient Connection { get; }

        public PlayerBanEvent(Player target, Player actor, NetworkConnectionToClient connection)
        {
            Target = target;
            Actor = actor;
            Connection = connection;
        }
    }
}