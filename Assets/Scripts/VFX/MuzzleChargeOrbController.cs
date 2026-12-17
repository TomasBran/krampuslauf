using UnityEngine;

public class MuzzleChargeOrbController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Renderer _orbRenderer;

    [Header("Charge & Decay")]
    [SerializeField] private float _decaySpeed = 1.4f;
    [SerializeField] private AnimationCurve _decayCurve = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

    private static readonly int ChargePropertyId = Shader.PropertyToID("_Charge");

    private MaterialPropertyBlock _propBlock;
    private float _currentCharge;
    private float _decayProgress;

    private void Awake()
    {
        if (_orbRenderer == null)
            _orbRenderer = GetComponent<Renderer>();

        _propBlock = new MaterialPropertyBlock();
        ApplyChargeToShader(0f);
    }

    private void Update()
    {
        if (_currentCharge <= 0f) return;

        // Avanza la caída gradual mientras no se vuelva a disparar
        _decayProgress = Mathf.MoveTowards(_decayProgress, 1f, _decaySpeed * Time.deltaTime);
        float curveEval = _decayCurve.Evaluate(_decayProgress);

        _currentCharge = Mathf.Lerp(1f, 0f, curveEval);
        ApplyChargeToShader(_currentCharge);

        if (_currentCharge <= 0.001f)
        {
            _currentCharge = 0f;
            _decayProgress = 0f;
            ApplyChargeToShader(0f);
        }
    }

    /// <summary>
    /// Llama a este método cada vez que se dispare una bala: carga a tope al instante.
    /// </summary>
    public void TriggerShot()
    {
        _currentCharge = 1f;
        _decayProgress = 0f;
        ApplyChargeToShader(_currentCharge);
    }

    private void ApplyChargeToShader(float value)
    {
        if (_orbRenderer == null) return;

        _orbRenderer.GetPropertyBlock(_propBlock);
        _propBlock.SetFloat(ChargePropertyId, value);
        _orbRenderer.SetPropertyBlock(_propBlock);
    }
}
