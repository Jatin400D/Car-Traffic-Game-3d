using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class TrafficManager : MonoBehaviour
{
    [SerializeField] private Transform[] Lanes;
    [SerializeField] private GameObject[] Vechles;
    [SerializeField] carController player;
    [SerializeField] private float MinSpawnTime = 30f;
    [SerializeField] private float MaxSpawntime = 50f;
    [SerializeField] private GameObject fuelPrefab;
    [SerializeField] private float FuelSpawnInterval = 30f; // ⬅️ one every ~30s
    [SerializeField] private float spawnDistance = 60f;
    [SerializeField] private float[] laneOffsets = { -3f, 0f, 3f };
    private float DynaT = 2f;

    private void Start()
    {
        StartCoroutine(TrafficSpawn());
        StartCoroutine(FuelSpawn());
    }



    IEnumerator TrafficSpawn()
    {
        yield return new WaitForSeconds(2f);
        while (true)
        {
           
            if(player.Carspeed()> 20f)
            {
                DynaT = Random.Range(MinSpawnTime, MaxSpawntime) / player.Carspeed();
                SpawnTraffic();
            }
            yield return new WaitForSeconds(DynaT);
        }


    }

    private void SpawnTraffic()
    {

        int randomLaneiNDEX = Random.Range(0, Lanes.Length);
        int randomVechleIndex = Random.Range(0, Vechles.Length);
        Instantiate(Vechles[randomVechleIndex], Lanes[randomLaneiNDEX].position, Quaternion.identity);
    }



    IEnumerator FuelSpawn()
    {
        yield return new WaitForSeconds(5f); // small delay before first spawn
        while (true)
        {
            if (player.Carspeed() > 20f)
            {
                SpawnFuel();
            }
            yield return new WaitForSeconds(FuelSpawnInterval);
        }
    }

    private void SpawnFuel()
    {
        int randomLaneIndex = Random.Range(0, laneOffsets.Length);
        float laneOffset = laneOffsets[randomLaneIndex];

        // spawn in front of player
        Vector3 spawnPos = player.transform.position + player.transform.forward * spawnDistance;

        // shift sideways into chosen lane
        spawnPos += player.transform.right * laneOffset;

        // adjust Y to road height (if needed)
        spawnPos.y = player.transform.position.y;

        Instantiate(fuelPrefab, spawnPos, Quaternion.identity);

        Debug.Log($"Fuel spawned at {spawnPos} in lane {randomLaneIndex}");
    }









}
