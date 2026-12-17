using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class MuzzleChargeOrbController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Renderer _orbRenderer;

    [Header("Shader Properties")]
    [Tooltip("Propiedad float de opacidad en el shader.")]
    [SerializeField] private string _alphaPropertyName = "_Alpha";

    [Tooltip("Propiedad float de carga (0 = base/outline, 1 = carga máxima). Déjalo vacío si no quieres animar _Charge.")]
    [SerializeField] private string _chargePropertyName = "_Charge";

    [Header("Click & Decay")]
    [Tooltip("Permite activar el efecto haciendo clic sobre el Collider de la esfera.")]
    [SerializeField] private bool _triggerOnClick = true;

    [SerializeField] private float _decaySpeed = 1.4f;

    [Tooltip("Progreso 0 = inicio del disparo, 1 = fin. Valor 1 = carga máxima, 0 = sin carga.")]
    [SerializeField] private AnimationCurve _chargeCurve = new AnimationCurve(
        new Keyframe(0f, 1f),
        new Keyframe(1f, 0f)
    );

    [Tooltip("Progreso 0 = inicio del disparo, 1 = fin. Controla el fade-in y fade-out gradual del Alpha.")]
    [SerializeField] private AnimationCurve _alphaCurve = new AnimationCurve(
        new Keyframe(0f, 1f),
        new Keyframe(0.75f, 1f),
        new Keyframe(1f, 0f)
    );

    private int _alphaPropertyId;
    private int _chargePropertyId;
    private bool _hasChargeProperty;

    private MaterialPropertyBlock _propBlock;
    private float _progress;
    private bool _isActive;

    private void Awake()
    {
        if (_orbRenderer == null)
            _orbRenderer = GetComponent<Renderer>();

        _alphaPropertyId = Shader.PropertyToID(_alphaPropertyName);
        _hasChargeProperty = !string.IsNullOrWhiteSpace(_chargePropertyName);
        if (_hasChargeProperty)
            _chargePropertyId = Shader.PropertyToID(_chargePropertyName);

        _propBlock = new MaterialPropertyBlock();

        // Empieza oculta
        _progress = 1f;
        _isActive = false;
        ApplyStateToShader(0f, 0f);
    }

    private void Update()
    {
        if (!_isActive) return;

        _progress = Mathf.MoveTowards(_progress, 1f, _decaySpeed * Time.deltaTime);

        float charge = Mathf.Clamp01(_chargeCurve.Evaluate(_progress));
        float alpha = Mathf.Clamp01(_alphaCurve.Evaluate(_progress));

        ApplyStateToShader(alpha, charge);

        if (_progress >= 1f)
        {
            _isActive = false;
            ApplyStateToShader(0f, 0f);
        }
    }

    private void OnMouseDown()
    {
        if (!_triggerOnClick) return;
        TriggerShot();
    }

    /// <summary>
    /// Activa la esfera y comienza la transición gradual de carga y opacidad.
    /// </summary>
    public void TriggerShot()
    {
        _progress = 0f;
        _isActive = true;

        float charge = Mathf.Clamp01(_chargeCurve.Evaluate(0f));
        float alpha = Mathf.Clamp01(_alphaCurve.Evaluate(0f));
        ApplyStateToShader(alpha, charge);
    }

    private void ApplyStateToShader(float alpha, float charge)
    {
        if (_orbRenderer == null) return;

        _orbRenderer.GetPropertyBlock(_propBlock);
        _propBlock.SetFloat(_alphaPropertyId, alpha);

        if (_hasChargeProperty)
            _propBlock.SetFloat(_chargePropertyId, charge);

        _orbRenderer.SetPropertyBlock(_propBlock);
    }
}