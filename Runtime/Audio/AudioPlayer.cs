using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Audio;

namespace kuRomek.SimpleVG
{
    public class AudioPlayer : Installer
    {
        private const string AudioResourcesPath = "Audio";

        [SerializeField] private AudioSourcePool _soundAudioSourcePool;
        [SerializeField] private AudioSource _musicAudioSource;

        private static AudioPlayer _instance;
        private AudioMixerGroup _audioMixer;

        protected override void Install()
        {
            if (_instance != null)
            {
                Debug.LogError($"Multiple instances of {nameof(AudioPlayer)} detected. Leaving the last instantiated one.");
                Destroy(_instance.gameObject);
            }

            _instance = this;

            _instance.gameObject.name = nameof(AudioPlayer);

            _audioMixer = Resources.Load<AudioMixerGroup>(AudioResourcesPath + "/AudioMixer");
            _soundAudioSourcePool.InitializeAudioMixer(_audioMixer);
            _musicAudioSource.outputAudioMixerGroup = _audioMixer;
        }

        public static void SetVolume(string fieldName, float linearVolume)
        {
            _instance.SetVolumeInternal(fieldName, Mathf.Clamp01(linearVolume));
        }

        public static void PlaySoundEffect(SoundEffect soundEffect)
        {
            _instance.PlaySoundEffectInternal(soundEffect).Forget();
        }

        public static void PlayMusic(MusicUnit musicUnit)
        {
            _instance.PlayMusicInternal(musicUnit);
        }

        private void SetVolumeInternal(string fieldName, float volume)
        {
            _audioMixer.audioMixer.SetFloat(fieldName, Mathf.Log10(volume) * 20f);
        }

        private async UniTaskVoid PlaySoundEffectInternal(SoundEffect soundEffect)
        {
            AudioSource audioSource = _soundAudioSourcePool.Get();
            audioSource.pitch = Random.Range(soundEffect.PitchRange.x, soundEffect.PitchRange.y);
            audioSource.transform.position = soundEffect.Position;
            audioSource.spatialBlend = 1f;
            audioSource.minDistance = 4f;
            audioSource.PlayOneShot(soundEffect.SoundClip);

            await UniTask.WaitWhile(() => audioSource != null && audioSource.isPlaying);

            if (audioSource != null)
                _soundAudioSourcePool.Release(audioSource);
        }

        private void PlayMusicInternal(MusicUnit musicUnit)
        {
            _musicAudioSource.Stop();
            _musicAudioSource.clip = musicUnit.Clip;
            _musicAudioSource.Play();
        }
    }
}