using System.Collections.Generic;
using UnityEngine;

public class BuildingSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private Transform _player;

    [SerializeField]
    private PrefabPool _prefabPool;

    [Header("Configuration")]
    [SerializeField]
    private float _distanceFromCenter;

    [SerializeField]
    private GameObject[] _buildingPrefabs;

    [SerializeField]
    private float _buildingSpacing = 5f;

    [SerializeField]
    private BuildingDirection _side;

    [Header("Spawn Settings")]
    [SerializeField]
    private float _spawnAheadDistance = 100f;

    [SerializeField]
    private float _despawnBehindDistance = 30f;

    private readonly List<GameObject> _activeBuildings = new();
    private float _buildingLength;
    private float _nextSpawnZ;
    private GameObject _lastBuilding;

    private void Awake()
    {
        float direction = _side == BuildingDirection.Left ? -1f : 1f;

        Vector3 firstSpawn = new(_player.position.x + (_distanceFromCenter * direction), 0f, 0f);

        GameObject firstBuilding = SpawnBuilding(_buildingPrefabs[0], firstSpawn);

        _nextSpawnZ = firstBuilding.transform.position.z + _buildingLength;
    }

    private void Update()
    {
        SpawnBuildingsAhead();
        DespawnBuildings();
    }

    private void SpawnBuildingsAhead()
    {
        float targetZ = _player.position.z + _spawnAheadDistance;

        while (_nextSpawnZ < targetZ)
        {
            GameObject buildingPrefab = ChooseRandomPrefab();

            Bounds lastBounds = GetBounds(_lastBuilding);

            Vector3 spawnPosition = _lastBuilding.transform.position;
            spawnPosition.z +=
                lastBounds.extents.z + GetPrefabLength(buildingPrefab) / 2f + _buildingSpacing;

            SpawnBuilding(buildingPrefab, spawnPosition);
        }
    }

    private GameObject SpawnBuilding(GameObject prefabBuilding, Vector3 spawnPosition)
    {
        GameObject building = _prefabPool.Get(prefabBuilding, spawnPosition, transform);

        building.transform.localScale = prefabBuilding.transform.localScale * 2f;

        Quaternion prefabRotation = prefabBuilding.transform.rotation;

        building.transform.rotation = prefabRotation;

        if (_side == BuildingDirection.Left)
        {
            Vector3 rotation = building.transform.eulerAngles;
            rotation.z += 180f;
            building.transform.eulerAngles = rotation;
        }
        Bounds bounds = GetBounds(building);
        _buildingLength = bounds.size.z;
        _nextSpawnZ = bounds.max.z;

        _lastBuilding = building;
        _activeBuildings.Add(building);

        return building;
    }

    private void DespawnBuildings()
    {
        float despawnZ = _player.position.z - _despawnBehindDistance;

        for (int i = _activeBuildings.Count - 1; i >= 0; i--)
        {
            GameObject building = _activeBuildings[i];

            if (GetBounds(building).max.z < despawnZ)
            {
                _prefabPool.Release(building);
                _activeBuildings.RemoveAt(i);
            }
        }
    }

    private GameObject ChooseRandomPrefab()
    {
        int index = Random.Range(1, _buildingPrefabs.Length);
        return _buildingPrefabs[index];
    }

    private Bounds GetBounds(GameObject target)
    {
        Renderer[] renderers = target.GetComponentsInChildren<Renderer>();

        if (renderers.Length == 0)
            return new Bounds(target.transform.position, Vector3.zero);

        Bounds bounds = renderers[0].bounds;

        foreach (Renderer renderer in renderers)
            bounds.Encapsulate(renderer.bounds);

        return bounds;
    }

    private float GetPrefabLength(GameObject prefab)
    {
        return GetBounds(prefab).size.z * 2f;
    }
}
