using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using Manager;
using Newtonsoft.Json;
using Players.PlayerCore;
using Steam.Steamworks.NET;
using UnityEngine.Networking;
using Utils.Logging;
using Utils.Structs;

namespace Utils.Permissions
{
    public class PermissionManager
    {
        private Dictionary<string, Group> _groupDefinitions; // Group name to Group object mapping
        private Dictionary<ulong, string> _localPlayerGroups; // SteamID to configured local GroupName

        public Action<Group> OnGroupAdded;
        
        public PermissionManager()
        {
            _groupDefinitions = new Dictionary<string, Group>(); // Initialize group definitions
            _localPlayerGroups = new Dictionary<ulong, string>();
            
            LoadGroupsFromConfig();
            LoadPlayerGroupsFromConfigAsync();
        }

        // Main method for assigning group to a player on connection
        public async Task AssignGroupOnPlayerConnect(ulong steamId, string playerName)
        {
            // Check if the player already has an assigned group in the server
            if (Server.Instance.GetPlayerGroups.ContainsKey(steamId))
            {
                Logger.Instance.LogInfo($"Player {playerName} with SteamID {steamId} already has an assigned group.");
                return; // Skip re-assignment if the player already has a group
            }

            try
            {
                // Fetch global player account (if available)
                var globalAccount = await GetGlobalPlayerAccountFromApi(steamId);
                
                Logger.Instance.LogInfo($"Global Account retrieved for {playerName}");
                Logger.Instance.LogInfo($"Global Account: {JsonConvert.SerializeObject(globalAccount)}");
                Logger.Instance.LogInfo($"Global Account: {JsonConvert.SerializeObject(globalAccount?.GlobalGroups)} global groups");
                
                Group assignedGroup;

                if (globalAccount != null && globalAccount.GlobalGroups.Any())
                {
                    Logger.Instance.LogInfo($"Global Groups retrieved for {playerName}");
                    assignedGroup = AssignGlobalGroups(globalAccount);
                }
                else
                {
                    // If no global group, check for a local group
                    Logger.Instance.LogInfo($"No global group found for {playerName}. Checking for local group.");
                    assignedGroup = AssignLocalGroup(steamId);
                }

                // If no group found (neither global nor local), assign a default group
                if (globalAccount == null && assignedGroup == null)
                {
                    Logger.Instance.LogWarning($"No valid group found for {playerName}. Assigning default group.");
                    assignedGroup = GetDefaultGroup();
                }
                
                OnGroupAdded?.Invoke(assignedGroup);

                // Store the assigned group
                Server.Instance.GetPlayerGroups.Add(steamId, assignedGroup);
                Logger.Instance.LogInfo($"Assigned group '{assignedGroup.GroupName}' to player '{playerName}' with SteamID {steamId}.");
            }
            catch (Exception e)
            {
                Logger.Instance.LogError($"Error while assigning group for player {playerName}: {e.Message}");
            }
        }

        private Group AssignGlobalGroups(GlobalPlayerAccount globalAccount)
        {
            // Merge global groups if available
            Group mergedGroup = new Group();
            
            foreach (var globalGroup in globalAccount.GlobalGroups ?? Enumerable.Empty<GlobalGroup>())
            {
                // 1) guard against null/empty group names from the API
                if (string.IsNullOrEmpty(globalGroup.GroupName))
                {
                    Logger.Instance.LogWarning(
                        $"[Perm] Skipping global group because its name was null or empty.");
                    continue;
                }

                if (_groupDefinitions.ContainsKey(globalGroup.GroupName))
                {
                    // merge into the existing definition
                    var existing = _groupDefinitions[globalGroup.GroupName];
                    mergedGroup.GroupName   = existing.GroupName;
                    mergedGroup.GroupBadge  = existing.GroupBadge;
                    mergedGroup.GroupColour = existing.GroupColour;
                    mergedGroup.Permissions = new List<PlayerPerms>(existing.Permissions);

                    // add any new perms
                    foreach (var perm in globalGroup.Permissions
                                 .Where(p => !mergedGroup.Permissions.Contains(p)))
                        mergedGroup.Permissions.Add(perm);
                }
                else
                {
                    // brand-new group: take it wholesale
                    mergedGroup = new Group
                    {
                        GroupName   = globalGroup.GroupName,
                        GroupBadge  = globalGroup.GroupBadge,
                        GroupColour = globalGroup.GroupColour,
                        Permissions = new List<PlayerPerms>(globalGroup.Permissions)
                    };
                    _groupDefinitions[mergedGroup.GroupName] = mergedGroup;
                }
            }

            return mergedGroup;
        }

        private Group AssignLocalGroup(ulong steamId)
        {
            if (_localPlayerGroups.TryGetValue(steamId, out var groupName) &&
                _groupDefinitions.TryGetValue(groupName, out var group))
            {
                return group;
            }
            return null;
        }

        public Group GetDefaultGroup()
        {
            // Return the default group
            return _groupDefinitions.ContainsKey("Default") ? _groupDefinitions["Default"] : null;
        }

        private async Task<GlobalPlayerAccount?> GetGlobalPlayerAccountFromApi(ulong steamId)
        {
            var url = $"{API.APICore.GetURL}/api/players/{steamId}";
            using var webRequest = UnityWebRequest.Get(url);
            await ToTask(webRequest.SendWebRequest());

            if (webRequest.result == UnityWebRequest.Result.Success)
            {
                var json = webRequest.downloadHandler.text;
                return JsonConvert.DeserializeObject<GlobalPlayerAccount>(json);
            }

            Logger.Instance.LogError(
                $"Failed to fetch global account for SteamID {steamId}. Error: {webRequest.error}"
            );
            return null;
        }

        private Task ToTask(UnityWebRequestAsyncOperation asyncOperation)
        {
            var tcs = new TaskCompletionSource<object?>();
            asyncOperation.completed += (_) => tcs.SetResult(null);
            return tcs.Task;
        }
            
            private void LoadGroupsFromConfig()
            {
                if (GameManager.Singleton == null || GameManager.Singleton.GameUtils == null)
                {
                    Logger.Instance.LogError("GameManager or GameUtils is null. Cannot load group definitions.");
                    return;
                }
                
                var permsDir = Path.Combine(JsonController.BaseFolder, "Config", "Permissions");
                var fullPath = Path.Combine(permsDir, "groups.json");

                var groups = GameManager.Singleton.GameUtils.LoadData<Group[]>(fullPath);
                if (groups != null)
                {
                    foreach (var group in groups)
                    {
                        // Load and allow access to non-sensitive groups only
                        _groupDefinitions[group.GroupName] = group;
                        Logger.Instance.LogInfo($"Loaded group: {group.GroupName} with permissions: {string.Join(", ", group.Permissions)}");
                    }

                    foreach (var group in _groupDefinitions.Values)
                    {
                        ApplyInheritance(group);
                    }
                }
                else
                {
                    Logger.Instance.LogError("Failed to load groups from 'groups.json'.");
                }
            }
            
            private Task LoadPlayerGroupsFromConfigAsync()
            {
                var permsDir = Path.Combine(JsonController.BaseFolder, "Config", "Permissions");
                var fullPath = Path.Combine(permsDir, "steamUsers.json");
                var playerData = GameManager.Singleton.GameUtils.LoadData<SteamUserData[]>(fullPath);
                if (playerData == null)
                {
                    Logger.Instance.LogError("Failed to load player data from 'steamUsers.json'. LoadData returned null.");
                }
                else
                {
                    foreach (var entry in playerData)
                    {
                        _localPlayerGroups[entry.SteamID] = entry.GroupName;
                        Logger.Instance.LogInfo($"Configured local group for SteamID {entry.SteamID}: {entry.GroupName}");
                    }
                }
                return Task.CompletedTask;
            }


            private void ApplyInheritance(Group group)
            {
                if (!string.IsNullOrEmpty(group.ParentGroupName) && _groupDefinitions.ContainsKey(group.ParentGroupName))
                {
                    var parentGroup = _groupDefinitions[group.ParentGroupName];
                    foreach (var perm in parentGroup.Permissions.Where(perm => !group.Permissions.Contains(perm)))
                    {
                        group.Permissions.Add(perm); // Inherit permissions from parent
                    }
                }
            }
    }
}