using Mirror;

namespace Network
{
    public struct PlayerNetworkMessage : NetworkMessage
    {
        public string Name;
        public ulong PlayerID;
        
        // ctor for “real” players
        public PlayerNetworkMessage(string name, ulong steamId)
        {
            Name     = name;
            PlayerID = steamId;
        }
    }
}