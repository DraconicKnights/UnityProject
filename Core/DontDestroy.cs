using UnityEngine;

namespace Core
{
    public class DontDestroy : MonoBehaviour
    {
        private static DontDestroy Instance;

        public static DontDestroy Singleton => Instance;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
            }
            else
            {
                Instance = this;
            }
            
            DontDestroyOnLoad(gameObject);
        }
    }
}
