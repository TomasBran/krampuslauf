using DG.Tweening;
using UnityEngine;
using UnityEngine.UI;

public class VignetteEffects : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private PlayerHealth _health;
    [SerializeField] private Bloodlust _bloodlust;

    [Space]
    [SerializeField] private CanvasGroup _healthCanvasGroup;
    [SerializeField] private Image _healthImage;
    [SerializeField] private RectTransform _healthRect;
    [SerializeField] private Color _hitColor;
    private Sequence _hitSequence;

    [Space]
    [SerializeField] private CanvasGroup _bloodCanvasGroup;
    [SerializeField] private RectTransform _bloodRect;
    [SerializeField] [Min(0.01f)] private float _slowPulseSpeed = 1.5f;
    [SerializeField] [Min(0.01f)] private float _fastPulseSpeed = 0.45f;
    [SerializeField] [Min(0.01f)] private float _threshold = 0.3f;
    [SerializeField] private float _minScale = 1.18f; // > 1 para que se abra/salga un poco de pantalla
    [SerializeField] [Range(0f, 1f)] private float _maxAlpha = 0.85f;
    [SerializeField] [Range(0f, 1f)] private float _minAlpha = 0.35f;

    private float _pulseSpeed;
    private float _lastAppliedPulseSpeed = -1f;
    private float _currentPulseAlphaMultiplier;
    private bool _isPulsingActive;
    private Sequence _pulseSequence;

    private const float BaseCycleDuration = 1f; // Duración base de 1 ciclo completo en segundos

    void OnEnable()
    {
        _health.TookDamage += OnHit;
        BuildPulseSequence();
        SetPulsationActive(false);
    }

    void OnDisable()
    {
        _health.TookDamage -= OnHit;
        _pulseSequence?.Kill();
        _hitSequence?.Kill();
    }

    void Update()
    {
        if (_bloodlust == null)
            return;

        float value = _bloodlust.ClampedValue;

        // Solo activo cuando queda entre 0 y _threshold (0.3)
        if (value <= _threshold)
        {
            if (!_isPulsingActive)
            {
                SetPulsationActive(true);
            }

            // Normaliza de [0 .. _threshold] a [0 .. 1]
            // Si quieres que sea más intenso cuanto más cerca esté de 0, usa (1f - t).
            // Si quieres que escale de 0 a 1 conforme sube de 0 a _threshold, usa t.
            float t = Mathf.Clamp01(value / _threshold);
            float intensity = 1f - t; // 1 en 0 (más intenso), 0 en 0.3 (más suave)

            _pulseSpeed = Mathf.Lerp(_slowPulseSpeed, _fastPulseSpeed, intensity);
            _currentPulseAlphaMultiplier = intensity;

            UpdatePulseSpeedIfChanged();
            ApplyPulseAlpha();
        }
        else if (_isPulsingActive)
        {
            SetPulsationActive(false);
        }
    }

    private void SetPulsationActive(bool active)
    {
        _isPulsingActive = active;

        if (_pulseSequence == null || !_pulseSequence.active)
            BuildPulseSequence();

        if (active)
        {
            _lastAppliedPulseSpeed = -1f;
            UpdatePulseSpeedIfChanged();
            ApplyPulseAlpha();
            _pulseSequence.Restart();
        }
        else
        {
            _pulseSequence.Pause();
            _currentPulseAlphaMultiplier = 0f;

            if (_bloodCanvasGroup != null)
                _bloodCanvasGroup.alpha = 0f;

            if (_bloodRect != null)
                _bloodRect.localScale = Vector3.one * _minScale;
        }
    }

    private void ApplyPulseAlpha()
    {
        if (_bloodCanvasGroup == null)
            return;

        // Modula el alpha base de la secuencia multiplicando por el multiplicador actual
        // Nota: al usar una secuencia en bucle, ajustamos la escala de tiempo o el alpha base
        // si cambiamos los extremos dinámicamente.
        float targetMax = _maxAlpha * _currentPulseAlphaMultiplier;
        float targetMin = _minAlpha * _currentPulseAlphaMultiplier;

        // Si el alpha cambia de forma notable, reconstruimos la secuencia manteniendo la posición
        // o interpolamos suavemente en el CanvasGroup.
        if (_pulseSequence != null && _pulseSequence.active)
        {
            // Para que el cambio de intensidad entre 0 y 0.3 se note al instante sin cortes:
            float progress = _pulseSequence.ElapsedPercentage();
            // En el primer 25% sube hacia _maxAlpha, en el 75% restante baja hacia _minAlpha
            float wave = progress <= 0.25f
                ? Mathf.Lerp(targetMin, targetMax, progress / 0.25f)
                : Mathf.Lerp(targetMax, targetMin, (progress - 0.25f) / 0.75f);

            _bloodCanvasGroup.alpha = wave;
        }
    }

    private void UpdatePulseSpeedIfChanged()
    {
        if (_pulseSequence == null || !_pulseSequence.active)
            return;

        float safeSpeed = Mathf.Max(0.01f, _pulseSpeed);

        if (!Mathf.Approximately(safeSpeed, _lastAppliedPulseSpeed))
        {
            _lastAppliedPulseSpeed = safeSpeed;
            _pulseSequence.timeScale = BaseCycleDuration / safeSpeed;
        }
    }

    private void BuildPulseSequence()
    {
        _pulseSequence?.Kill();

        if (_bloodRect == null)
            return;

        _bloodRect.localScale = Vector3.one * _minScale;

        float contractDuration = BaseCycleDuration * 0.25f; // Hacia escala 1 (máximo)
        float expandDuration = BaseCycleDuration * 0.75f;   // Hacia _minScale (mínimo)

        _pulseSequence = DOTween.Sequence();

        _pulseSequence.Append(
            _bloodRect.DOScale(Vector3.one, contractDuration).SetEase(Ease.OutQuad)
        );
        _pulseSequence.Append(
            _bloodRect.DOScale(Vector3.one * _minScale, expandDuration).SetEase(Ease.InOutSine)
        );

        _pulseSequence.SetLoops(-1, LoopType.Restart);
        _pulseSequence.Pause();
    }

    private void OnHit()
    {
        _hitSequence?.Kill();
        _hitSequence = DOTween.Sequence();

        _hitSequence.Append(_healthCanvasGroup.DOFade(1, 0.2f));
        _hitSequence.Join(_healthImage.DOColor(_hitColor, 0.2f));
        _hitSequence.Join(_healthRect.DOScale(Vector3.one, 0.2f));
        _hitSequence.Append(_healthCanvasGroup.DOFade(0, 1));
        _hitSequence.Join(_healthImage.DOColor(Color.black, 1));
        _hitSequence.Join(_healthRect.DOScale(Vector3.one * _minScale, 1f));
    }
}