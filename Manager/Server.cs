using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Core;
using Mirror;
using Players;
using Players.PlayerCore;
using UnityEngine;
using Utils.Enums;
using Utils.EventCore;
using Utils.EventCore.Events;
using Utils.Permissions;
using Utils.PluginCore;
using Logger = Utils.Logging.Logger;

namespace Manager
{
    /// <summary>
    /// Server class, deals with server related tasks and perms checks alongside player management
    /// </summary>
    public class Server : NetworkInstance<Server>
    {
        protected override void Awake()
        {
            base.Awake();
        }

        private void OnEnable()
        {
            GameNetworkManager.Singleton.OnClientJoin += OnPlayerJoin;
            GameNetworkManager.Singleton.OnClientLeave += OnPlayerLeave;
        }

        /// <summary>
        /// Server Startup
        /// </summary>
        public void ServerStartup()
        {
            Logger.Instance.LogInfo("[Server] Server is starting up...");
            GetPlayers.Clear();
            ServerEventHandler = new ServerEventHandler();
            PluginManager = new PluginManager();
            PermissionManager = new PermissionManager();
            RegisterCoreEvents();
            var pluginPath = Path.Combine(Application.persistentDataPath, "Plugins");
            PluginManager.LoadPlugins(pluginPath);
            PermissionManager.OnGroupAdded += OnGroupAdded;
        }

        private void OnGroupAdded(Group obj)
        {
            Logger.Instance.LogInfo($"[Server] Group: {obj.GroupName} has been added");
        }

        /// <summary>
        /// Server Shutdown
        /// </summary>
        public void ServerShutdown()
        {
            Logger.Instance.LogInfo("[Server] Server is shutting down...");
            NotifyPlayersOfShutdown();
            GetPlayers.Clear();
            ServerEventHandler.GetEvents().Clear();
            PluginManager.UnloadPlugins();
        }
        
        /// <summary>
        /// Server Restart
        /// </summary>
        public void ServerRestart()
        {
            Logger.Instance.LogInfo("[Server] Server is restarting...");
            ServerShutdown();
        }
        
        [Server]
        private void NotifyPlayersOfShutdown()
        {
            foreach (var player in GetPlayers.Values)
            {
                player.ControlHub.NetworkHandler.RpcNotifyServerShutdown();
            }
        }

        private void RegisterCoreEvents()
        {
            ServerEventHandler.RegisterEvents<EventCore>();
        }

        private List<PlayerPerms> GetPlayerPermissions(ulong steamId)
        {
            return GetPlayerGroups.TryGetValue(steamId, out var group) ? group.Permissions : new List<PlayerPerms> { PlayerPerms.Default };
        }

        private Player GetPlayerByID(int id)
        {
            var player = GetPlayers.Values.FirstOrDefault(p => p.ID == id);
            if (player == null)
            {
                Logger.Instance.LogError($"[Server] Player with ID: {id} not found.");
            }

            return player;
        }

        public bool TryGetPlayerByID(int id, out Player player)
        {
            player = GetPlayerByID(id);
            return player != null;
        }
        
        #region Server Network Logic
        
        [Server]
        public void ServerSetHealth(Player requestingPlayer, int targetPlayerId, float value)
        {
            if (!HasPermission(requestingPlayer, PlayerPerms.ModifyPlayerAccess)) return;

            var targetPlayer = GetPlayerByID(targetPlayerId);
            if (targetPlayer == null)
            {
                Logger.Instance.LogError($"[Server] Player with ID: {targetPlayerId} not found");
                return;
            }

            targetPlayer.SetHealth(value);
            Logger.Instance.LogOutput($"[Server] Player: {requestingPlayer.Name} set health for player ID: {targetPlayerId} to {value}");
            targetPlayer.ControlHub.NetworkHandler.RpcUpdatePlayerHealth(targetPlayerId, value);
        }

        [Server]
        public void ServerDamagePlayer(Player requestingPlayer, int targetPlayerId, float value)
        {
            if (!HasPermission(requestingPlayer, PlayerPerms.ModifyPlayerAccess)) return;

            var targetPlayer = GetPlayerByID(targetPlayerId);
            if (targetPlayer == null)
            {
                Logger.Instance.LogError($"[Server] Player with ID: {targetPlayerId} not found");
                return;
            }

            targetPlayer.Damage(value);
            Logger.Instance.LogOutput($"[Server] Player: {requestingPlayer.Name} damaged player ID: {targetPlayerId} for {value} damage");
            targetPlayer.ControlHub.NetworkHandler.RpcUpdatePlayerHealth(targetPlayerId, targetPlayer.Health);
        }

        [Server]
        public void ServerKickPlayer(Player requestingPlayer, int targetPlayerId, string reason)
        {
            // Permission check
            if (!HasPermission(requestingPlayer, PlayerPerms.Default)) 
            {
                Logger.Instance.LogError("[Server] Kick failed: insufficient permissions.");
                return;
            }

            // Find the target player
            var targetPlayer = GetPlayerByID(targetPlayerId);
            if (targetPlayer == null)
            {
                Logger.Instance.LogError($"[Server] Kick failed: Player with ID {targetPlayerId} not found.");
                return;
            }

            // Ensure the target player is properly spawned
            if (targetPlayer.ControlHub?.NetworkHandler == null || !targetPlayer.ControlHub.NetworkHandler.isActiveAndEnabled)
            {
                Logger.Instance.LogError($"[Server] Kick failed: Target player {targetPlayerId} is not properly spawned or initialized.");
                return;
            }

            // Trigger kick event
            var playerKickEvent = new PlayerKickEvent(targetPlayer, requestingPlayer, targetPlayer.ControlHub.NetworkConnectionToClient);
            ServerEventHandler.TriggerEvent(ServerEventType.PlayerKicked, playerKickEvent);

            // Log the kick action
            Logger.Instance.LogInfo($"[Server] Player: {requestingPlayer.Name} kicked player ID: {targetPlayerId} for reason: {reason}");

            // Call Rpc to disconnect the player
            targetPlayer.ControlHub.NetworkHandler.RpcDisconnectPlayer(targetPlayerId, reason);
        }

        [Server]
        public void ServerSetPlayerRole(Player requestingPlayer, int targetPlayerId, Role roleValue)
        {
            if (!HasPermission(requestingPlayer, PlayerPerms.ModifyPlayerAccess)) return;

            var targetPlayer = GetPlayerByID(targetPlayerId);
            if (targetPlayer == null)
            {
                Logger.Instance.LogError($"[Server] Player with ID: {targetPlayerId} not found");
                return;
            }

            targetPlayer.SetPlayerRole(roleValue);
            Logger.Instance.LogOutput($"[Server] Player: {requestingPlayer.Name} set role for player ID: {targetPlayerId} to {roleValue}");
            targetPlayer.ControlHub.NetworkHandler.RpcUpdatePlayerRole(targetPlayerId, roleValue);
        }
        

        [Server]
        public void ServerLaunchPlayer(Player requestingPlayer, int targetPlayerId, int launchForce)
        {
            if (!HasPermission(requestingPlayer, PlayerPerms.ModifyPlayerAccess)) return;

            var targetPlayer = GetPlayerByID(targetPlayerId);
            if (targetPlayer == null)
            {
                Logger.Instance.LogError($"[Server] Attempt to launch non-existent player with ID: {targetPlayerId}");
                return;
            }

            var playerLaunchedEvent = new PlayerLaunchedEvent(requestingPlayer, targetPlayer, launchForce,
                requestingPlayer.ControlHub.NetworkConnectionToClient);
            ServerEventHandler.TriggerEvent(ServerEventType.PlayerLaunched, playerLaunchedEvent);

            Logger.Instance.LogInfo($"[Server] Player: {requestingPlayer.Name} launched player ID: {targetPlayerId} with force {launchForce}");
            targetPlayer.ControlHub.NetworkHandler.RpcLaunchPlayer(targetPlayerId, launchForce);
        }
        
        #endregion

        [Server]
        public bool CheckPlayerPermission(ulong playerId, PlayerPerms perm)
        {
            var permissions = GetPlayerPermissions(playerId);
            return permissions.Contains(perm);
        }

        private bool HasPermission(Player player, PlayerPerms perms)
        {
            var permissions = GetPlayerPermissions(player.PlayerID);
            return permissions.Contains(perms);
        }

        /// <summary>
        /// Called when a player disconnects from the server
        /// </summary>
        /// <param name="controlHub"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void OnPlayerJoin(ControlHub controlHub)
        {
            var playerJoinEvent = new PlayerJoinEvent(controlHub.Player, controlHub.NetworkConnectionToClient);
            ServerEventHandler.TriggerEvent(ServerEventType.PlayerJoin, playerJoinEvent);
            
            Logger.Instance.LogInfo($"[Server] Player {controlHub.Player.Name} has connected from the server");
        }

        /// <summary>
        /// Called when a player connects to the server
        /// </summary>
        /// <param name="controlHub"></param>
        /// <exception cref="NotImplementedException"></exception>
        private void OnPlayerLeave(ControlHub controlHub)
        {
            var playerLeaveEvent = new PlayerLeaveEvent(controlHub.Player, controlHub.NetworkConnectionToClient);
            ServerEventHandler.TriggerEvent(ServerEventType.PlayerLeave, playerLeaveEvent);
            
            Logger.Instance.LogInfo($"[Server] Player {controlHub.Player.Name} has disconnected from the server");
        }
        
        public SyncDictionary<int, Player> GetPlayers { get; private set; } = new();
        public SyncDictionary<ulong, Group> GetPlayerGroups { get; } = new();
        public ServerEventHandler ServerEventHandler { get; private set; }
        public PluginManager PluginManager { get; private set; }
        public PermissionManager PermissionManager { get; private set; }
        public GameObject ServerObject { get; private set; }
    }
}