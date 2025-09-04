using Manager;
using Mirror;
using Players;
using UnityEngine;
using Logger = Utils.Logging.Logger;

namespace Network
{
    /// <summary>
    /// Network handler, Deals with network related tasks for server and client sync up
    /// </summary>
    public class NetworkHandler : NetworkBehaviour
    {
        [SyncVar] float syncedHealth;
        private ControlHub ControlHub { get; set; }
        public void Initialize(ControlHub hub)
        {
            ControlHub = hub;
        }
        
        #region Command Methods

        [Command]
        public void CmdSetHealth(int id, float value)
        {
            // Only relay command to the server
            Server.Instance.ServerSetHealth(ControlHub.Player, id, value);
        }

        [Command]
        public void CmdDamage(int id, float value)
        {
            // Only relay command to the server
            Server.Instance.ServerDamagePlayer(ControlHub.Player, id, value);
        }

        [Command]
        public void CmdKickPlayer(int targetPlayerId, string reason)
        {
            // Only relay command to the server
            Server.Instance.ServerKickPlayer(ControlHub.Player, targetPlayerId, reason);
        }

        [Command]
        public void CmdPlayerSetRole(int id, Role roleValue)
        {
            // Only relay command to the server
            Server.Instance.ServerSetPlayerRole(ControlHub.Player, id, roleValue);
        }

        [Command]
        public void CmdLaunchPlayer(int targetPlayerId, int launchForce)
        {
            // Only relay command to the server
            Server.Instance.ServerLaunchPlayer(ControlHub.Player, targetPlayerId, launchForce);
        }

        #endregion

        #region ClientRpc Methods

        [ClientRpc]
        public void RpcSetPlayerGroup()
        {
            if (!Server.Instance.GetPlayerGroups.TryGetValue(ControlHub.Player.PlayerID, out var group)) return;
            ControlHub.Player.SetGroup();
            Logger.Instance.LogInfo($"Client received group {group.GroupName} for player {ControlHub.Player.Name}.");
        }

        [ClientRpc]
        public void RpcUpdatePlayerHealth(int targetPlayerId, float value)
        {
            if (Server.Instance.TryGetPlayerByID(targetPlayerId, out Player player))
            {
                player.SetHealth(value);
                Logger.Instance.LogOutput($"Updated player ID: {targetPlayerId} health to {value} on client");
            }
        }

        [ClientRpc]
        public void RpcUpdatePlayerRole(int id, Role roleValue)
        {
            if (Server.Instance.TryGetPlayerByID(id, out Player player))
            {
                player.SetPlayerRole(roleValue);
                Logger.Instance.LogOutput($"Updated player ID: {id} role to {roleValue} on client");
            }
        }

        [ClientRpc]
        public void RpcDisconnectPlayer(int id, string reason)
        {
            if (ControlHub.Player.ID != id) return;
            
            Logger.Instance.LogOutput($"You have been kicked from the server. Reason: {reason}");
            GameManager.Singleton.LeaveServer();
        }

        [ClientRpc]
        public void RpcLaunchPlayer(int targetPlayerId, int launchForce)
        {
            if (Server.Instance.TryGetPlayerByID(targetPlayerId, out Player player))
            {
                var rb = player.ControlHub.GetComponent<Rigidbody>();
                if (rb != null)
                {
                    Logger.Instance.LogInfo($"Launching player {player.Name} with force {launchForce}");
                    rb.AddForce(new Vector3(0, launchForce, 0), ForceMode.VelocityChange);
                }
                else
                {
                    Logger.Instance.LogError($"Rigidbody component not found on player {player.Name}");
                }
            }
            else
            {
                Logger.Instance.LogError($"Player with ID {targetPlayerId} not found");
            }
        }

        [ClientRpc]
        public void RpcNotifyServerShutdown()
        {
            if (GameManager.Singleton.IsHost || GameManager.Singleton.IsServer) return;
            GameManager.Singleton.LeaveServer();
        }

        #endregion

        #region Utility Methods

        [TargetRpc]
        public void RpcInvalidPermissionResponse(NetworkConnectionToClient connection)
        {
            if (connection.identity.TryGetComponent(out ControlHub hub) && hub.Player != null)
            {
                Logger.Instance.LogOutput($"Player: {connection.identity.GetComponent<ControlHub>().Player.Name}, you don't have permissions to use this command");
            }
        }

        private void UpdateHealth(float value)
        {
            if (ControlHub == null || ControlHub.Player == null)
            {
                Logger.Instance.LogError("UpdateHealth failed: ControlHub or Player is null.");
                return;
            }
            
            ControlHub.Player.SetHealth(value);
            syncedHealth = ControlHub.Player.Health;
            Logger.Instance.LogOutput($"Player: {ControlHub.Player.Name} set their health to {ControlHub.Player.Health}");
        }

        #endregion
    }
}