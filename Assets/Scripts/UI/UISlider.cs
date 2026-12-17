using UnityEngine;
using UnityEngine.UI;

public class UISlider : MonoBehaviour
{
    public enum SliderType
    {
        GlobalVolume,
        SFXVolume,
        MusicVolume,
        Sensitivity,
    }

    [SerializeField]
    private SliderType _type;

    [SerializeField]
    private Slider _slider;

    private void Start()
    {
        InitializeSlider();
        _slider.onValueChanged.AddListener(OnSliderChanged);
    }

    private void OnDestroy()
    {
        _slider.onValueChanged.RemoveListener(OnSliderChanged);
    }

    private void InitializeSlider()
    {
        switch (_type)
        {
            case SliderType.GlobalVolume:
                _slider.value = Services.Instance.Audio.GlobalVolume;
                break;

            case SliderType.SFXVolume:
                _slider.value = Services.Instance.Audio.SFXVolume;
                break;

            case SliderType.MusicVolume:
                _slider.value = Services.Instance.Audio.MusicVolume;
                break;

            case SliderType.Sensitivity:
                _slider.value = Mathf.InverseLerp(
                    0.2f,
                    15f,
                    Services.Instance.Settings.Sensitivity
                );
                break;
        }
    }

    private void OnSliderChanged(float value)
    {
        switch (_type)
        {
            case SliderType.GlobalVolume:
                Services.Instance.Audio.SetGlobalVolume(Mathf.RoundToInt(value));
                break;

            case SliderType.SFXVolume:
                Services.Instance.Audio.SetSFXVolume(Mathf.RoundToInt(value));
                break;

            case SliderType.MusicVolume:
                Services.Instance.Audio.SetMusicVolume(Mathf.RoundToInt(value));
                break;

            case SliderType.Sensitivity:
                Services.Instance.Settings.SetSensitivity(value);
                break;
        }
    }
}
