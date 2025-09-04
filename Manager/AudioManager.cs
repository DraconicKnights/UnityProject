using Core;
using UnityEngine;

namespace Manager
{
    public class AudioManager : ClientSingleton<AudioManager>
    {
        private AudioSource _audioSource;
        protected override void Awake()
        {
            base.Awake();
            MenuManager.Instance.MenuAudioChangeCall += InstanceOnMenuAudioChangeCall;
            _audioSource = GetComponent<AudioSource>();
        }

        private void InstanceOnMenuAudioChangeCall(float value)
        {
            _audioSource.volume = value;
        }
    }
}