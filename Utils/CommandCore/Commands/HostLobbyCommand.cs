using System;
using Interfaces;
using Players;
using Players.PlayerCore;
using Utils.Attributes;

namespace Utils.CommandCore.Commands
{
    [Command("host", CommandContext.Client, "Hosts a private lobby for testing", "", PlayerPerms.Default)]
    public class HostLobbyCommand : ICommand
    {
        public void Execute(Player player, ArraySegment<string> arguments, out string response)
        {
            response = null;
        }
    }
}