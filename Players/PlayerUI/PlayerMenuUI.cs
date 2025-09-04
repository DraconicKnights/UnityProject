using System.Collections;
using Core;
using Manager;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Players.PlayerUI
{
    public class PlayerMenuUI : ClientInstance<PlayerMenuUI>
    {
        [Header("Player Menu UI")] 
        [SerializeField] private GameObject menuPanel;
        [SerializeField] private GameObject playerTabMenu;
        [SerializeField] private Button resumeBtn;
        [SerializeField] private Button leaveBtn;
        [SerializeField] private GameObject playerItemPrefab;
        [SerializeField] private GameObject playerListContent;

        [SerializeField] private float refreshInterval = 5f;
        private Coroutine refreshCoroutine;

        protected override void Awake()
        {
            base.Awake();
            
            resumeBtn.onClick.AddListener(MenuUIActivation);
            
            leaveBtn.onClick.AddListener(() =>
            {
                GameManager.Singleton.LeaveServer();
            });
        }

        private void Update()
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
            {
                MenuUIActivation();
            }

            if (Keyboard.current.tabKey.wasPressedThisFrame)
            {
                PlayerTabUIActivation();
            }
        }

        private void MenuUIActivation()
        {
            menuPanel.SetActive(!menuPanel.activeSelf);
            IsActive = menuPanel.activeSelf;
        }

        private void PlayerTabUIActivation()
        {
            playerTabMenu.SetActive(!playerTabMenu.activeSelf);
            IsActive = playerTabMenu.activeSelf;

            if (IsActive)
            {
                // Optionally, clear and repopulate the player list when opened
                PopulatePlayerList();
            }
        }

        // This method is responsible for populating the player list UI
        private void PopulatePlayerList()
        {
            // Clear existing player items
            foreach (Transform child in playerListContent.transform)
            {
                Destroy(child.gameObject);
            }

            // Get the list of online players
            var onlinePlayers = Server.Instance.GetPlayers.Values; // Adjust based on your server code

            // Instantiate a player item for each player
            foreach (var player in onlinePlayers)
            {
                var playerItem = Instantiate(playerItemPrefab, playerListContent.transform);

                // Get the PlayerTabUI component and pass the player's info
                var playerTabUI = playerItem.GetComponent<PlayerTabUI>();

                // Format group name with color and badge
                var formattedGroupName = $"<color={player.PlayerGroup.GroupColour}>[{player.PlayerGroup.GroupBadge}]</color>";

                playerTabUI.SetListData(player.Name, formattedGroupName);
            }
        }
        
        private IEnumerator RefreshPlayerListPeriodically()
        {
            while (true)
            {
                PopulatePlayerList();
                yield return new WaitForSeconds(refreshInterval);
            }
        }

        public bool IsActive { get; private set; }
    }
}


