using UnityEngine;

public class Bloodlust : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private BloodlustUI _ui;

    [Header("Settings")]
    [SerializeField]
    private float _maxValue;

    [SerializeField]
    private float _consumptionRate;

    [Header("Restore Values")]
    [SerializeField]
    private float _hitRestore;

    private float _currentValue;
    private bool _isEnabled;
    public float ClampedValue => _currentValue / _maxValue;

    public float TargetHitAmount { get; private set; } = 0;

    public bool IsDepleted => _currentValue <= 0;

    void Awake()
    {
        Restart(true);
    }

    void Update()
    {
        if (!_isEnabled)
            return;
        Consume();
    }

    public void TargetHit()
    {
        Restore(_hitRestore);
        TargetHitAmount++;
    }

    public void Restart(bool autoEnable)
    {
        Restore(_maxValue);
        _isEnabled = autoEnable;
        _ui.ResetUI();
    }

    public void Restore(float value)
    {
        _currentValue += value;
        ClampAndUpdate();
    }

    [ContextMenu("Enable")]
    public void Enable()
    {
        _isEnabled = true;
    }

    [ContextMenu("Enable")]
    public void Disable()
    {
        _isEnabled = true;
    }

    private void Consume()
    {
        _currentValue -= _consumptionRate * Time.deltaTime;
        ClampAndUpdate();
    }

    private void ClampAndUpdate()
    {
        _currentValue = Mathf.Clamp(_currentValue, 0, _maxValue);
        _ui.UpdateUI(_currentValue / _maxValue);
    }
}
