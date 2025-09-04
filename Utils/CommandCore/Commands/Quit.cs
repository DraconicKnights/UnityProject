using System;
using Interfaces;
using Manager;
using Players;
using Players.PlayerCore;
using Utils.Attributes;

namespace Utils.CommandCore.Commands
{
    [Command("quit", CommandContext.Client, "Quits the application", "", PlayerPerms.Default)]
    public class Quit : ICommand
    {
        public void Execute(Player player, ArraySegment<string> arguments, out string response)
        {
            GameManager.Singleton.QuitGame();
            response = null;
        }
    }
}