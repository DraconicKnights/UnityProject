using System;
using System.Collections.Concurrent;
using System.Threading.Tasks;
using Manager;
using UnityEngine;

namespace Utils.Console
{
    [DefaultExecutionOrder(-100)]
    public class ServerConsoleHandler : MonoBehaviour
    {
        private readonly ConcurrentQueue<string> _queue = new();

        private void Awake()
        {
            if (!Core.BuildHelper.IsServerBuild())
            {
                enabled = false;
                return;
            }

            // background thread reading from standard in
            Task.Run(() =>
            {
                while (true)
                {
                    var line = System.Console.ReadLine();
                    if (!string.IsNullOrWhiteSpace(line))
                        _queue.Enqueue(line);
                }
            });
        }

        private void Update()
        {
            while (_queue.TryDequeue(out var cmdLine))
                Process(cmdLine);
        }

        private void Process(string line)
        {
            var parts = line.Trim().Split(' ');
            var name  = parts[0];
            var args  = parts.Length > 1 ? parts[1..] : Array.Empty<string>();

            // null controlHub == “server console” context  
            GameManager.Singleton.CommandCore.ExecuteCommand(name, null, args);
        }

    }
}