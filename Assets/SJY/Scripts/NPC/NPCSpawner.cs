using System.Collections;
using UnityEngine;

public class NPCSpawner : MonoBehaviour
{
    [SerializeField] private GameObject npcPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform vendingPoint;
    [SerializeField] private Transform minX;
    [SerializeField] private Transform maxX;

    [Header("Spawn Settings")]
    [SerializeField] private float minSpawn = 3f;
    [SerializeField] private float maxSpawn = 6f;

    private void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            SpawnNPC();

            float waitTime = Random.Range(minSpawn, maxSpawn);
            yield return new WaitForSeconds(waitTime);
        }
    }

    public void SpawnNPC()
    {
        GameObject npc = Instantiate(npcPrefab);
        npc.GetComponent<NPCController>().Init(spawnPoint.position, vendingPoint.position, minX.position.x, maxX.position.x);
    }
}
