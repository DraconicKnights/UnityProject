using System;
using System.Reflection;
using Interfaces;
using Manager;
using Players;
using Players.PlayerCore;
using Utils.Attributes;
using Logger = Utils.Logging.Logger;

namespace Utils.CommandCore.Commands
{
    [Command("help", CommandContext.Client, "Displays all commands", "", PlayerPerms.Default)]
    public class Help : ICommand
    {
        public void Execute(Player player, ArraySegment<string> arguments, out string response)
        {
            Logger.Instance.LogOutput($"Commands");
            foreach (var (commandValue, value) in GameManager.Singleton.CommandCore.GetCommands)
            {
                var commandInfo = value.GetType().GetCustomAttribute<CommandAttribute>();
                Logger.Instance.LogOutput($"- {commandValue}: {commandInfo.CommandDescription} - {commandInfo.CommandFormat}");
            }

            response = "All valid in-game commands have been shown above";
        }
    }
}