using System.Collections;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class AudioManager : MonoBehaviour
{
    private const string MusicVolumeName = "MusicVolume";
    private const string SFXVolumeName = "SFXVolume";
    private const string GlobalVolumeName = "GlobalVolume";
    private const int DefaultVolume = 4;

    [Header("References")]
    [SerializeField]
    private AudioMixer _mixer;

    [SerializeField]
    private AudioSource _sfx;

    [SerializeField]
    private AudioSource _musicA;

    [SerializeField]
    private AudioSource _musicB;

    [SerializeField]
    private AudioSource _ambience;

    [Header("Config")]
    [SerializeField]
    private float _fadeTime = 1;

    // [Header("Sliders")]
    // [SerializeField] private Slider _globalSlider;
    // [SerializeField] private Slider _musicSlider;
    // [SerializeField] private Slider _sfxSlider;
    private AudioSource _currentMusic;
    private Coroutine _fadeRoutine;

    public int MusicVolume { get; private set; }
    public int SFXVolume { get; private set; }
    public int GlobalVolume { get; private set; }

    private void Awake()
    {
        _currentMusic = _musicA;
    }

    void Start()
    {
        // _currentMusic = _musicA;

        MusicVolume = PlayerPrefs.GetInt(MusicVolumeName, DefaultVolume);
        SFXVolume = PlayerPrefs.GetInt(SFXVolumeName, DefaultVolume);
        GlobalVolume = PlayerPrefs.GetInt(GlobalVolumeName, DefaultVolume);

        ApplyVolume(MusicVolumeName, MusicVolume);
        ApplyVolume(SFXVolumeName, SFXVolume);
        ApplyVolume(GlobalVolumeName, GlobalVolume);
    }

    public void PlayMusic(AudioClip clip)
    {
        if (_currentMusic.clip == clip)
            return;

        AudioSource previous = _currentMusic;
        _currentMusic = previous == _musicA ? _musicB : _musicA;
        _currentMusic.loop = true;
        _currentMusic.clip = clip;
        _currentMusic.volume = 0f;
        _currentMusic.Play();

        if (_fadeRoutine != null)
        {
            StopCoroutine(_fadeRoutine);
        }

        _fadeRoutine = StartCoroutine(CrossFade(previous, _currentMusic));
    }

    private IEnumerator CrossFade(AudioSource from, AudioSource to)
    {
        float startVolume = from.volume;
        float elapsed = 0f;

        while (elapsed < _fadeTime)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / _fadeTime);
            from.volume = Mathf.Lerp(startVolume, 0f, t);
            to.volume = t;
            yield return null;
        }

        from.Stop();
    }

    public void PlaySfx(AudioClip clip, bool randomPitch = false)
    {
        float pitch = Random.Range(0.8f, 1.2f);
        _sfx.pitch = randomPitch ? pitch : 1f;
        _sfx.PlayOneShot(clip);
    }

    public void SetMusicVolume(int volume)
    {
        MusicVolume = volume;
        ApplyVolume(MusicVolumeName, volume);
        PlayerPrefs.SetInt(MusicVolumeName, volume);
    }

    public void SetSFXVolume(int volume)
    {
        SFXVolume = volume;
        ApplyVolume(SFXVolumeName, volume);
        PlayerPrefs.SetInt(SFXVolumeName, volume);
    }

    public void SetGlobalVolume(int volume)
    {
        SFXVolume = volume;
        ApplyVolume(GlobalVolumeName, volume);
        PlayerPrefs.SetInt(GlobalVolumeName, volume);
    }

    private void ApplyVolume(string parameter, int volume)
    {
        float decibels = volume > 0 ? Mathf.Log10(volume / 10f) * 20 : -80f;
        _mixer.SetFloat(parameter, decibels);
    }

    public void PlayAmbience(AudioClip clip)
    {
        _ambience.clip = clip;
        _ambience.loop = true;
        _ambience.Play();
    }

    public void StopAmbience()
    {
        _ambience.Stop();
    }
}
