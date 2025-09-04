using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Interfaces;
using Manager;
using Utils.Enums;
using Utils.Logging;

namespace Utils.PluginCore
{
    /// <summary>
    /// Plugin Manager used for registering and enabling custom plugins
    /// </summary>
    public class PluginManager
    {
        private readonly List<IPlugin> _loadedPlugins = new();
        public void LoadPlugins(string pluginDirectory)
        {
            try
            {
                if (!Directory.Exists(pluginDirectory))
                {
                    Logger.Instance.LogInfo($"[Server] Plugin directory '{pluginDirectory}' does not exist. Creating it now.");
                    Directory.CreateDirectory(pluginDirectory);
                }
                else
                {
                    Logger.Instance.LogInfo($"[Server] Plugin directory '{pluginDirectory}' already exists");
                }
            
                var pluginFiles = Directory.GetFiles(pluginDirectory, "*.dll");

                if (pluginFiles.Length == 0) 
                {
                    Logger.Instance.LogInfo("No plugins found in the directory.");
                    return;
                }
            
                foreach (var pluginFile in pluginFiles)
                {
                    var assembly = Assembly.LoadFile(pluginFile);
                    foreach (var type in assembly.GetTypes())
                    {
                        if (!typeof(IPlugin).IsAssignableFrom(type)) continue;
                        var plugin = (IPlugin)Activator.CreateInstance(type);
                        GetPlugins.Add(plugin);
                        plugin.OnEnable();
                        
                        RegisterPluginEvents(plugin);
                        RegisterPluginCommands(plugin);
                        
                        Logger.Instance.LogInfo($"Loaded plugin: {plugin.Name} v{plugin.Version} created by: {plugin.Author}");
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.Instance.LogError($"Error loading plugins: {ex.Message}");
                throw;
            }
        }
        
        private void RegisterPluginCommands(IPlugin plugin)
        {
            foreach (var command in plugin.GetCommands())
            {
                GameManager.Singleton.CommandCore.RegisterCommand(command);
            }
        }
        
        private void RegisterPluginEvents(IPlugin plugin)
        {
            foreach (var handlerClass in plugin.GetEventHandlers())
            {
                // Register this plugin's event handlers to the ServerEventHandler
                Server.Instance.ServerEventHandler.RegisterEvents(handlerClass);
            }
        }
        
        private void UnregisterPluginCommands(IPlugin plugin)
        {
            foreach (var command in plugin.GetCommands())
            {
                GameManager.Singleton.CommandCore.UnregisterCommand(command);
            }
        }

        private void UnregisterPluginEvents(IPlugin plugin)
        {
            foreach (var handlerClass in plugin.GetEventHandlers())
            {
                // Unregister this plugin's event handlers from the ServerEventHandler
                Server.Instance.ServerEventHandler.UnregisterEvents(handlerClass);
            }
        }

        public void UnloadPlugins()
        {
            foreach (var plugin in _loadedPlugins)
            {
                UnregisterPluginEvents(plugin);  // Unregister the plugin's events
                UnregisterPluginCommands(plugin);
                plugin.OnDisable();
                Logger.Instance.LogInfo($"Unloaded plugin: {plugin.Name}");
            }
            GetPlugins.Clear();
        }

        public void TriggerEvent<T>(ServerEventType eventType, T eventArgs)
        {
            foreach (var plugin in _loadedPlugins)
            {
                plugin.OnEvent(eventType, eventArgs);
            }
        }
        
        public List<IPlugin> GetPlugins => _loadedPlugins;
    }
}