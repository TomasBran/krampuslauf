using System;
using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
    public event Action<bool> OnTargetDetected;

    [Header("References")]
    [SerializeField]
    private Transform _camera;

    [SerializeField]
    private Bloodlust _bloodlust;

    [SerializeField]
    private Animator _handAnimator;

    [SerializeField]
    private PlayerInputs _inputs;

    [SerializeField]
    private MuzzleChargeOrbController _orbEffect;

    [SerializeField]
    private Transform _shootingPoint;

    [Header("Weapon Settings")]
    [SerializeField]
    private float _range;

    [SerializeField]
    private LayerMask _hitLayers;

    [SerializeField]
    private float _cooldown;

    [Header("Visual Effects")]
    [SerializeField]
    private GameObject _bulletPrefab;

    [SerializeField]
    private GameObject _hitPrefab;

    private Vector3 RayDir => _camera.forward;
    private float _shootCooldown = 0;
    public bool IsHittingTarget { get; private set; }

    void OnEnable()
    {
        _inputs.OnShoot += Shoot;
    }

    void Update()
    {
        if (_shootCooldown > 0)
            _shootCooldown -= Time.deltaTime;

        CheckTarget();
    }

    private void CheckTarget()
    {
        bool current = IsHittingTarget;
        IsHittingTarget = Physics.Raycast(
            _camera.transform.position,
            RayDir,
            out RaycastHit hit,
            _range,
            _hitLayers
        );

        if (current != IsHittingTarget)
        {
            OnTargetDetected?.Invoke(IsHittingTarget);
        }
    }

    private void Shoot()
    {
        if (_shootCooldown > 0 || Services.Instance.GameManager.State != GameState.Playing)
            return;

        _shootCooldown = _cooldown;

        _handAnimator.SetTrigger("Shoot");

        Services.Instance.AudioLibrary.PlayShootSound();

        Color debugColor = Color.red;

        if (
            Physics.Raycast(
                _camera.transform.position,
                RayDir,
                out RaycastHit hit,
                _range,
                _hitLayers
            )
        )
        {
            if (hit.collider.TryGetComponent(out IDamageable damageable))
            {
                if (hit.collider.TryGetComponent(out TargetController target) && !target.HasBeenHit)
                {
                    _bloodlust.TargetHit();
                    Services.Instance.AudioLibrary.PlayHitSound();
                }

                damageable.TakeDamage();

                SpawnBullet(hit.point);
                SpawnHit(hit.point);

                debugColor = Color.green;
            }
            else
            {
                debugColor = Color.yellow;
            }
        }
        else
        {
            Vector3 target = _camera.transform.position + RayDir * _range;
            SpawnBullet(target);
        }

        Debug.DrawLine(
            _camera.transform.position,
            _camera.transform.position + (RayDir * _range),
            debugColor,
            5f
        );

        _orbEffect.TriggerShot();
    }

    private void SpawnBullet(Vector3 target)
    {
        GameObject bullet = Services.Instance.PrefabPool.Get(
            _bulletPrefab,
            _shootingPoint.position,
            null
        );

        if (bullet.TryGetComponent(out BulletTrace trace))
        {
            trace.Initialize(target);
        }
    }

    private void SpawnHit(Vector3 hit)
    {
        Services.Instance.PrefabPool.Get(_hitPrefab, hit, null);
    }
}
