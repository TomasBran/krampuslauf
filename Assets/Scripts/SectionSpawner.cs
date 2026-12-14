using System.Collections.Generic;
using Unity.VisualScripting;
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

    [Header("Spawn Settings")]
    [SerializeField]
    private float _spawnAheadDistance = 100f;

    [SerializeField]
    private float _despawnBehindDistance = 30f;

    [Header("Obstacles")]
    [SerializeField]
    private GameObject[] _obstacles;

    [SerializeField]
    private float[] _spawnPositions = { 0.25f, 0.5f, 0.75f };

    [SerializeField]
    private int _maxObstacles = 2;

    private readonly List<GameObject> _activeSections = new();

    private float _sectionLength;
    private float _nextSpawnZ;

    private void Start()
    {
        SpawnFirstSection();
        UpdateSections();
    }

    private void Update()
    {
        UpdateSections();
    }

    private void SpawnFirstSection()
    {
        GameObject firstSection = Instantiate(
            _firstSection,
            _firstSection.transform.position,
            Quaternion.identity,
            transform
        );

        Transform floor = firstSection.transform.Find("Floor");
        _sectionLength = floor.GetComponent<Renderer>().bounds.size.z;

        _activeSections.Add(firstSection);
        _nextSpawnZ = firstSection.transform.position.z + _sectionLength;
    }

    private void UpdateSections()
    {
        SpawnSectionsAhead();
        DespawnSectionsBehind();
    }

    private void SpawnSectionsAhead()
    {
        float targetZ = _player.position.z + _spawnAheadDistance;

        while (_nextSpawnZ < targetZ)
        {
            Vector3 spawnPosition = new Vector3(
                _firstSection.transform.position.x,
                _firstSection.transform.position.y,
                _nextSpawnZ
            );

            GameObject section = Instantiate(
                _sectionPrefab,
                spawnPosition,
                Quaternion.identity,
                transform
            );

            Transform floor = section.transform.Find("Floor");
            float floorWidth = floor.GetComponent<Renderer>().bounds.size.x;

            SpawnObstacles(section, floorWidth);

            _activeSections.Add(section);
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
                Destroy(section);
            }
        }
    }

    private void SpawnObstacles(GameObject section, float floorWidth)
    {
        if (_obstacles.Length == 0 || _spawnPositions.Length == 0)
            return;

        List<float> availablePositions = new(_spawnPositions);
        List<GameObject> availableObstacles = new(_obstacles);

        int obstacleAmount = Random.Range(
            1,
            Mathf.Min(_maxObstacles, availablePositions.Count, availableObstacles.Count) + 1
        );

        for (int i = 0; i < obstacleAmount; i++)
        {
            int positionIndex = Random.Range(0, availablePositions.Count);
            float position = availablePositions[positionIndex];
            availablePositions.RemoveAt(positionIndex);

            int obstacleIndex = Random.Range(0, availableObstacles.Count);
            GameObject selectedObstacle = availableObstacles[obstacleIndex];
            availableObstacles.RemoveAt(obstacleIndex);

            SpawnObstacle(section, floorWidth, position, selectedObstacle);
        }
    }

    private void SpawnObstacle(
        GameObject section,
        float floorWidth,
        float position,
        GameObject prefab
    )
    {
        float offset = (position - 0.5f) * floorWidth;

        Vector3 spawnPosition = section.transform.position;
        spawnPosition.x += offset;

        GameObject obstacle = Instantiate(
            prefab,
            spawnPosition,
            Quaternion.identity,
            section.transform
        );
        obstacle.transform.SetParent(section.transform);
    }
}
