using System;
using System.Collections.Generic;
using Newtonsoft.Json;
using Players.PlayerCore;

namespace Utils.Permissions
{
    [Serializable]
    public class Group
    {
        [JsonProperty("group_name")] public string GroupName;

        [JsonProperty("group_badge")] public string GroupBadge;

        [JsonProperty("group_colour")] public string GroupColour;

        [JsonProperty("Permissions")]
        public List<PlayerPerms> Permissions;
        public string ParentGroupName;

        public Group(string groupName, string groupBadge, string groupColour, List<PlayerPerms> permissions, string parentGroupName = null)
        {
            GroupName = groupName;
            GroupBadge = groupBadge;
            GroupColour = groupColour;
            Permissions = permissions;
            ParentGroupName = parentGroupName;
        }
        
        // Parameterless constructor (optional)
        public Group() 
        {
            Permissions = new List<PlayerPerms>();
        }

        public bool HasPermission(PlayerPerms perm, Dictionary<string, Group> groupDefinitions)
        {
            if (Permissions.Contains(perm))
            {
                return true;
            }

            if (!string.IsNullOrEmpty(ParentGroupName) && groupDefinitions.ContainsKey(ParentGroupName))
            {
                return groupDefinitions[ParentGroupName].HasPermission(perm, groupDefinitions);
            }

            return false;
        }
    }
    
    [Serializable]
    public class GroupWrapper
    {
        public Group[] Groups;
        public GroupWrapper(Group[] groups)
        {
            Groups = groups;
        }
    }
}