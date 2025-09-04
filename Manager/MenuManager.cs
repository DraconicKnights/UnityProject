using System.Collections;
using Core;
using Steam.Steamworks.NET;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Utils.Objects;

namespace Manager
{
    /// <summary>
    /// Menu Manager Script that is responsible for management of the Menu User interface
    /// </summary>
    public class MenuManager : ClientInstance<MenuManager>
    {
        /// <summary>
        /// Menu UI Interfaces for Panel Scenes
        /// </summary>
        [FormerlySerializedAs("menuUI")]
        [Header("Menu UI Interfaces")]
        [SerializeField] private GameObject mainMenuPanel;
        [SerializeField] private GameObject gameMenuPanel;
        [SerializeField] private GameObject onlineMenuPanel;
        [SerializeField] private GameObject settingsPanel;

        [Header("MainMenu UI Buttons")] 
        [SerializeField] private Button startBtn;
        [SerializeField] private Button quitBtn;

        /// <summary>
        /// Menu UI Buttons for the Main Menu UI
        /// </summary>
        [Header("Menu UI Buttons")] 
        [SerializeField] private Button onlineBtn;
        [SerializeField] private Button settingsBtn;
        [SerializeField] private Button backBtn;
        
        /// <summary>
        /// Settings UI Buttons and Sliders for Audio and Settings control
        /// </summary>
        [Header("Setting UI Buttons And Slider")] 
        [SerializeField] private Slider menuAudioSlider;

        /// <summary>
        /// Multiplayer UI Control Objects
        /// </summary>
        [Header("Server UI Content")] 
        [SerializeField] private GameObject serverAddPanel;
        [SerializeField] private TMP_InputField serverNameInput;
        [SerializeField] private TMP_InputField serverAddressInput;
        [SerializeField] private Button connectBtn;
        [SerializeField] private Button hostBtn;

        private const string SaveServerDataFileName = "ServerData.json";
        
        /// <summary>
        /// Settings Menu Audio Values and Events
        /// </summary>

        public delegate void MenuAudioChange(float value);
        public event MenuAudioChange MenuAudioChangeCall;
        
        /// <summary>
        /// Awake method for Listeners when the script is initialized 
        /// </summary>
        protected override void Awake()
        {
            base.Awake();
            StartCoroutine(WaitForSingleton());
        }
        
        
        private IEnumerator WaitForSingleton()
        {
            // Wait until GameManager.Singleton is active
            yield return new WaitUntil(() => GameManager.Singleton != null);

            // Main Menu Logic
            Debug.Assert(GameManager.Singleton != null, "GameManager.Singleton is null!");

            startBtn.onClick.AddListener((() =>
            {
                GameManager.Singleton.TriggerMenu(mainMenuPanel);
                GameManager.Singleton.TriggerMenu(gameMenuPanel);
            }));

            quitBtn.onClick.AddListener(GameManager.Singleton.QuitGame);

            // Game Menu Logic
            onlineBtn.onClick.AddListener(() =>
            {
                if (settingsPanel.activeSelf) settingsPanel.SetActive(false);
                GameManager.Singleton.TriggerMenu(onlineMenuPanel);
            });

            settingsBtn.onClick.AddListener(() =>
            {
                if (onlineMenuPanel.activeSelf) onlineMenuPanel.SetActive(false);
                GameManager.Singleton.TriggerMenu(settingsPanel);
            });

            backBtn.onClick.AddListener(() =>
            {
                if (onlineMenuPanel.activeSelf) onlineMenuPanel.SetActive(false);
                if (settingsPanel.activeSelf) settingsPanel.SetActive(false);

                GameManager.Singleton.TriggerMenu(gameMenuPanel);
                GameManager.Singleton.TriggerMenu(mainMenuPanel);
            });

            // Online Menu Logic
            connectBtn.onClick.AddListener(ConnectToServer);
            hostBtn.onClick.AddListener(GameManager.Singleton.StartServerHost);
        }

        private void ConnectToServer()
        {
            string serverName = serverNameInput.text;
            string serverAddress = serverAddressInput.text;
            
            if (string.IsNullOrWhiteSpace(serverName) || string.IsNullOrWhiteSpace(serverAddress))
            {
                Debug.LogError("Server Name or Address cannot be empty.");
                return;
            }

            var data = new ServerData
            {
                Name = serverName,
                Address = serverAddress
            };
            
            SaveServerData(data);
            GameManager.Singleton.StartClientConnection(data);
        }
        
        private void SaveServerData(ServerData data)
        {
            GameManager.Singleton.GameUtils.SaveData(data, SaveServerDataFileName);
        }
        
        private void LoadServerData()
        {
            if (GameManager.Singleton.GameUtils.CheckFileExists(SaveServerDataFileName))
            {
                var data = GameManager.Singleton.GameUtils.LoadData<ServerData>(SaveServerDataFileName);
                serverNameInput.text = data?.Name ?? string.Empty;
                serverAddressInput.text = data?.Address ?? string.Empty;
            }
        }
        
        /// <summary>
        /// Main Menu Audio Adjustment
        /// </summary>
        /// <param name="value"></param>
        private void AdjustMenuAudio(float value)
        {
            MenuAudioChangeCall?.Invoke(value);
        }
        
    }
}
