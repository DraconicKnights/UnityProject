using System;
using Players.PlayerCore;
using Utils.CommandCore;

namespace Utils.Attributes
{
    /// <summary>
    /// Represents an attribute used to mark a class as a command.
    /// </summary>
    [AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
    public class CommandAttribute : Attribute
    {
        /// <summary>
        /// Represents a command attribute for marking a class as a command.
        /// </summary>
        /// <remarks>
        /// Use this attribute to mark a class as a command. The command can be executed by providing the command name and arguments.
        /// </remarks>
        public string CommandName { get; }

        /// <summary>
        /// Represents the context in which a command can be executed.
        /// </summary>
        public CommandContext CommandContext { get; }

        /// <summary>
        /// Represents the description of a command.
        /// </summary>
        public string CommandDescription { get; }

        /// <summary>
        /// Represents the format of a command.
        /// </summary>
        public string CommandFormat { get; }

        /// <summary>
        /// Represents the permission required for a player to use a command.
        /// </summary>
        public PlayerPerms PlayerPerm { get; }

        /// <summary>
        /// Attribute to mark a class as a command.
        /// </summary>
        public CommandAttribute(string commandName, CommandContext commandContext, string commandDescription, string commandFormat, PlayerPerms playerPerm)
        {
            CommandName = commandName;
            CommandContext = commandContext;
            CommandDescription = commandDescription;
            CommandFormat = commandFormat;
            PlayerPerm = playerPerm;
        }
    }
}