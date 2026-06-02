using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObstacleSpawner : MonoBehaviour
{
    public GameObject obstaclePrefab;
    public float spawnInterval = 2f;
    private float timeSinceLastSpawn;

    void Update()
    {
        timeSinceLastSpawn += Time.deltaTime;
        if (timeSinceLastSpawn >= spawnInterval)
        {
            SpawnObstacle();
            timeSinceLastSpawn = 0f;
        }
    }

    private void SpawnObstacle()
    {
        float randomY = Random.Range(-1.5f, 1.5f);
        Vector3 spawnPosition = new Vector3(transform.position.x, randomY, 0);
        Instantiate(obstaclePrefab, spawnPosition, Quaternion.identity);
    }
}