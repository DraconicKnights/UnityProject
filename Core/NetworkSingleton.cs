using Mirror;
using UnityEngine;

namespace Core
{
    /// <summary>
    /// Network singleton for network instance and all scenes 
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class NetworkSingleton<T> : NetworkBehaviour where T : Component
    {
        private static T Instance;

        public static T Singleton => Instance;

        protected virtual void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
            }
            else
            {
                Instance = this as T;
            }

            DontDestroyOnLoad(gameObject);
        }
    }
}