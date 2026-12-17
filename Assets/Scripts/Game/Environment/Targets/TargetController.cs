using DG.Tweening;
using UnityEngine;

public class TargetController : MonoBehaviour, IDamageable
{
    [Header("References")]
    [SerializeField]
    private ParticleSystem _deadParticles;

    [SerializeField]
    private TargetHaloController _haloController;

    [SerializeField]
    private TargetVisuals _visuals;

    [SerializeField]
    private Transform _localPivot;

    [SerializeField]
    private Billboard _billboard;

    [Header("Pop Up")]
    [SerializeField]
    private float _popUpHeight;

    [SerializeField]
    private float _popUpDuration;

    [SerializeField]
    private float _popUpWait;

    [Header("Idle Bob (Pop Up Wait)")]
    [SerializeField]
    private float _idleOffsetY = 0.08f;

    [SerializeField]
    private float _idleStepDuration = 0.35f;

    [Header("Hit Effect")]
    [SerializeField]
    private float _hitDuration = 0.25f;

    [SerializeField]
    private Vector3 _hitRotation = new Vector3(0f, 360f, 0f);
    private Sequence _popUpSequence;
    private Sequence _hitSequence;
    private Vector3 _originPos;
    private float _targetTopY;
    private bool _hasBeenHit = false;
    public bool HasBeenHit => _hasBeenHit;

    void OnEnable()
    {
        Spawn();
    }

    public void Spawn()
    {
        _deadParticles.Stop();

        _popUpSequence?.Kill();
        _hitSequence?.Kill();

        _billboard.enabled = true;
        _hasBeenHit = false;

        _originPos = transform.position;
        _targetTopY = _originPos.y + _popUpHeight;

        _localPivot.localRotation = Quaternion.identity;
        _localPivot.localPosition = Vector3.zero;
        _haloController.ResetHalo();

        _visuals.GenerateChild();

        float safeStepDuration = Mathf.Max(0.05f, _idleStepDuration);
        // Número par de pasos Yoyo: los impares suben a _targetTopY + _idleOffsetY
        // y los pares vuelven exactamente a _targetTopY
        int rawSteps = Mathf.Max(2, Mathf.FloorToInt(_popUpWait / safeStepDuration));
        int evenSteps = rawSteps % 2 == 0 ? rawSteps : rawSteps + 1;

        _popUpSequence = DOTween.Sequence();

        // 1. Subida principal hasta la altura objetivo
        _popUpSequence.Append(
            transform.DOMoveY(_targetTopY, _popUpDuration, false).SetEase(Ease.OutQuad)
        );

        // 2. Flotación suave arriba/abajo durante _popUpWait sin subsecuencias anidadas
        _popUpSequence.Append(
            transform
                .DOMoveY(_targetTopY + _idleOffsetY, safeStepDuration, false)
                .SetEase(Ease.InOutSine)
                .SetLoops(evenSteps, LoopType.Yoyo)
        );

        // 3. Bajada de vuelta a la posición inicial
        _popUpSequence.Append(
            transform.DOMoveY(_originPos.y, _popUpDuration, false).SetEase(Ease.InQuad)
        );

        _popUpSequence.onComplete += OnHide;
    }

    private void OnHide()
    {
        _hitSequence?.Kill();
        Services.Instance.PrefabPool.Release(gameObject);

        // Debug.Log("Released");
        gameObject?.SetActive(false);
    }

    #region IDamageable
    public void TakeDamage()
    {
        if (_hasBeenHit)
            return;

        _hasBeenHit = true;
        _billboard.enabled = false;

        _popUpSequence?.Kill();
        HitEffect();
        _haloController.OnTargetHit();
        _deadParticles.Play();
    }
    #endregion

    public void HitEffect()
    {
        _hitSequence?.Kill();

        _hitSequence = DOTween.Sequence();

        float safeStepDuration = Mathf.Max(0.05f, _idleStepDuration);
        int rawSteps = Mathf.Max(2, Mathf.FloorToInt(_popUpWait / safeStepDuration));
        int evenSteps = rawSteps % 2 == 0 ? rawSteps : rawSteps + 1;

        _hitSequence.Append(
            transform.DOMoveY(_targetTopY, _hitDuration, false).SetEase(Ease.OutBounce)
        );

        _hitSequence.Join(
            _localPivot
                .DOLocalRotate(_hitRotation, _hitDuration, RotateMode.FastBeyond360)
                .SetEase(Ease.OutBounce)
        );

        // 2. Flotación suave arriba/abajo durante _popUpWait sin subsecuencias anidadas
        _hitSequence.Append(
            transform
                .DOMoveY(_targetTopY + _idleOffsetY / 2, safeStepDuration * 2, false)
                .SetEase(Ease.InOutSine)
                .SetLoops(evenSteps, LoopType.Yoyo)
        );

        _hitSequence.onComplete += OnHide;
    }
}
