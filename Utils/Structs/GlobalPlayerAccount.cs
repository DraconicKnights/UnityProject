using System.Collections.Generic;
using Newtonsoft.Json;
using Players.PlayerCore;

namespace Utils.Structs
{
    public class GlobalPlayerAccount
    {
        public int ID { get; set; }
        public string PlayerName { get; set; }
        public ulong PlayerSteamId { get; set; }
        public string DeviceId { get; set; }
        public bool IsStaff { get; set; }
        public bool HasGlobalPerms { get; set; }
        public bool GlobalBan { get; set; }
        public string GlobalGroupName { get; set; }
        [JsonProperty("global_groups")]
        public List<GlobalGroup> GlobalGroups { get; set; } = new();

        public override string ToString()
        {
            return $"{nameof(ID)}: {ID}, {nameof(PlayerName)}: {PlayerName}, {nameof(PlayerSteamId)}: {PlayerSteamId}, {nameof(DeviceId)}: {DeviceId}, {nameof(IsStaff)}: {IsStaff}, {nameof(HasGlobalPerms)}: {HasGlobalPerms}, {nameof(GlobalBan)}: {GlobalBan}, {nameof(GlobalGroupName)}: {GlobalGroupName}, {nameof(GlobalGroups)}: {GlobalGroups}";
        }
    }

    public class GlobalGroup
    {
        public string GroupName { get; set; }
        public string GroupBadge { get; set; }
        public string GroupColour { get; set; }
        public List<PlayerPerms> Permissions { get; set; } = new();
        public string ParentGroupName { get; set; }
    }
}