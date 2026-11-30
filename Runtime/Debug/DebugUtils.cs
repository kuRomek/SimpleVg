using kuRomek.SimpleVG;
using UnityEngine;
using UnityEngine.UI;

public class DebugUtils : MonoBehaviour
{
    [SerializeField] private Slider _masterVolume;
    [SerializeField] private Slider _musicVolume;
    [SerializeField] private Slider _soundsVolume;
    [SerializeField] private MusicUnit _musicUnit;
    [SerializeField] private SoundUnit[] _soundUnits;

    private float _soundCooldown = 0.5f;
    private float _timeLeft = 0f;

    private void Start()
    {
        _masterVolume.onValueChanged.AddListener(OnMasterVolumeChanged);
        _soundsVolume.onValueChanged.AddListener(OnSoundVolumeChanged);
        _musicVolume.onValueChanged.AddListener(value => AudioPlayer.SetVolume(AudioTrack.Music, value));

        AudioPlayer.SetVolume(AudioTrack.Master, _masterVolume.value);
        AudioPlayer.SetVolume(AudioTrack.Music, _musicVolume.value);
        AudioPlayer.SetVolume(AudioTrack.Sounds, _soundsVolume.value);
        AudioPlayer.PlayMusic(_musicUnit);
    }

    private void Update()
    {
        if (_timeLeft > 0f)
            _timeLeft -= Time.deltaTime;
    }

    private void OnMasterVolumeChanged(float value)
    {
        AudioPlayer.SetVolume(AudioTrack.Master, value);
        PlaySoundEffect();
    }

    private void OnSoundVolumeChanged(float value)
    {
        AudioPlayer.SetVolume(AudioTrack.Sounds, value);
        PlaySoundEffect();
    }

    private void PlaySoundEffect()
    {
        if (_timeLeft <= 0f)
        {
            AudioPlayer.PlaySoundEffect(_soundUnits[Random.Range(0, _soundUnits.Length)], Vector3.zero);
            _timeLeft = _soundCooldown;
        }
    }
}
