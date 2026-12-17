using UnityEngine;
using UnityEngine.UI;

public class UISlider : MonoBehaviour
{
    public enum SliderType
    {
        GlobalVolume,
        SFXVolume,
        MusicVolume,
        Sensitivity
    }

    [SerializeField] private SliderType _type;
    [SerializeField] private Slider _slider;

    void Start()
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
            _slider.value = Services.Instance.Settings.Sensitivity;
            break;
        }
    }
}
