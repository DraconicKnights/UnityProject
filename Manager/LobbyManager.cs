using System.Collections.Generic;
using Core;
using Steamworks;
using UnityEngine;
using Utils.DataComponents;

namespace Manager
{
    /// <summary>
    /// Lobby Manager that Deals with UI management for only the lobby display
    /// </summary>
    public class LobbyManager : ClientInstance<LobbyManager>
    {
        /// <summary>
        /// Lobby Game Objects
        /// </summary>
        [Header("Lobby Content Game Objects")]
        [SerializeField] private GameObject lobbyDataPrefab;
        [SerializeField] private GameObject lobbyListContent;

        /// <summary>
        /// Lobby List for storing each lobby
        /// </summary>
        public List<GameObject> LobbyList;
    
        public void DisplayLobbies(List<CSteamID> lobbyIDs, LobbyDataUpdate_t result)
        {
            for (var i = 0; i < lobbyIDs.Count; i++)
            {
                if (lobbyIDs[i].m_SteamID != result.m_ulSteamIDLobby) continue;
                
                // Check if lobby already exists to avoid duplicates
                var existingLobby = LobbyList.Find(lobby => lobby.GetComponent<LobbyData>().lobbyID == (CSteamID)lobbyIDs[i].m_SteamID);
                if (existingLobby != null)
                {
                    UpdateExistingLobby(existingLobby, (CSteamID)lobbyIDs[i].m_SteamID);
                    continue;
                }
            
                // Instantiate new lobby UI element
                var newLobby = Instantiate(lobbyDataPrefab, lobbyListContent.transform, true);
                var lobbyDataComponent = newLobby.GetComponent<LobbyData>();

                // Set the Steam Lobby ID
                lobbyDataComponent.lobbyID = (CSteamID)lobbyIDs[i].m_SteamID;

                // Get the lobby data (name, map, mode, etc.) from Steam
                lobbyDataComponent.lobbyName = SteamMatchmaking.GetLobbyData((CSteamID)lobbyIDs[i].m_SteamID, "name");
                lobbyDataComponent.playerCount = SteamMatchmaking.GetNumLobbyMembers((CSteamID)lobbyIDs[i].m_SteamID);
                lobbyDataComponent.maxPlayers = SteamMatchmaking.GetLobbyMemberLimit((CSteamID)lobbyIDs[i].m_SteamID);

                // Update UI fields with the lobby data
                lobbyDataComponent.SetLobbyData();

                // Set the proper scaling for the instantiated object
                newLobby.transform.localScale = Vector3.one;

                // Add the new lobby entry to the list
                LobbyList.Add(newLobby);
            }
        }
        
        
        /// <summary>
        /// Update the existing lobby in the UI (to avoid duplications)
        /// </summary>
        private void UpdateExistingLobby(GameObject existingLobby, CSteamID lobbyID)
        {
            var lobbyDataComponent = existingLobby.GetComponent<LobbyData>();

            // Update the lobby data for the existing lobby
            lobbyDataComponent.lobbyName = SteamMatchmaking.GetLobbyData(lobbyID, "name");
            lobbyDataComponent.playerCount = SteamMatchmaking.GetNumLobbyMembers(lobbyID);
            lobbyDataComponent.maxPlayers = SteamMatchmaking.GetLobbyMemberLimit(lobbyID);

            // Update the displayed lobby data in the UI
            lobbyDataComponent.SetLobbyData();
        }


        public void DestroyAllLobbies()
        {
            foreach (var o in LobbyList)
            {
                Destroy(o);
            }
            LobbyList.Clear();
        }
    
    }
}
