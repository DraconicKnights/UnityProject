using System;
using UnityEngine;

namespace Utils
{
    public class GameTimer : MonoBehaviour
    {
        private Action _callback;
        private float _time;

        public void SetTimer(float time, Action callback)
        {
            _time = time;
            _callback = callback;
        }
        private void Update()
        {
            if (!(_time > 0f)) return;
            _time -= Time.deltaTime;

            if (TimeComplete())
            {
                _callback();
            }
        }

        private bool TimeComplete() => _time < 0;

    }
}
