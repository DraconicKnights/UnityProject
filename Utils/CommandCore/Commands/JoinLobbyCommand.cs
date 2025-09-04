using System;
using Interfaces;
using Players;
using Players.PlayerCore;

namespace Utils.CommandCore.Commands
{
    [Attributes.Command("join", CommandContext.Client, "joins a local test lobby", "", PlayerPerms.Default)]
    public class JoinLobbyCommand : ICommand
    {
        public void Execute(Player player, ArraySegment<string> arguments, out string response)
        {
            response = null;
        }
    }
}