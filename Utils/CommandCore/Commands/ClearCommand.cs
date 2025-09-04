using System;
using Interfaces;
using Players;
using Players.PlayerCore;
using Utils.Attributes;
using Utils.Console;

namespace Utils.CommandCore.Commands
{
    [Command("clear", CommandContext.Client, "Clears the console text", "", PlayerPerms.Default)]
    public class ClearCommand : ICommand
    {
        public void Execute(Player player, ArraySegment<string> arguments, out string response)
        {
            ClientConsoleHandler.Instance.GetLogQueue.Clear();
            ClientConsoleHandler.Instance.Console.text = "";
            response = "Console has been cleared successfully";
        }
    }
}