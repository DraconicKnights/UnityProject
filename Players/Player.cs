using System;
using Interfaces;
using Manager;
using Players.PlayerCore;
using Utils.Logging;
using Utils.Permissions;

namespace Players
{
    /// <summary>
    /// Player object for dealing and handling with player related content tied to NetworkPlayer Class
    /// </summary>
    public class Player : IPlayer, IDamageable
    {
        public string Name { get; set; }
        public float Health { get; set; }
        public int ID { get; set; }
        public Role Role { get; set; }
        public ulong PlayerID { get; private set; }
        public bool IsStaff { get; private set; }
        public Group PlayerGroup { get; private set; }
        public Guid Guid { get; private set; }
        public uint NetworkPlayerId { get; private set; }
        public ControlHub ControlHub { get; private set; }
        
        public Player() {}
        
        public void Initialize(PlayerData data, uint networkPlayerId, ControlHub controlHub, Group group)
        {
            Name = data.Name;
            ID = data.ID;
            PlayerID = data.PlayerID;
            Health = data.Health;
            IsStaff = data.IsStaff;
            Role = data.Role;
            PlayerGroup = group;
            Guid = data.Guid;
            NetworkPlayerId = networkPlayerId;
            ControlHub = controlHub;
            
            Server.Instance.GetPlayers.Add(ID, this);
        }
        
        // Directly modifies player health locally
        public void Damage(float value) => Health -= value;
        public void SetHealth(float value) => Health = value;
        public void AddHealth(float value) => Health += value;
        public void SetPlayerRole(Role value) => Role = value;
        public void Kick(string reason)
        {
            if (ControlHub.isLocalPlayer)
            {
                ControlHub.NetworkHandler.CmdKickPlayer(ID, reason);
            }
            else
            {
                Logger.Instance.LogError($"Error Exception: Player Control Hub Not Registered as Local Player");
            }
        }
        public void SetGroup()
        {
            if (Server.Instance.GetPlayerGroups.TryGetValue(PlayerID, out var group))
            {
                PlayerGroup = group;
            }
            else
            {
                Logger.Instance.LogError($"Player {Name} does not have a group assigned.");
                PlayerGroup = Server.Instance.PermissionManager.GetDefaultGroup();
            }
        }
        public void Ban(string reason) => ControlHub.NetworkHandler.CmdKickPlayer(ID, reason);
        public void ModifyHealth(int targetId, float value) => ControlHub.NetworkHandler.CmdSetHealth(targetId, value);
        public void Launch(int targetId, int force) => ControlHub.NetworkHandler.CmdLaunchPlayer(targetId, force);
        public bool HasPermission(PlayerPerms perm) => Server.Instance.CheckPlayerPermission(PlayerID, perm);
    }

    public enum Role
    {
        Spectator,
        Archer,
        Swordsman
    }
}
