using System;
using Interfaces;
using Manager;
using Players;
using Players.PlayerCore;
using Utils.Attributes;

namespace Utils.CommandCore.Commands
{
    [Command("leave", CommandContext.Server, "Will Disconnect you from the server and return you to the main menu", "", PlayerPerms.Default)]
    public class LeaveCommand : ICommand
    {
        public void Execute(Player player, ArraySegment<string> arguments, out string response)
        {
            GameManager.Singleton.LeaveServer();
            response = null;
        }
    }
}