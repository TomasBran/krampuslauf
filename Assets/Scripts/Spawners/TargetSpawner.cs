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

    private Renderer _planeRenderer;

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
    }

    void OnEnable()
    {
        ClearTargets();
        SpawnTarget();
    }

    private void SpawnTarget()
    {
        if (!_planeRenderer || !_targetPrefab)
            return;

        int chance = Random.Range(0, 100);

        if (chance < _spawnChance)
        {
            Vector3 spawnPoint = GetRandomPoint();

            Services.Instance.PrefabPool.Get(_targetPrefab, spawnPoint, transform);
        }
    }

    private Vector3 GetRandomPoint()
    {
        Bounds bounds = _planeRenderer.bounds;

        return new Vector3(
            Random.Range(bounds.min.x, bounds.max.x),
            bounds.max.y,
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
