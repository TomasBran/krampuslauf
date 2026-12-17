using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    [Header("Sensitivity")]
    [SerializeField] private float _maxSens = 2;
    [SerializeField] private float _minSens = 0.2f;
    [SerializeField] private float _sensitivity = 1;
    public float Sensitivity {get; private set;}
    public const string SensitivityPref = "Sens";

    void Awake()
    {
        Sensitivity = PlayerPrefs.GetFloat(SensitivityPref, 1);
    }

    public void SetSensitivity(float value)
    {
        Sensitivity = Mathf.Lerp(value, _minSens, _maxSens);
        PlayerPrefs.SetFloat(SensitivityPref, Sensitivity);
    }
}
