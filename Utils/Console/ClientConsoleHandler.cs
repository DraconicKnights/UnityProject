using System.Collections.Generic;
using System.Linq;
using Core;
using Manager;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using Logger = Utils.Logging.Logger;

namespace Utils.Console
{
    public class ClientConsoleHandler : ClientInstance<ClientConsoleHandler>
    {
        [Header("Console Objects")] 
        [SerializeField] private GameObject consolePanel;
        [SerializeField] private TMP_InputField consoleInput;
        [SerializeField] private TMP_Text consoleOutput;

        public TMP_Text Console => consoleOutput;

        private List<string> commandHistory = new List<string>();
        private int historyIndex = -1;

        private Queue<string> logQueue = new Queue<string>();
        private const int maxLogCount = 100;

        public Queue<string> GetLogQueue => logQueue;
        
        protected override void Awake()
        {
            base.Awake();
            consoleInput.onSubmit.AddListener(OnInputSubmited);
            consoleInput.onValueChanged.AddListener(OnInputValueChanged);
        }

        private void OnEnable()
        {
            Application.logMessageReceived += HandleLogs;
        }

        private void OnDisable()
        {
            Application.logMessageReceived -= HandleLogs;
        }

        private void Update()
        {
            if (Keyboard.current.slashKey.wasPressedThisFrame)
            {
                ConsoleUIActivation();
            }

            if (!IsActive) return;
            if (Keyboard.current.upArrowKey.wasPressedThisFrame)
            {
                if (historyIndex >= 0 && historyIndex < commandHistory.Count)
                {
                    consoleInput.text = commandHistory[historyIndex];
                }
            }

            if (Keyboard.current.tabKey.wasPressedThisFrame)
            {
                AutoCompleteCommand();
            }
        }

        private void ConsoleUIActivation()
        {
            if (!consolePanel.activeSelf)
            {
                consolePanel.SetActive(true);
                IsActive = true;
                consoleInput.Select();
            }
            else
            {
                consolePanel.SetActive(false);
                IsActive = false;
            }
        }

        private void HandleLogs(string logString, string stackTrace, LogType logType)
        {
            logQueue.Enqueue($"{logString}");
            while (logQueue.Count > maxLogCount)
                logQueue.Dequeue();

            UpdateConsoleOutput();
        }
        
        private void UpdateConsoleOutput()
        {
            consoleOutput.text = string.Join("\n", logQueue.ToArray());
        }

        private void OnInputValueChanged(string input)
        {
            var words = input.Split(' ');
            
            var lastWord = words[^1];
            if (GameManager.Singleton.CommandCore.GetCommands.Keys.Contains(lastWord))
            {
                Logger.Instance.LogInfo($"Suggested command: {lastWord}");
            }
        }

        private void OnInputSubmited(string inputText)
        {

            historyIndex = commandHistory.Count;
            consoleInput.text = "";

            string[] values = inputText.Split(' ');
            string commandName = values[0].ToLower();

            if (!string.IsNullOrWhiteSpace(commandName))
            {
                GameManager.Singleton.CommandCore.ExecuteCommand(commandName,
                    !GameManager.Singleton.IsSessionActive
                        ? null
                        : GameManager.Singleton.ClientHub, values.Skip(1).ToArray());
            }
            else
            {
                Logger.Instance.LogError($"{commandName} is not a registered command");
            }
        }

        private void AutoCompleteCommand()
        {
            var inputText = consoleInput.text;
            var words = inputText.Split(' ');

            var validCommands = GameManager.Singleton.CommandCore.GetCommands;

            if (words.Length <= 0) return;
            var lastWords = words[^1];

            if (!validCommands.ContainsKey(lastWords)) return;
            var matchingCommand = validCommands.First().Key;
            consoleInput.text = inputText.Replace(lastWords, matchingCommand);
        }
        
        public bool IsActive { get; private set; }
    }
}