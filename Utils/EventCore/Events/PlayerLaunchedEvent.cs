using Mirror;
using Players;

namespace Utils.EventCore.Events
{
    /// <summary>
    /// Event Call for the Player being launched
    /// </summary>
    public class PlayerLaunchedEvent
    {
        public Player Target { get; }
        public Player Actor { get; }
        public int Force { get; }
        public NetworkConnectionToClient Connection { get; }

        public PlayerLaunchedEvent(Player target, Player actor, int force, NetworkConnectionToClient connection)
        {
            Target = target;
            Actor = actor;
            Force = force;
            Connection = connection;
        }
    }
}