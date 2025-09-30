using System.Collections;
using UnityEngine;

public class fuealspawner : MonoBehaviour
{
    [SerializeField] private Transform[] Lanes;
    [SerializeField] private GameObject[] Vechles;
    [SerializeField] carController player;
    [SerializeField] private float MinSpawnTime = 30f;
    [SerializeField] private float MaxSpawntime = 50f;
    private float DynaT = 2f;

    private void Start()
    {
        StartCoroutine(TrafficSpawn());
    }



    IEnumerator TrafficSpawn()
    {
        yield return new WaitForSeconds(2f);
        while (true)
        {

            if (player.Carspeed() > 20f)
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

}