using Players;
using Utils.Permissions;

namespace Interfaces
{
    /// <summary>
    /// Player Details and Role info
    /// </summary>
    public interface IPlayer
    {
        public string Name { get; set; }
        public float Health { get; }
        public int ID { get; set; }
        public Role Role { get; set; }
        public ulong PlayerID { get; }
        public bool IsStaff { get; }
        public Group PlayerGroup { get; }
    }
}