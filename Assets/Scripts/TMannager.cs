using System.Collections.Generic;
using UnityEngine;

public class TMannager : MonoBehaviour
{

    [Header("Obstacle Settings")]
    public GameObject[] obstaclePrefabs;
    public Transform playerCar;
    public float spawnDistanceAhead = 30f;
    public float spawnInterval = 1.5f;

    [Header("Lanes (X positions)")]
    public float[] lanePositions = new float[] { -2f, 0f, 2f };

    [Header("Spacing Checks")]
    public float minXSpacing = 1.5f; // Prevent too close on sides
    public float minZSpacing = 5f;   // Prevent too close front/back

    private float timer;
    private List<Vector3> activeObstacles = new List<Vector3>();

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= spawnInterval)
        {
            TrySpawnObstacle();
            timer = 0f;
        }

        CleanUpOldObstacles();
    }

    void TrySpawnObstacle()
    {
        List<float> availableLanes = new List<float>();
        float targetZ = playerCar.position.z + spawnDistanceAhead;

        // Check each lane for available space
        foreach (float laneX in lanePositions)
        {
            bool isLaneFree = true;

            foreach (Vector3 pos in activeObstacles)
            {
                float xDiff = Mathf.Abs(pos.x - laneX);
                float zDiff = Mathf.Abs(pos.z - targetZ);

                if (xDiff < minXSpacing && zDiff < minZSpacing)
                {
                    isLaneFree = false;
                    break;
                }
            }

            if (isLaneFree)
                availableLanes.Add(laneX);
        }

        // Spawn if a valid lane is available
        if (availableLanes.Count > 0)
        {
            float laneX = availableLanes[Random.Range(0, availableLanes.Count)];
            GameObject obstacle = obstaclePrefabs[Random.Range(0, obstaclePrefabs.Length)];
            Vector3 spawnPos = new Vector3(laneX, playerCar.position.y, targetZ);

            Instantiate(obstacle, spawnPos, Quaternion.identity);
            activeObstacles.Add(spawnPos);
        }
    }

    void CleanUpOldObstacles()
    {
        activeObstacles.RemoveAll(pos => pos.z < playerCar.position.z - 10f);
    }

}