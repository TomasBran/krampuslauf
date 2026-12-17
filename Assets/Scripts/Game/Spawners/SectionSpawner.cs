using System.Collections.Generic;
using UnityEngine;

public class SectionSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private Transform _player;

    [SerializeField]
    private GameObject _sectionPrefab;

    [SerializeField]
    private GameObject _firstSection;

    [SerializeField]
    private ObstacleSpawner _obstacleSpawner;

    [SerializeField]
    private Material[] _materials;

    [Header("Spawn Settings")]
    [SerializeField]
    private float _spawnAheadDistance = 100f;

    [SerializeField]
    private float _despawnBehindDistance = 30f;

    private readonly List<GameObject> _activeSections = new();

    private float _sectionLength;
    private float _nextSpawnZ;
    private int _materialIndex = 0;

    private void Start()
    {
        SpawnFirstSection();
        UpdateSections();
    }

    private void Update()
    {
        UpdateSections();
    }

    private void UpdateSections()
    {
        SpawnSectionsAhead();
        DespawnSectionsBehind();
    }

    private GameObject SpawnSection(GameObject prefabSection, Vector3 spawnPosition)
    {
        GameObject section = Services.Instance.PrefabPool.Get(
            prefabSection,
            spawnPosition,
            transform
        );

        ApplyMaterials(section);

        section.transform.rotation = Quaternion.Euler(0f, 90f, 0f);

        Transform floor = section.transform.Find("Street");
        _sectionLength = floor.GetComponent<Renderer>().bounds.size.z;

        _activeSections.Add(section);
        return section;
    }

    private void ApplyMaterials(GameObject section)
    {
        Renderer[] renderers = section.GetComponentsInChildren<Renderer>();
        Material material = _materials[_materialIndex];

        foreach (Renderer renderer in renderers)
        {
            if (renderer.transform.name != "Street" && renderer.transform.name != "Sidewalk")
                continue;

            renderer.sharedMaterial = material;
        }

        _materialIndex = (_materialIndex + 1) % _materials.Length;
    }

    private void SpawnFirstSection()
    {
        SpawnSection(_firstSection, _firstSection.transform.position);
        _nextSpawnZ = _firstSection.transform.position.z + _sectionLength;
    }

    private void SpawnSectionsAhead()
    {
        float targetZ = _player.position.z + _spawnAheadDistance;

        while (_nextSpawnZ < targetZ)
        {
            Vector3 spawnPosition = new(
                _firstSection.transform.position.x,
                _firstSection.transform.position.y,
                _nextSpawnZ
            );

            GameObject section = SpawnSection(_sectionPrefab, spawnPosition);

            Transform floor = section.transform.Find("Street");
            float floorWidth = floor.GetComponent<Renderer>().bounds.size.x;

            _obstacleSpawner.SpawnObstacles(section, floorWidth);

            _nextSpawnZ += _sectionLength;
        }
    }

    private void DespawnSectionsBehind()
    {
        float despawnZ = _player.position.z - _despawnBehindDistance;

        for (int i = _activeSections.Count - 1; i >= 0; i--)
        {
            GameObject section = _activeSections[i];

            float sectionEndZ = section.transform.position.z + _sectionLength;

            if (sectionEndZ < despawnZ)
            {
                _activeSections.RemoveAt(i);
                Services.Instance.PrefabPool.Release(section);
            }
        }
    }

    public void ClearCurrentObstacles()
    {
        foreach (GameObject section in _activeSections)
        {
            float sectionStart = section.transform.position.z;
            float sectionEnd = sectionStart + _sectionLength;

            if (_player.position.z >= sectionStart && _player.position.z < sectionEnd)
            {
                _obstacleSpawner.ClearObstacles(section);
                return;
            }
        }
    }
}
