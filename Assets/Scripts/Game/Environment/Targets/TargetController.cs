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
    private bool _isReleasing = false;

    public bool HasBeenHit => _hasBeenHit;

    private void OnEnable()
    {
        Spawn();
    }

    private void OnDisable()
    {
        KillAllSequences();
    }

    private void OnDestroy()
    {
        KillAllSequences();
    }

    private void KillAllSequences()
    {
        if (_popUpSequence != null)
        {
            _popUpSequence.onComplete = null;
            _popUpSequence.Kill();
            _popUpSequence = null;
        }

        if (_hitSequence != null)
        {
            _hitSequence.onComplete = null;
            _hitSequence.Kill();
            _hitSequence = null;
        }
    }

    public void Spawn()
    {
        KillAllSequences();
        _isReleasing = false;
        _hasBeenHit = false;

        if (_deadParticles != null)
            _deadParticles.Stop();

        if (_billboard != null)
            _billboard.enabled = true;

        _originPos = transform.position;
        _targetTopY = _originPos.y + _popUpHeight;

        if (_localPivot != null)
        {
            _localPivot.localRotation = Quaternion.identity;
            _localPivot.localPosition = Vector3.zero;
        }

        if (_haloController != null)
            _haloController.ResetHalo();

        if (_visuals != null)
            _visuals.GenerateChild();

        float safeStepDuration = Mathf.Max(0.05f, _idleStepDuration);
        int rawSteps = Mathf.Max(2, Mathf.FloorToInt(_popUpWait / safeStepDuration));
        int evenSteps = rawSteps % 2 == 0 ? rawSteps : rawSteps + 1;

        _popUpSequence = DOTween.Sequence().SetLink(gameObject);

        // 1. Subida principal hasta la altura objetivo
        _popUpSequence.Append(
            transform.DOMoveY(_targetTopY, _popUpDuration, false).SetEase(Ease.OutQuad)
        );

        // 2. Flotación suave arriba/abajo durante _popUpWait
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

        _popUpSequence.OnComplete(OnHide);
    }

    private void OnHide()
    {
        if (_isReleasing || this == null || gameObject == null)
            return;

        _isReleasing = true;
        KillAllSequences();

        if (Services.Instance != null && Services.Instance.PrefabPool != null)
        {
            Services.Instance.PrefabPool.Release(gameObject);
        }

        gameObject.SetActive(false);
    }

    #region IDamageable
    public void TakeDamage()
    {
        if (_hasBeenHit || _isReleasing)
            return;

        _hasBeenHit = true;

        if (_billboard != null)
            _billboard.enabled = false;

        if (_popUpSequence != null)
        {
            _popUpSequence.onComplete = null;
            _popUpSequence.Kill();
            _popUpSequence = null;
        }

        HitEffect();

        if (_haloController != null)
            _haloController.OnTargetHit();

        if (_deadParticles != null)
            _deadParticles.Play();
    }
    #endregion

    public void HitEffect()
    {
        if (_hitSequence != null)
        {
            _hitSequence.onComplete = null;
            _hitSequence.Kill();
            _hitSequence = null;
        }

        _hitSequence = DOTween.Sequence().SetLink(gameObject);

        float safeStepDuration = Mathf.Max(0.05f, _idleStepDuration);
        int rawSteps = Mathf.Max(2, Mathf.FloorToInt(_popUpWait / safeStepDuration));
        int evenSteps = rawSteps % 2 == 0 ? rawSteps : rawSteps + 1;

        _hitSequence.Append(
            transform.DOMoveY(_targetTopY, _hitDuration, false).SetEase(Ease.OutBounce)
        );

        if (_localPivot != null)
        {
            _hitSequence.Join(
                _localPivot
                    .DOLocalRotate(_hitRotation, _hitDuration, RotateMode.FastBeyond360)
                    .SetEase(Ease.OutBounce)
            );
        }

        _hitSequence.Append(
            transform
                .DOMoveY(_targetTopY + _idleOffsetY / 2, safeStepDuration * 2, false)
                .SetEase(Ease.InOutSine)
                .SetLoops(evenSteps, LoopType.Yoyo)
        );

        _hitSequence.OnComplete(OnHide);
    }
}