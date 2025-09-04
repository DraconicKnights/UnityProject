using System;
using Interfaces;
using Players;
using Players.PlayerCore;

namespace Utils.CommandCore.Commands.HealthCmds
{
    [Attributes.Command("setdamage", CommandContext.Server, "Sets or modify the Health of a Player", "", PlayerPerms.ModifyPlayerAccess)]
    public class SetDamageCommand : ICommand
    {
        public void Execute(Player player, ArraySegment<string> arguments, out string response)
        {
            response = null;
        }
    }
}