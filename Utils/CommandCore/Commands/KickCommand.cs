using System;
using System.Linq;
using Interfaces;
using Manager;
using Players;
using Players.PlayerCore;
using Utils.Attributes;
using Utils.Logging;

namespace Utils.CommandCore.Commands
{
    [Command("kick", CommandContext.Server, "Kicks a player from the server", "", PlayerPerms.KickPlayer)]
    public class KickCommand : ICommand
    {
        public void Execute(Player player, ArraySegment<string> arguments, out string response)
        {
            if (arguments.Count < 1)
            {
                Logger.Instance.LogInfo("Kick command failed: no player ID provided.");
                response = null;
                return;
            }

            if (!int.TryParse(arguments[0], out int playerId))
            {
                Logger.Instance.LogInfo("Kick command failed: invalid player ID.");
                response = null;
                return;
            }

            string kickReason = arguments.Count > 1 ? string.Join(" ", arguments.Skip(1)) : "No reason provided";

            if (!Server.Instance.TryGetPlayerByID(playerId, out var target))
            {
                response = null;
                return;
            }
            
            Server.Instance.ServerKickPlayer(player, target.ID, kickReason);
            response = null;
        }
    }
}