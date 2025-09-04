using Players.PlayerCore;
using Utils.Attributes;
using Utils.Enums;
using Utils.EventCore.Events;
using Utils.Logging;

namespace Utils.EventCore
{
    public class EventCore
    {
        [ServerEvent(ServerEventType.PlayerJoin)]
        public void OnPlayerJoin(PlayerJoinEvent playerJoinEvent)
        {
            Logger.Instance.LogInfo($"Welcome to the server {playerJoinEvent.Player.Name}!");
        }

        [ServerEvent(ServerEventType.PlayerKicked)]
        public void OnPlayerKicked(PlayerKickEvent playerKickEvent)
        {
            if (playerKickEvent.Actor.HasPermission(PlayerPerms.KickPlayer))
            {
                Logger.Instance.LogInfo($"Player {playerKickEvent.Target.Name} has been kicked from the server by {playerKickEvent.Actor.Name}");
            }
        }

        [ServerEvent(ServerEventType.PlayerLeave)]
        public void OnPlayerLeave(PlayerLeaveEvent playerLeaveEvent)
        {
            Logger.Instance.LogInfo($"Player: {playerLeaveEvent.Player.Name} has disconnected from the server");
        }

        [ServerEvent(ServerEventType.PlayerLaunched)]
        public void OnPlayerLaunched(PlayerLaunchedEvent playerLaunchedEvent)
        {
            
        }
    }
}