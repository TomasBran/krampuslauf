using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    [Header("Sensitivity")]
    [SerializeField]
    private float _maxSens = 15f;

    [SerializeField]
    private float _minSens = 0.2f;

    [SerializeField]
    private float _sensitivity = 1;
    public float Sensitivity { get; private set; }
    public const string SensitivityPref = "Sens";

    void Awake()
    {
        Sensitivity = PlayerPrefs.GetFloat(SensitivityPref, 0.5f);
    }

    public void SetSensitivity(float value)
    {
        Sensitivity = Mathf.Clamp(value, _minSens, _maxSens);
        PlayerPrefs.SetFloat(SensitivityPref, Sensitivity);
        PlayerPrefs.Save();
    }
}
