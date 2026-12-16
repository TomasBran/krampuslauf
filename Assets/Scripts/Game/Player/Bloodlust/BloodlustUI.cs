using UnityEngine;
using UnityEngine.UI;

public class BloodlustUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Image _mainSlider;
    [SerializeField] private Image _subSlider;

    [Header("Settings")]
    [SerializeField] private float _slowFillDelta = 0.05f;
    [SerializeField] private float _mainFillSpeed = 0.6f;

    private float _lastValue;
    private float _targetValue;
    private bool _isCatchingUp;
    private bool _mainCatchingUp;
    private bool _subCatchingDown;

    public void ResetUI()
    {
        _mainSlider.fillAmount = 1;
        _subSlider.fillAmount = 1;
        _lastValue = 1;
    }

    public void UpdateUI(float value)
    {
        value = Mathf.Clamp01(value);

        float gainDelta = value - _mainSlider.fillAmount;

        // 1. Si llega una subida grande en positivo
        if (gainDelta > _slowFillDelta)
        {
            _targetValue = value;
            _subSlider.fillAmount = value;
            _mainCatchingUp = true;
            _subCatchingDown = false;
        }
        // 2. Si el valor baja respecto al estado actual
        else if (value < _mainSlider.fillAmount || value < _subSlider.fillAmount)
        {
            _targetValue = value;
            _mainSlider.fillAmount = value; // La principal baja al nuevo valor
            _mainCatchingUp = false;
            _subCatchingDown = _subSlider.fillAmount > _mainSlider.fillAmount;
        }
        // 3. Cambios pequeños en positivo o valores iguales
        else
        {
            if (_mainCatchingUp)
            {
                if (value > _targetValue)
                {
                    _targetValue = value;
                    _subSlider.fillAmount = Mathf.Max(_subSlider.fillAmount, value);
                }
            }
            else if (!_subCatchingDown)
            {
                _targetValue = value;
                _mainSlider.fillAmount = value;
                _subSlider.fillAmount = value;
            }
        }

        // Avance lento de la barra principal hacia _targetValue
        if (_mainCatchingUp)
        {
            _mainSlider.fillAmount = Mathf.MoveTowards(
                _mainSlider.fillAmount,
                _targetValue,
                _mainFillSpeed * Time.deltaTime
            );

            if (Mathf.Approximately(_mainSlider.fillAmount, _targetValue))
            {
                _mainSlider.fillAmount = _targetValue;
                _mainCatchingUp = false;
            }
        }

        // Bajada lenta de la subbarra por detrás hasta igualar a _mainSlider
        if (_subCatchingDown)
        {
            _subSlider.fillAmount = Mathf.MoveTowards(
                _subSlider.fillAmount,
                _mainSlider.fillAmount,
                _mainFillSpeed * Time.deltaTime
            );

            if (Mathf.Approximately(_subSlider.fillAmount, _mainSlider.fillAmount))
            {
                _subSlider.fillAmount = _mainSlider.fillAmount;
                _subCatchingDown = false;
            }
        }
    }
}