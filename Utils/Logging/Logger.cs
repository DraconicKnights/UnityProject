using System;
using System.Collections.Generic;
using Core;
using UnityEngine;
using Utils.Core;

namespace Utils.Logging
{
    [DefaultExecutionOrder(-1000)]
    public class Logger : ClientInstance<Logger>
    {
        [Header("Settings")]
        private Dictionary<string, Color> logColors = new Dictionary<string, Color>
        {
            { "Info", Color.green },
            { "Warning", Color.yellow },
            { "Error", Color.red },
            { "Output", Color.cyan},
            // Add more log types and colors as needed
        };
        
        private readonly Dictionary<string, string> terminalLogColors = new Dictionary<string, string>
        {
            { "Info", "\u001b[32m" },     // Green
            { "Warning", "\u001b[33m" },  // Yellow
            { "Error", "\u001b[31m" },    // Red
            { "Output", "\u001b[36m" }    // Cyan
        };

        private bool IsServerEnvironment => BuildHelper.IsServerBuild();

        private void Log(string type, string message)
        {
            string timestamp = $"[{DateTime.Now:HH:mm:ss}]";

            if (IsServerEnvironment)
            {
                // Server environment - use ANSI color codes
                if (terminalLogColors.TryGetValue(type, out string colorCode))
                {
                    System.Console.WriteLine($"{colorCode}{timestamp} [{type}]: {message}\u001b[0m");
                }
                else
                {
                    System.Console.WriteLine($"{timestamp} [Unknown]: {message}");
                }
            }
            else
            {
                // Unity environment - use Unity's rich text formatting
                if (logColors.TryGetValue(type, out Color color))
                {
                    string htmlColor = ColorUtility.ToHtmlStringRGB(color);
                    string formattedMessage = $"{timestamp} <color=#{htmlColor}><b>[{type}]:</b> {message}</color>";
                    Debug.Log(formattedMessage);
                }
                else
                {
                    Debug.LogWarning($"Unknown log type: {type}");
                }
            }
        }

        public void LogInfo(string message) => Log("Info", message);
        public void LogWarning(string message) => Log("Warning", message);
        public void LogError(string message) => Log("Error", message);
        public void LogOutput(string message) => Log("Output", message);
    }
}