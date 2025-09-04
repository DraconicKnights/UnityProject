using System;

namespace Players.PlayerCore
{
    /// <summary>
    /// Player perms enum for permission handling 
    /// </summary>
    [Serializable]
    public enum PlayerPerms
    {
        Default,
        PlayerInfo,
        ModifyPlayerAccess,
        KickPlayer,
        BanPlayer,
    }
}