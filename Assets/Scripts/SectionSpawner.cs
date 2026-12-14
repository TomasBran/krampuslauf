using System.Collections.Generic;
using UnityEngine;

public class SectionSpawner : MonoBehaviour
{
    [SerializeField]
    private GameObject _sectionPrefab;

    [SerializeField]
    private GameObject _firstSection;

    [SerializeField]
    private GameObject[] _obstacles;

    [SerializeField]
    private float[] _spawnPositions = { 0.25f, 0.5f, 0.75f };

    [SerializeField]
    private int _maxObstacles = 2;

    private GameObject _lastSection;

    private void Start()
    {
        _lastSection = _firstSection;
        SpawnSection(_firstSection);
        SpawnSection();
        SpawnSection();
        SpawnSection();
    }

    private void SpawnSection(GameObject sectionPrefab = null)
    {
        Transform floor = _lastSection.transform.Find("Floor");
        float floorLength = floor.GetComponent<Renderer>().bounds.size.x;
        Vector3 spawnPosition = _lastSection.transform.position;
        spawnPosition.x += floorLength;
        GameObject section = Instantiate(
            sectionPrefab != null ? sectionPrefab : _sectionPrefab,
            spawnPosition,
            Quaternion.identity
        );
        section.transform.SetParent(transform);

        SpawnObstacles(section, floorLength);

        _lastSection = section;
    }

    private void SpawnObstacles(GameObject section, float floorLength)
    {
        List<float> availablePositions = new(_spawnPositions);
        List<GameObject> availableObstacles = new(_obstacles);

        int obstacleAmount = Random.Range(1, _maxObstacles + 1);

        for (int i = 0; i < obstacleAmount; i++)
        {
            int positionIndex = Random.Range(0, availablePositions.Count);
            float position = availablePositions[positionIndex];
            availablePositions.RemoveAt(positionIndex);

            int obstacleIndex = Random.Range(0, availableObstacles.Count);
            GameObject selectedObstacle = availableObstacles[obstacleIndex];
            availableObstacles.RemoveAt(obstacleIndex);

            SpawnObstacle(section, floorLength, position, selectedObstacle);
        }
    }

    private void SpawnObstacle(
        GameObject section,
        float floorLength,
        float position,
        GameObject prefab
    )
    {
        float offset = (0.5f - position) * floorLength;

        Vector3 spawnPosition = section.transform.position;
        spawnPosition.z += offset;

        GameObject obstacle = Instantiate(prefab, spawnPosition, Quaternion.identity);
        obstacle.transform.SetParent(section.transform);
    }
}
