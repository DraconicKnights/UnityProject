using System;
using System.Linq;
using Interfaces;
using Manager;
using Players;
using Players.PlayerCore;
using Utils.Attributes;
using Logger = Utils.Logging.Logger;

namespace Utils.CommandCore.Commands
{
    [Command("launch", CommandContext.Server, "Launches the player into the air", "", PlayerPerms.ModifyPlayerAccess)]
    public class LaunchCommand : ICommand
    {
        public void Execute(Player player, ArraySegment<string> arguments, out string response)
        {
            switch (arguments.Count)
            {
                case 0:
                {
                    foreach (var serverPly in Server.Instance.GetPlayers.Values)
                    {
                        GameManager.Singleton.GameTimer.SetTimer(4, () =>
                        {
                            int defaultLaunchValue = 10;
                            Logger.Instance.LogInfo($"Launching player: {serverPly.Name} with default force {defaultLaunchValue}");
                            serverPly.Launch(serverPly.ID, defaultLaunchValue);
                        });
                    }

                    break;
                }
                case 2 when int.TryParse(arguments[0], out var targetId) && int.TryParse(arguments[1], out var value):
                {
                    var targetPlayer = Server.Instance.GetPlayers.Values.FirstOrDefault(p => p.ID == targetId);

                    if (targetPlayer != null)
                    {
                        GameManager.Singleton.GameTimer.SetTimer(4, () =>
                        {
                            Logger.Instance.LogInfo($"Launching player: {targetPlayer.Name} with force {value}");
                            targetPlayer.Launch(targetPlayer.ID, value);
                        });
                    }
                    else
                    {
                        Logger.Instance.LogError($"Player with ID {targetId} not found.");
                    }

                    break;
                }
                case 2:
                    Logger.Instance.LogError("Invalid arguments. Usage: launch [playerId] [forceValue]");
                    break;
                default:
                    Logger.Instance.LogError("Invalid number of arguments. Usage: launch [playerId] [forceValue] or launch (for all players)");
                    break;
            }

            response = "Command has been run successfully";
        }
    }
}