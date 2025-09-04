using Steamworks;
using TMPro;
using UnityEngine;

namespace Utils.DataComponents
{
    public class LobbyData : MonoBehaviour
    {
        public CSteamID lobbyID;
        public string lobbyName;
        public int playerCount;
        public int maxPlayers;

        [SerializeField] private TMP_Text lobbyNameText;
        [SerializeField] private TMP_Text playerCountText;
        [SerializeField] private TMP_Text officialText;

        public void SetLobbyData()
        {
            // Update the UI fields with the lobby data
            lobbyNameText.text = lobbyName;
            playerCountText.text = $"{playerCount}/{maxPlayers}";
        }
    }
}