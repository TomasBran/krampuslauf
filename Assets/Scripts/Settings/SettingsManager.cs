using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    [Header("Sensitivity")]
    [SerializeField]
    private float _maxSens = 15f;

    [SerializeField]
    private float _minSens = 0.2f;

    public float Sensitivity { get; private set; }
    public float SensitivityValue => Mathf.InverseLerp( _minSens, _maxSens, Services.Instance.Settings.Sensitivity );

    public const string SensitivityPref = "Sens";

    void Awake()
    {
        Sensitivity = PlayerPrefs.GetFloat(SensitivityPref, 0.5f);
    }

    public void SetSensitivity(float value)
    {
        Sensitivity = Mathf.Lerp(_minSens, _maxSens, value);
        PlayerPrefs.SetFloat(SensitivityPref, Sensitivity);
        PlayerPrefs.Save();
    }
}
