using UnityEngine;

[RequireComponent(typeof(Renderer))]
public class TargetSpawner : MonoBehaviour
{
    [SerializeField]
    GameObject _targetPrefab;

    [SerializeField]
    [Range(0, 100)]
    private int _spawnChance = 100;

    private Renderer _planeRenderer;

    void Start()
    {
        _planeRenderer = GetComponent<Renderer>();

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
}
