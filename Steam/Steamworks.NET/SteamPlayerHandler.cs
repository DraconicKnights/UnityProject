using System.Collections;
using Core;
using Steamworks;
using UnityEngine;
using Utils.Core;

namespace Steam.Steamworks.NET
{
    /// <summary>
    /// Steam Player Handler
    /// This will be re-worked for a better server apporach.
    /// </summary>
    public class SteamPlayerHandler : ClientSingleton<SteamPlayerHandler>
    {
        public string PlayerSteamName { get; private set; }
        public ulong PlayerSteamID { get; private set; }

        protected override void Awake()
        {
            base.Awake();
        }

        private void Start()
        {
            StartCoroutine(InitializeSteamData());
        }

        private IEnumerator InitializeSteamData()
        {
            // wait until SteamManager.Initialized becomes true
            yield return new WaitUntil(() => SteamManager.Initialized);
            
            GetPlayerSteamName();
            GetPlayerSteamID();
        }

        private void GetPlayerSteamName()
        {
            PlayerSteamName = BuildHelper.IsServerBuild() ? "Server" : SteamFriends.GetPersonaName();
        }

        private void GetPlayerSteamID()
        {
            PlayerSteamID = SteamUser.GetSteamID().m_SteamID;
        }
    }
}