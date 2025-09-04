using System;
using Interfaces;
using Manager;
using Players;
using Players.PlayerCore;
using Utils.Attributes;
using Utils.Logging;

namespace Utils.CommandCore.Commands
{
    [Command("list", CommandContext.Server, "Returns a list of all players currently in the server", "", PlayerPerms.PlayerInfo)]
    public class ListCommand : ICommand
    {
        public void Execute(Player player, ArraySegment<string> arguments, out string response)
        {
            Logger.Instance.LogOutput($"Player List");
            foreach (var players in Server.Instance.GetPlayers.Values)
            {
                var formattedGroupName = $"<color={player.PlayerGroup.GroupColour}>[{player.PlayerGroup.GroupBadge}]</color>";

                // Log the output with the group color and name
                Logger.Instance.LogOutput($"Name: {players.Name},  ID: {players.ID}, Rank: {formattedGroupName}");
                foreach (var value in Server.Instance.GetPlayerGroups.Values)
                {
                    Logger.Instance.LogOutput($"Player Groups mapping: {value.GroupName}");
                }
            }

            response = null;
        }
    }
}