using System.Collections;
using UnityEngine;

public class TargetHaloController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Renderer _haloRenderer;

    [Header("Active Halo (Gold / White)")]
    [SerializeField] private Color _activeHaloColor = new Color(1f, 0.78f, 0.22f, 1f);
    [SerializeField] private Color _activeCoreColor = new Color(1f, 0.96f, 0.80f, 1f);
    [SerializeField] private float _activeIntensity = 1.8f;
    [SerializeField] private float _activeAlpha = 1f;

    [Header("Hit / Deactivated State")]
    [SerializeField] private Color _hitHaloColor = new Color(0.35f, 0.35f, 0.35f, 1f);
    [SerializeField] private Color _hitCoreColor = new Color(0.25f, 0.25f, 0.25f, 1f);
    [SerializeField] private float _fadeOutDuration = 0.25f;

    private static readonly int HaloColorId = Shader.PropertyToID("_HaloColor");
    private static readonly int CoreColorId = Shader.PropertyToID("_CoreColor");
    private static readonly int IntensityId = Shader.PropertyToID("_Intensity");
    private static readonly int AlphaId = Shader.PropertyToID("_Alpha");

    private MaterialPropertyBlock _propBlock;
    private Coroutine _transitionRoutine;

    private void Awake()
    {
        if (_haloRenderer == null)
            _haloRenderer = GetComponent<Renderer>();

        _propBlock = new MaterialPropertyBlock();
        SetImmediate(_activeHaloColor, _activeCoreColor, _activeIntensity, _activeAlpha);
    }

    /// <summary>
    /// Llama a este método cuando el target reciba un impacto.
    /// </summary>
    public void OnTargetHit()
    {
        if (_transitionRoutine != null)
            StopCoroutine(_transitionRoutine);

        _transitionRoutine = StartCoroutine(DeactivateHaloRoutine());
    }

    /// <summary>
    /// Reactiva el halo dorado/blanco (útil si reutilizas o reinicias el target).
    /// </summary>
    public void ResetHalo()
    {
        if (_transitionRoutine != null)
            StopCoroutine(_transitionRoutine);

        SetImmediate(_activeHaloColor, _activeCoreColor, _activeIntensity, _activeAlpha);
    }

    private IEnumerator DeactivateHaloRoutine()
    {
        float elapsed = 0f;

        while (elapsed < _fadeOutDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.Clamp01(elapsed / _fadeOutDuration);

            Color hCol = Color.Lerp(_activeHaloColor, _hitHaloColor, t);
            Color cCol = Color.Lerp(_activeCoreColor, _hitCoreColor, t);
            float intensity = Mathf.Lerp(_activeIntensity, 0f, t);
            float alpha = Mathf.Lerp(_activeAlpha, 0f, t);

            SetImmediate(hCol, cCol, intensity, alpha);
            yield return null;
        }

        SetImmediate(_hitHaloColor, _hitCoreColor, 0f, 0f);
        _transitionRoutine = null;
    }

    private void SetImmediate(Color haloCol, Color coreCol, float intensity, float alpha)
    {
        if (_haloRenderer == null) return;

        if(_propBlock == null) _propBlock = new MaterialPropertyBlock();

        _haloRenderer.GetPropertyBlock(_propBlock);
        _propBlock.SetColor(HaloColorId, haloCol);
        _propBlock.SetColor(CoreColorId, coreCol);
        _propBlock.SetFloat(IntensityId, intensity);
        _propBlock.SetFloat(AlphaId, alpha);
        _haloRenderer.SetPropertyBlock(_propBlock);
    }
}
