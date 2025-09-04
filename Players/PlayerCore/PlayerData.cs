using System;

namespace Players.PlayerCore
{
    public struct PlayerData
    {
        public string Name;
        public int ID;
        public ulong PlayerID;
        public float Health;
        public Role Role;
        public bool IsStaff;
        public string Group { get; set; }
        public Guid Guid;
    }
}