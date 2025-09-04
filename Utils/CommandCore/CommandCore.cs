using System;
using System.Collections.Generic;
using System.Reflection;
using Interfaces;
using Manager;
using Players.PlayerCore;
using UnityEngine;
using Utils.Attributes;
using Logger = Utils.Logging.Logger;

namespace Utils.CommandCore
{
    public class CommandCore
    {
        private readonly Dictionary<string, ICommand> _registeredCommands = new();
        public Dictionary<string, ICommand> GetCommands => _registeredCommands;

        public CommandCore()
        {
            RegisterCommands();
        }
        
        public void RegisterCommand(ICommand command)
        {
            var commandAttribute = command.GetType().GetCustomAttribute<CommandAttribute>();
            if (commandAttribute != null)
            {
                _registeredCommands[commandAttribute.CommandName] = command;
            }
        }
        
        public void UnregisterCommand(ICommand command)
        {
            var commandAttribute = command.GetType().GetCustomAttribute<CommandAttribute>();
            if (commandAttribute != null)
            {
                _registeredCommands.Remove(commandAttribute.CommandName);
            }
        }

        private void RegisterCommands()
        {
            var commandTypes = Assembly.GetExecutingAssembly().GetTypes();

            try
            {
                foreach (var type in commandTypes)
                {
                    var attribute = type.GetCustomAttribute<CommandAttribute>();

                    if (attribute == null) continue;
                    if (Activator.CreateInstance(type) is ICommand commandInstance)
                    {
                        _registeredCommands.Add(attribute.CommandName, commandInstance);
                    }
                }
            }
            catch (Exception e)
            {
                Debug.Log(e);
            }
        }
        
        public void ExecuteCommand(string commandName, ControlHub controlHub, string[] args)
        {
            if (!_registeredCommands.TryGetValue(commandName, out var command))
            {
                Logger.Instance.LogError($"'{commandName}' is not a valid command");
                return;
            }

            var attr = command.GetType().GetCustomAttribute<CommandAttribute>();
            if (attr == null)
            {
                Logger.Instance.LogError($"Command '{commandName}' is missing its CommandAttribute");
                return;
            }

            bool isServerConsole = controlHub == null && Core.BuildHelper.IsServerBuild();
            bool isInGamePlayer  = controlHub != null;

            // 1) Context check
            switch (attr.CommandContext)
            {
                case CommandContext.Server:
                    // allowed from dedicated‐server console, or from an in‐game player with the proper perm
                    // Needs to be checked within server build.
                    if (!isServerConsole && !isInGamePlayer)
                    {
                        Logger.Instance.LogError($"'{commandName}' can only run on the server");
                        return;
                    }
                    break;

                case CommandContext.Client:
                    // only allowed from a client in the menu/in‐game
                    // Should work fine and not require any checks.
                    if (!isInGamePlayer)
                    {
                        Logger.Instance.LogError($"'{commandName}' can only run from client UI");
                        return;
                    }
                    break;

                default:
                    Logger.Instance.LogError($"Unknown context for '{commandName}'");
                    return;
            }

            // 2) Permission check (skip for pure server‐console)
            if (isInGamePlayer)
            {
                if (!ValidateControlHub(controlHub, attr.PlayerPerm))
                {
                    Logger.Instance.LogError($"You do not have permission to run '{commandName}'");
                    return;
                }
            }

            // 3) Finally execute
            Logger.Instance.LogInfo($"Executing '{commandName}'...");
            command.Execute(
                // pass null for player if this was a server console invocation
                isInGamePlayer ? controlHub.Player : null,
                new ArraySegment<string>(args),
                out var response
            );

            if (!string.IsNullOrEmpty(response))
                Logger.Instance.LogOutput(response);
        }

        private bool ValidateControlHub(ControlHub controlHub, PlayerPerms requiredPermission)
        {
            if (controlHub == null)
            {
                Logger.Instance.LogError("ControlHub is null. Cannot execute command.");
                return false;
            }

            if (controlHub.Player == null)
            {
                Logger.Instance.LogError("Player is null. Cannot execute command.");
                return false;
            }

            if (!controlHub.Player.HasPermission(requiredPermission))
            {
                Logger.Instance.LogError("You don't have permission to use this command");
                return false;
            }

            return true;
        }
    }

    public enum CommandContext
    {
        Client, Server
    }
}