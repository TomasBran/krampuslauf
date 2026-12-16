using UnityEngine;

public class PlayerWeapon : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private Transform _camera;

    [SerializeField]
    private Bloodlust _bloodlust;

    [SerializeField]
    private Animator _handAnimator;

    [SerializeField]
    private PlayerInputs _inputs;

    [Header("Weapon Settings")]
    [SerializeField]
    private float _range;

    [SerializeField]
    private LayerMask _hitLayers;

    [SerializeField]
    private float _cooldown;

    private Vector3 RayDir => _camera.forward;
    private float _shootCooldown = 0;

    void OnEnable()
    {
        _inputs.OnShoot += Shoot;
    }

    void Update()
    {
        if (_shootCooldown > 0)
            _shootCooldown -= Time.deltaTime;
    }

    private void Shoot()
    {
        if (_shootCooldown > 0)
            return;

        _shootCooldown = _cooldown;

        _handAnimator.SetTrigger("Shoot");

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
                damageable.TakeDamage();
                _bloodlust.TargetHit();
                debugColor = Color.green;
            }
            else
            {
                debugColor = Color.yellow;
            }
        }

        Debug.DrawLine(
            _camera.transform.position,
            _camera.transform.position + (RayDir * _range),
            debugColor,
            5f
        );
    }
}
