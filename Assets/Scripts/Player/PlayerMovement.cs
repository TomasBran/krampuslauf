using System.Collections;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private PlayerInputs _inputs;

    [SerializeField]
    private Rigidbody _rb;

    [SerializeField]
    private PlayerHealth _health;

    [Header("Lateral Movement")]
    [SerializeField]
    private float _lateralDistance;

    [SerializeField]
    private float _laneChangeDuration = 0.5f;

    [SerializeField]
    private int _pathAmmount;

    [Header("Fordward Movement")]
    [SerializeField]
    private float _initialSpeed;

    [SerializeField]
    private float _maxSpeed;

    [SerializeField]
    private float _maxSpeedDistance;

    private float[] _positions;
    private int _positionIndex;
    private float _initialSpeedPosition;
    private float _currentSpeed;
    private bool _canMove;
    private bool _isChangingLane;

    void OnDrawGizmosSelected()
    {
        if (!Application.isPlaying)
            InitializePositions();

        foreach (float pos in _positions)
        {
            Vector3 position = new Vector3(pos, transform.position.y, transform.position.z);
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(position, 1);
        }
    }

    void Awake()
    {
        InitializePositions();
        ResetSpeed();
        _canMove = true;
    }

    void OnEnable()
    {
        _inputs.OnPositionSwitch += SwitchPosition;
        _health.TookDamage += ResetSpeed;
    }

    void OnDisable()
    {
        _inputs.OnPositionSwitch -= SwitchPosition;
        _health.TookDamage -= ResetSpeed;
    }

    void FixedUpdate()
    {
        UpdateSpeed();
    }

    private void InitializePositions()
    {
        if (_pathAmmount <= 0)
            return;

        _positions = new float[_pathAmmount];

        int middleIndex = (int)((_pathAmmount - 1) / 2f);

        _positionIndex = middleIndex;

        _positions[middleIndex] = transform.position.x;

        for (int i = middleIndex + 1; i <= _pathAmmount - 1; i++)
        {
            _positions[i] = _positions[i - 1] + _lateralDistance;
        }

        for (int i = middleIndex - 1; i >= 0; i--)
        {
            _positions[i] = _positions[i + 1] - _lateralDistance;
        }
    }

    private void SwitchPosition(int axis)
    {
        if (!_canMove || _isChangingLane)
            return;

        if (axis != -1 && axis != 1)
            return;

        int targetIndex = _positionIndex + axis;

        if (targetIndex < 0 || targetIndex >= _pathAmmount)
            return;

        _positionIndex = targetIndex;
        StartCoroutine(MoveToPosition(_positions[targetIndex]));
    }

    private IEnumerator MoveToPosition(float targetX)
    {
        _isChangingLane = true;

        float startX = _rb.position.x;
        float elapsedTime = 0f;

        while (elapsedTime < _laneChangeDuration)
        {
            elapsedTime += Time.deltaTime;

            float t = elapsedTime / _laneChangeDuration;
            float newX = Mathf.Lerp(startX, targetX, t);

            Vector3 position = _rb.position;
            position.x = newX;

            _rb.MovePosition(position);

            yield return new WaitForFixedUpdate();
        }

        Vector3 finalPosition = _rb.position;
        finalPosition.x = targetX;
        _rb.MovePosition(finalPosition);

        _isChangingLane = false;
    }

    private void UpdateSpeed()
    {
        if (!_canMove)
            return;

        float t = Mathf.InverseLerp(
            _initialSpeedPosition,
            _initialSpeedPosition + _maxSpeedDistance,
            transform.position.z
        );

        _currentSpeed = Mathf.Lerp(_initialSpeed, _maxSpeed, t);

        _rb.linearVelocity = Vector3.forward * _currentSpeed;
    }

    private void ResetSpeed()
    {
        _initialSpeedPosition = transform.position.z;
    }
}
