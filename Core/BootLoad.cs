using Manager;
using UnityEngine;
using UnityEngine.SceneManagement;
using Utils;
using Utils.Core;
using Logger = Utils.Logging.Logger;

namespace Core
{
    /// <summary>
    /// Called as the game is booted
    /// </summary>
    public class BootLoad : MonoBehaviour
    {
        private GameTimer _gameTimer;

        private void Awake()
        {
            _gameTimer = GetComponent<GameTimer>();
        }

        private void Start()
        {
            if (BuildHelper.IsServerBuild())
                 InitializeServer();
            else
                InitializeClient();

        }

        private void InitializeServer()
        {
            Logger.Instance.LogInfo("[BootLoad] Server Build - Starting Server Host…");
            _gameTimer.SetTimer(5f, () =>
            {
                GameManager.Singleton.StartServerHost();
            });
        }

        private void InitializeClient()
        {
            Logger.Instance.LogInfo($"[Bootload] Client Build - Initializing Client...");
            _gameTimer.SetTimer(5f, () =>
            {
                SceneManager.LoadScene("MenuScene");
            });
        }
    }
}
