using System;
using System.Linq;
using Interfaces;
using Manager;
using Players;
using Players.PlayerCore;

namespace Utils.CommandCore.Commands
{
    [Attributes.Command("netplayer", CommandContext.Server,
        "Manage test network players: create, remove, list",
        "<create|remove|list> [args]",
        PlayerPerms.ModifyPlayerAccess)]
    public class CreateNetworkPlayer : ICommand
    {
        public void Execute(Player player, ArraySegment<string> arguments, out string response)
        {
            var args = arguments.Array;
            var offset = arguments.Offset;
            var count = arguments.Count;
            var mgr = GameNetworkManager.Singleton;

            if (count == 0)
            {
                response = "Usage: netplayer <create|remove|list> [name|connId]";
                return;
            }

            var sub = args![offset].ToLowerInvariant();
            switch (sub)
            {
                case "create":
                {
                    var name = count > 1 ? args[offset + 1] : "TestPlayer";
                    var entry = mgr.SpawnTestPlayer(name);
                    response =
                        $"[Created] '{entry.Name}' ConnID={entry.ConnectionId}, NetID={entry.NetId}, SteamID={entry.SteamId}";
                    break;
                }

                case "remove":
                {
                    if (count < 2 || !int.TryParse(args[offset + 1], out var connId))
                    {
                        response = "Usage: netplayer remove <ConnID>";
                        break;
                    }

                    var ok = mgr.RemoveTestPlayer(connId);
                    response = ok
                        ? $"[Removed] test player with ConnID={connId}"
                        : $"No test player found with ConnID={connId}";
                    break;
                }

                case "list":
                {
                    var list = mgr.ListTestPlayers().ToList();
                    if (!list.Any())
                    {
                        response = "No active test players.";
                    }
                    else
                    {
                        var lines = list
                            .Select(e => $"'{e.Name}': ConnID={e.ConnectionId}, NetID={e.NetId}, SteamID={e.SteamId}");
                        response = "Active test players:\n" + string.Join($"\n", lines);
                    }

                    break;
                }

                default:
                    response = "Unknown subcommand. Use create, remove or list.";
                    break;
            }
        }
    }
}