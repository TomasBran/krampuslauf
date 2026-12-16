using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    [Header("References")]
    [SerializeField]
    private PrefabPool _prefabPool;

    [Header("Obstacles")]
    [SerializeField]
    private GameObject[] _obstacles;

    [SerializeField]
    private float[] _spawnPositions = { 0.25f, 0.5f, 0.75f };

    [SerializeField]
    private int _maxObstacles = 2;

    public void SpawnObstacles(GameObject section, float floorWidth)
    {
        if (_obstacles.Length == 0 || _spawnPositions.Length == 0)
            return;

        ClearObstacles(section);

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

        _prefabPool.Get(prefab, spawnPosition, section.transform);
    }

    private void ClearObstacles(GameObject section)
    {
        List<GameObject> obstaclesToRelease = new();

        foreach (Transform child in section.transform)
        {
            bool isObstacle = System.Array.Exists(_obstacles, obstacle =>
                child.name.StartsWith(obstacle.name)
            );

            if (isObstacle)
                obstaclesToRelease.Add(child.gameObject);
        }

        foreach (GameObject obstacle in obstaclesToRelease)
        {
            _prefabPool.Release(obstacle);
        }
    }
}
