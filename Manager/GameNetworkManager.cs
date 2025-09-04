using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using System.Threading.Tasks;
using Mirror;
using Network;
using Steam.Steamworks.NET;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Serialization;
using Utils.API;
using Logger = Utils.Logging.Logger;

namespace Manager
{
    public class GameNetworkManager : NetworkManager
    {
        private int _nextTestConnectionId = 1000;
        private ulong _nextTestSteamId = 1000000000UL;
        
        // Registry of live test players keyed by their connectionId
        private readonly Dictionary<int, TestPlayerEntry> _testPlayers = new();

        public struct TestPlayerEntry
        {
            public int ConnectionId;
            public uint NetId;
            public ulong SteamId;
            public string Name;
        }
        
        [FormerlySerializedAs("customPlayerPrefab")]
        [Header("Player Prefab")]
        [SerializeField] private GameObject _playerMPPrefab;
        [SerializeField] private GameObject _playerSpawnPoint;

        [Header("Server Object")] 
        [SerializeField] private GameObject _serverGameObject;

        private static GameNetworkManager _singleton;
        public static GameNetworkManager Singleton => _singleton;

        private GameObject ServerActiveObject;
        
        public Action<ControlHub> OnClientJoin;
        public Action<ControlHub> OnClientLeave;
        
        private MethodInfo _hostSpawnMethod;
        private MethodInfo _spawnMethod;
        
        public override void Awake()
        {
            base.Awake();
            if (_singleton != null && _singleton != this)
            {
                Destroy(gameObject);
            }
            else
            {
                _singleton = this;
            }
            autoCreatePlayer = false;
        }

        #region Server Logic

        public override void OnStartServer()
        {
            base.OnStartServer();
            
            NetworkServer.RegisterHandler<PlayerNetworkMessage>(HandleCreatePlayerMessage);
            
            if (Logger.Instance == null)
            {
                Debug.LogError("[Server] Logger Instance is null in OnStartServer");
                return;
            }
            
            if (_serverGameObject == null)
            {
                Logger.Instance.LogError($"[Server] Network Object Exception: Server Game Object not valid");
                return;
            }
            
            Logger.Instance.LogInfo("[Server] Server Game Object has been Instantiated");
            var serverObj = Instantiate(_serverGameObject);
            ServerActiveObject = serverObj;
            
            Logger.Instance.LogInfo("[Server] Starting Server");
            Server.Instance.ServerStartup();
        }

        public override void OnStopServer()
        {
            base.OnStopServer();
            Logger.Instance.LogInfo("[Server] Stopping Server");
            Server.Instance.ServerShutdown();
            
            Destroy(ServerActiveObject);
        }

        public override void OnServerConnect(NetworkConnectionToClient conn)
        {
            base.OnServerConnect(conn);
            Logger.Instance.LogInfo($"[Server] Client {conn.address} connecting to the server");
        }

        public override void OnServerDisconnect(NetworkConnectionToClient conn)
        {
            base.OnServerDisconnect(conn);

            Logger.Instance.LogInfo($"[Server] Client {conn.address} disconnecting from the server");

            
            /*if (conn.identity.TryGetComponent(out ControlHub hub) && hub.Player != null)
            {
                OnClientLeave.Invoke(hub);
            }*/
        }

        private void HandleCreatePlayerMessage(NetworkConnectionToClient conn, PlayerNetworkMessage networkMessage)
        {
            Logger.Instance.LogInfo($"[Server] Processing player creation for {networkMessage.Name} with ID {networkMessage.PlayerID}");

            var playerObject = _playerMPPrefab;

            Logger.Instance.LogInfo($"[Server] Calling SetupPlayerOnServer for {networkMessage.Name}");

            SetupPlayerOnServer(conn, networkMessage, playerObject);

            Logger.Instance.LogInfo($"[Server] Finished SetupPlayerOnServer for {networkMessage.Name}");
        }

        private async void SetupPlayerOnServer(NetworkConnectionToClient conn, PlayerNetworkMessage networkMessage, GameObject playerObject)
        {
            if (!NetworkServer.active) return;
    
            // Ensure we do not duplicate player creation.
            if (conn.identity != null)
            {
                Logger.Instance.LogInfo($"[Server] A player already exists for connection {conn.connectionId}. Skipping duplicate creation for {networkMessage.Name}.");
                return;
            }
    
            // Wait for permissions _before_ touching Unity / Mirror
            try
            {
                await Server.Instance.PermissionManager.AssignGroupOnPlayerConnect(networkMessage.PlayerID, networkMessage.Name);
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError($"[Server] permission error: {ex}");
                return;
            }
    
            // Spawn the player GameObject and add it for the connection.
            var go = Instantiate(playerObject);
            NetworkServer.AddPlayerForConnection(conn, go);

            var hub = go.GetComponent<ControlHub>();
            if (hub == null)
            {
                Logger.Instance.LogError("[Server] ControlHub missing on the spawned player.");
                NetworkServer.Destroy(go);
                return;
            }

            GameManager.Singleton.SetControlHub(hub); 
            
            await InitializeAndFinish(conn, networkMessage, go, hub);
        }
        
        private async Task InitializeAndFinish(NetworkConnectionToClient conn, PlayerNetworkMessage msg, GameObject go, ControlHub hub)
        {
            try
            {
                //  jump back to the main thread) This may require to be re-activated. i don't know... 
                //await Task.Yield();
                
                // Log current status before initialization continues.
                if(hub == null)
                {
                    Logger.Instance.LogError($"[Server] ControlHub is null (conn {conn.connectionId}). Aborting initialization for player {msg.Name}.");
                    return;
                }

                await hub.InitializePlayer(conn, msg);

                if (go == null)
                {
                    Logger.Instance.LogError("[Server] GameObject is null after initialization.");
                    return;
                }

                go.transform.position = GetSpawnPoint();
                OnPlayerSetupComplete(conn, hub);
                
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError($"[Server] init error: {ex}");
                if (NetworkServer.active)
                    NetworkServer.Destroy(go);
            }
        }


        private Vector3 GetSpawnPoint()
        {
            return _playerSpawnPoint.transform.position + new Vector3(UnityEngine.Random.Range(-5, 5), 0, UnityEngine.Random.Range(-5, 5));
        }
        
        private void OnPlayerSetupComplete(NetworkConnectionToClient conn, ControlHub hub)
        {
            if (hub == null)
            {
                Logger.Instance.LogError("[Server] Player setup completed, but ControlHub is null.");
                return;
            }
            
            Logger.Instance.LogInfo($"[Server] Player {hub.Player.Name} setup complete.");
            OnClientJoin?.Invoke(hub);
        }
        
        /// <summary>
        /// Spawns a test player on the server and tracks it.
        /// </summary>
        public TestPlayerEntry SpawnTestPlayer(string playerName, ulong? requestedSteamId = null)
        {
            // 1) Assign a unique SteamID if none was requested
            var steamId = requestedSteamId ?? _nextTestSteamId++;

            // 2) Create a dummy connection with a unique connectionId
            var conn = new NetworkConnectionToClient(_nextTestConnectionId++);
            NetworkServer.AddConnection(conn);

            // 3) Instantiate and add the player prefab for this connection
            var go = Instantiate(_playerMPPrefab);
            NetworkServer.AddPlayerForConnection(conn, go);
            
            // 4) Initialize the ControlHub on the spawned object
            var hub = go.GetComponent<ControlHub>();
            hub.InitializePlayer(conn, new PlayerNetworkMessage { Name = playerName, PlayerID = steamId });

            // 5) Record entry
            var entry = new TestPlayerEntry
            {
                ConnectionId = conn.connectionId,
                NetId = go.GetComponent<NetworkIdentity>().netId,
                SteamId = steamId,
                Name = playerName
            };
            _testPlayers[entry.ConnectionId] = entry;

            Logger.Instance.LogInfo($"[Test] Spawned '{playerName}' ConnID={entry.ConnectionId}, NetID={entry.NetId}, SteamID={entry.SteamId}");
            return entry;
        }

        /// <summary>
        /// Removes a previously spawned test player by connectionId.
        /// </summary>
        public bool RemoveTestPlayer(int connectionId)
        {
            if (!_testPlayers.TryGetValue(connectionId, out var entry))
                return false;

            Server.Instance.GetPlayers.Remove(connectionId);

            // Destroy the associated player object
            if (NetworkServer.connections.TryGetValue(connectionId, out var baseConn) &&
                baseConn is { } conn &&
                conn.identity != null)
            {
                NetworkServer.Destroy(conn.identity.gameObject);
            }

            // Remove connection and registry entry
            NetworkServer.RemoveConnection(connectionId);
            _testPlayers.Remove(connectionId);

            Logger.Instance.LogInfo($"[Test] Removed test player ConnID={connectionId}");
            return true;
        }

        /// <summary>
        /// Lists all active test players.
        /// </summary>
        public IEnumerable<TestPlayerEntry> ListTestPlayers() => _testPlayers.Values;

        #endregion

        #region Client Logic
        
        public override void OnStartClient()
        {
            base.OnStartClient();

            // grab Mirror's private static OnSpawn(SpawnMessage) via reflection
            _spawnMethod = typeof(NetworkClient)
                .GetMethod(
                    "OnSpawn",
                    BindingFlags.NonPublic | BindingFlags.Static,
                    null,
                    new[] { typeof(SpawnMessage) },
                    null
                );

            // replace the built-in handler with ours
            NetworkClient.UnregisterHandler<AddPlayerMessage>();
            /*NetworkClient.RegisterHandler<SpawnMessage>(OnCustomSpawn, false);

            // still register your player prefab so non-player spawns work
            if (_playerMPPrefab != null)
                NetworkClient.RegisterPrefab(_playerMPPrefab);*/
        }
        
        private void OnCustomSpawn(SpawnMessage msg)
        {
            // always instantiate the object
            _spawnMethod.Invoke(null, new object[] { msg });

            // NEVER call the internal AddPlayer – that suppresses Mirror’s host ghost.
        }

        public override void OnClientConnect()
        {
            base.OnClientConnect();
            Logger.Instance.LogInfo("Connected to server.");
            GameManager.Singleton.TriggerSession();
            SendCreatePlayerMessage();
        }

        public override void OnClientDisconnect()
        {
            base.OnClientDisconnect();
            Logger.Instance.LogInfo("Disconnected from server.");
            HandleClientDisconnection();
        }

        private void SendCreatePlayerMessage()
        {
            var createPlayerMessage = new PlayerNetworkMessage
            {
                Name = SteamPlayerHandler.Singleton.PlayerSteamName,
                PlayerID = SteamPlayerHandler.Singleton.PlayerSteamID
            };
            NetworkClient.Send(createPlayerMessage);
        }

        private void HandleClientDisconnection()
        {
            GameManager.Singleton.RemoveClientPlayer();
            SceneManager.LoadSceneAsync("MenuScene");
            Logger.Instance.LogInfo("Returned to main menu.");
        }

        #endregion

    }
}

