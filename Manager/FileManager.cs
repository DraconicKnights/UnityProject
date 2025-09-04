using System.Collections.Generic;
using System.IO;
using Players.PlayerCore;
using Steam.Steamworks.NET;
using UnityEngine;
using Utils;
using Utils.Permissions;
using Logger = Utils.Logging.Logger;

namespace Manager
{
    public class FileManager
    {
        public FileManager()
        {
            BootstrapConfig();
        }

        private void BootstrapConfig()
        {
            Logger.Instance.LogInfo("Bootstrapping config folders + files…");
            
            var cfgPath = Path.Combine(JsonController.BaseFolder, "Config");
            if (!Directory.Exists(cfgPath))
                Directory.CreateDirectory(cfgPath);
            
            JsonController.InitializeConfigFolder(cfgPath);
            
            // 2) Sub-folders
            var permsDir = Path.Combine(JsonController.BaseFolder, "Permissions");
            if (!Directory.Exists(permsDir))
                Directory.CreateDirectory(permsDir);
            
            
            var plugsDir = Path.Combine(JsonController.BaseFolder, "Plugins");
            if (!Directory.Exists(plugsDir))
                Directory.CreateDirectory(plugsDir);

            Logger.Instance.LogInfo($"Ensured folders: {JsonController.BaseFolder}, {permsDir}, {plugsDir}");

            // 3) Data files
            EnsureSteamUsers(permsDir);
            EnsureGroups(permsDir);
        }
        
        private void EnsureSteamUsers(string permsDir)
        {
            var fileName = "steamUsers.json";
            // build the absolute path directly from the permsDir parameter:
            var fullPath  = Path.Combine(permsDir, fileName);

            if (File.Exists(fullPath))
            {
                Logger.Instance.LogInfo($"'{fileName}' already exists – skipping.");
                return;
            }
            
            Logger.Instance.LogWarning($"'{fileName}' doesn't exist - forwarding with creation logic.");

            Logger.Instance.LogInfo($"Creating default '{fileName}'…");
            var initial = new[]
            {
                new SteamUserData
                {
                    Name      = string.Empty,
                    SteamID   = 0UL,             
                    GroupName = "Default"        
                }
            };
            var wrapper = new SteamUserDataWrapper(initial);
            GameManager.Singleton.GameUtils.SaveData(wrapper, fullPath);
        }

        private void EnsureGroups(string permsDir)
        {
            var fileName = "groups.json";
            var fullPath  = Path.Combine(permsDir, fileName);

            if (File.Exists(fullPath))
            {
                Logger.Instance.LogInfo($"'{fileName}' already exists – skipping.");
                return;
            }

            Logger.Instance.LogWarning($"'{fileName}' doesn't exist - forwarding with creation logic.");

            Logger.Instance.LogInfo($"Creating default '{fileName}'…");
            var initial = new[]
            {
                new Group("Admin",     "Admin",     "", new List<PlayerPerms>() { PlayerPerms.ModifyPlayerAccess, PlayerPerms.BanPlayer }, "Moderator"),
                new Group("Moderator", "Moderator", "", new List<PlayerPerms>() { PlayerPerms.KickPlayer, PlayerPerms.PlayerInfo },   "Helper"),
                new Group("Helper",    "Helper",    "", new List<PlayerPerms>() { PlayerPerms.PlayerInfo },                          "Default"),
                new Group("Default",   "Default",   "", new List<PlayerPerms>() { PlayerPerms.Default, PlayerPerms.KickPlayer, PlayerPerms.ModifyPlayerAccess, PlayerPerms.BanPlayer })
            };
            var wrapper = new GroupWrapper(initial);
            GameManager.Singleton.GameUtils.SaveData(wrapper, fullPath);
        }
        
    }
}