using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class TargetSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    GameObject _targetPrefab;

    [Header("Configuration")]
    [SerializeField, Range(0, 100)]
    private int _spawnChance = 100;

    [SerializeField]
    private float _spawnDistance = 30f;

    [SerializeField]
    private float _spawnHeight = 1;

    private Transform _player;
    private Renderer _planeRenderer;
    private bool _hasSpawned;
    private bool _hasSpawnPoint;
    private Vector3 _spawnPoint;

    private void OnDrawGizmos()
    {
        if (_planeRenderer == null)
            _planeRenderer = GetComponent<Renderer>();

        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(_planeRenderer.bounds.center, _planeRenderer.bounds.size);
    }

    void Awake()
    {
        _planeRenderer = GetComponent<Renderer>();
        _player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    void OnEnable()
    {
        ClearTargets();
        _hasSpawned = false;
        _hasSpawnPoint = false;
    }

    private void Update()
    {
        if (_hasSpawned)
            return;

        if (_player == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");

            if (player == null)
                return;

            _player = player.transform;
        }

        if (!_hasSpawnPoint)
        {
            _spawnPoint = GetRandomPoint();
            _hasSpawnPoint = true;
        }

        float distance = _spawnPoint.z - _player.position.z;

        if (distance <= _spawnDistance)
        {
            SpawnTarget(_spawnPoint);
            _hasSpawned = true;
        }
    }

    private void SpawnTarget(Vector3 spawnPoint)
    {
        if (!_planeRenderer || !_targetPrefab)
            return;

        int chance = Random.Range(0, 100);

        if (chance < _spawnChance)
            Services.Instance.PrefabPool.Get(_targetPrefab, spawnPoint, null);
    }

    private Vector3 GetRandomPoint()
    {
        Bounds bounds = _planeRenderer.bounds;

        return new Vector3(
            Random.Range(bounds.min.x, bounds.max.x),
            bounds.max.y + _spawnHeight,
            Random.Range(bounds.min.z, bounds.max.z)
        );
    }

    private void ClearTargets()
    {
        foreach (Transform child in transform)
        {
            if (child.TryGetComponent<TargetController>(out _))
                Services.Instance.PrefabPool.Release(child.gameObject);
        }
    }
}
