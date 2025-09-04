using System;

namespace Steam.Steamworks.NET
{
    [Serializable]
    public class SteamUserData
    {
        public string Name;
        public ulong SteamID;
        public string GroupName;

        public SteamUserData()
        {
        }
        
        public SteamUserData(string name, ulong steamID, string groupName)
        {
            Name = name;
            SteamID = steamID;
            GroupName = groupName;
        }
        
    }
    
    [Serializable]
    public class SteamUserDataWrapper
    {
        public SteamUserData[] users;

        public SteamUserDataWrapper(SteamUserData[] users)
        {
            this.users = users;
        }
    }
}