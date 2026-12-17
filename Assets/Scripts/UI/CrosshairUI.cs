using UnityEngine;
using UnityEngine.UI;

public class CrosshairUI : MonoBehaviour
{
    [SerializeField] private PlayerWeapon _weapon;
    [SerializeField] private Image _crosshair;
    [SerializeField] private Color _targetClear;
    [SerializeField] private Color _targetDetected;

    void OnEnable()
    {
        _weapon.OnTargetDetected += OnTargetDetected;
    }

    private void OnTargetDetected(bool value)
    {
        if (value)
        {
            _crosshair.color = _targetDetected;
        } 
        else
        {
            _crosshair.color = _targetClear;
        }
    }
}
