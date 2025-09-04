using System;
using Players;

namespace Interfaces
{
    public interface ICommand
    {
        void Execute(Player player, ArraySegment<string> arguments, out string response);
    }
}