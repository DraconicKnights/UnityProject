using System;
using System.Threading.Tasks;
using Manager;
using Mirror;
using Network;
using Players;
using Players.PlayerCore;
using Logger = Utils.Logging.Logger;

public sealed class ControlHub : NetworkBehaviour, IEquatable<ControlHub>
{
    public NetworkConnectionToClient NetworkConnectionToClient { get; private set; }

    private PlayerData syncedPlayerData;
    public Player Player { get; private set; }
    public NetworkHandler NetworkHandler { get; private set; }
    
    private void OnDestroy()
    {
        string parentName = transform.parent != null ? transform.parent.name : "No Parent";
        Logger.Instance.LogError($"ControlHub was destroyed. Parent: {parentName}. Stack Trace:\n{Environment.StackTrace}");
        Logger.Instance.LogError(
            $"[Destroy] isServer={isServer}, isClient={isClient}, netId={netId}");
    }
    
    public Task InitializePlayer(NetworkConnectionToClient connectionToClient,
        PlayerNetworkMessage playerNetworkMessage)
    {
        try
        {
            NetworkConnectionToClient = connectionToClient;
            

            // Sync player data
            syncedPlayerData = new PlayerData()
            {
                Name = playerNetworkMessage.Name,
                ID = connectionToClient.connectionId,
                Health = 50f,
                Role = Role.Spectator,
                PlayerID = playerNetworkMessage.PlayerID,
                Guid =  Guid.NewGuid()
            };
            
            // Instantiate and initialize the player
            
            Player = InstantiatePlayer(syncedPlayerData, (uint)connectionToClient.connectionId, this);
            
            var netHandler = gameObject.GetComponent<NetworkHandler>();
            netHandler.Initialize(this);
            NetworkHandler = netHandler;
            
            // Log player creation
            Logger.Instance.LogInfo($"Player {playerNetworkMessage.Name} with ID {playerNetworkMessage.PlayerID} initialized.");
        }
        catch (Exception e)
        {
            Logger.Instance.LogError($"Error during player initialization: {e.Message}");
        }
        return Task.CompletedTask;
    }
    
    private Player InstantiatePlayer(PlayerData syncedPlayerData, uint netId, ControlHub controlHub)
    {
        var localPlayer = new Player();
        Server.Instance.GetPlayerGroups.TryGetValue(syncedPlayerData.PlayerID, out var group);
        localPlayer.Initialize(syncedPlayerData, netId, controlHub, group);
        return localPlayer;
    }
    
    public bool Equals(ControlHub other) => this == other;

    public override bool Equals(object obj)
    {
        return obj is ControlHub other && netId == other.netId;
    }

    public override int GetHashCode() => netId.GetHashCode();

}