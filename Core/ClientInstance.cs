using UnityEngine;

namespace Core
{
    /// <summary>
    /// Client instance for specific loaded scenes
    /// </summary>
    /// <typeparam name="T"></typeparam>
    public class ClientInstance<T> : MonoBehaviour where T : Component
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