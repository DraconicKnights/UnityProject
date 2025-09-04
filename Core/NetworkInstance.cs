using Mirror;
using UnityEngine;

namespace Core
{
    /// <summary>
    /// Network instance for specific loaded scenes
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class NetworkInstance<T> : NetworkBehaviour where T : Component
    {
        private static T _Instance;
        
        public static T Instance => _Instance;

        protected virtual void Awake()
        {
            if (_Instance != null && _Instance != this)
            {
                Destroy(gameObject);
            }
            else
            {
                _Instance = this as T;
            }
        }
    }
}