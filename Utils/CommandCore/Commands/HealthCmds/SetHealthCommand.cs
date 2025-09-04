using System;
using Interfaces;
using Manager;
using Players;
using Players.PlayerCore;
using Utils.Logging;

namespace Utils.CommandCore.Commands.HealthCmds
{
    [Attributes.Command("sethealth", CommandContext.Server, "Sets or modify the Health of a Player", "", PlayerPerms.ModifyPlayerAccess)]
    public class SetHealthCommand : ICommand
    {
        public void Execute(Player player, ArraySegment<string> arguments, out string response)
        {
            // Parse the health value from the arguments
            if (arguments.Count < 1 || !float.TryParse(arguments[0], out float newHealth))
            {
                // Log the invalid arguments
                Logger.Instance.LogInfo($"Invalid arguments. Usage: /health <amount> [playerID]");
                response = null;
                return;
            }

            switch (arguments.Count)
            {
                // If no player ID is specified, set the health of the player executing the command
                case 1:
                    player.ControlHub.NetworkHandler.CmdSetHealth(player.ID, newHealth);
                    break;
                // If a player ID is specified, set the health of the targeted player
                case > 1 when int.TryParse(arguments[1], out int targetPlayerId):
                {
                    // Find the player with the specified ID and set their health
                    foreach (var target in Server.Instance.GetPlayers.Values)
                    {
                        if (target.ID != targetPlayerId)
                        {
                            response = null;
                            return;
                        }

                        target.ModifyHealth(target.ID, newHealth);
                    }

                    break;
                }
            }

            response = null;
        }
    }
}