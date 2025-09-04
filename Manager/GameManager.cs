using Core;
using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;
using Utils;
using Utils.CommandCore;
using Utils.Core;
using Utils.Objects;
using Logger = Utils.Logging.Logger;

namespace Manager
{
    /// <summary>
    /// GameManager that is responsible for the core control of the game 
    /// </summary>
    public class GameManager : ClientSingleton<GameManager>
    {
        protected override void Awake()
        {
            base.Awake();

            IsSessionActive = false;
            GameTimer = GetComponent<GameTimer>();
            GameUtils = new GameUtils();
            CommandCore = new CommandCore();
            FileManager = new FileManager();
        }

        public void LoadGameScene()
        {
            SceneManager.LoadSceneAsync("GameScene");
        }

        public void LeaveServer()
        {
            if (IsClient)
            {
                NetworkManager.singleton.StopClient();
            }

            if (IsHost)
            {
                NetworkManager.singleton.StopHost();
            }
        }

        public void StartClientConnection(ServerData serverData)
        {
            TriggerClient();
            GameNetworkManager.Singleton.networkAddress = serverData.Address;
            GameNetworkManager.Singleton.StartClient();
        }

        public void StartServerHost()
        {
            if (BuildHelper.IsServerBuild())
            {
                Debug.Log("[GameManager] Dedicated Server build → calling StartServer()");
                GameNetworkManager.Singleton.StartServer();
            }
            else
            {
                Debug.Log("[GameManager] Client build → calling StartHost()");
                GameNetworkManager.Singleton.StartHost();
            }
            TriggerHost();
        }

        public void QuitGame()
        {
            switch (IsSessionActive)
            {
                case false:
                    Application.Quit();
    #if UNITY_EDITOR
                    UnityEditor.EditorApplication.isPlaying = false;
    #endif
                    break;
                case true when IsClient:
                    NetworkManager.singleton.StopClient();
                    Application.Quit();
                    return;
                case true when IsHost:
                    NetworkManager.singleton.StopHost();
                    Application.Quit();
                    return;
            }
        }
        
        public void TriggerMenu(GameObject gameObject)
        {
            gameObject.SetActive(!gameObject.activeSelf);
        }

        public void SetControlHub(ControlHub hub)
        {
            ClientHub = hub;
        }

        public void RemoveClientPlayer()
        {
            ClientHub = null;
        }
        public void TriggerSession()
        {
            IsSessionActive = !IsSessionActive;
        }


        public void TriggerClient()
        {
            IsClient = !IsClient;
            Logger.Instance.LogInfo("[Client] Client is being set...");
            Logger.Instance.LogInfo($"[Client] Client set to: {IsClient}");
            LoadGameScene();
        }

        public void TriggerHost()
        {
            IsHost = !IsHost;
            Logger.Instance.LogInfo("[Server] Host is being set...");
            Logger.Instance.LogInfo($"[Server] Host set to: {IsHost}");
            LoadGameScene();
        }

        public void TriggerServer()
        {
            IsServer = !IsServer;
        }
        
        public ControlHub ClientHub { get; private set; }

        public FileManager FileManager { get; private set; }
        public GameTimer GameTimer { get; private set; }

        public GameUtils GameUtils { get; private set; }

        public CommandCore CommandCore { get; private set; }
        
        public bool IsSessionActive { get; private set; }

        public bool IsClient { get; private set; }

        public bool IsHost { get; private set; }

        public bool IsServer { get; private set; }
        
    }
}
