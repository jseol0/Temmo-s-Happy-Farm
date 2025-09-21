using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCSpawner : MonoBehaviour
{
    [SerializeField] private GameObject[] npcPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform vendingPoint;
    [SerializeField] private Transform minX;
    [SerializeField] private Transform maxX;

    [SerializeField] private Transform leftPoint;
    [SerializeField] private Transform rightPoint;

    [Header("Spawn Settings")]
    [SerializeField] private float minSpawn = 3f;
    [SerializeField] private float maxSpawn = 6f;
    [SerializeField] private int maxNPCCount = 6;

    private List<GameObject> activeNPCs = new List<GameObject>();

    private void Start()
    {
        StartCoroutine(SpawnLoop());
    }

    private IEnumerator SpawnLoop()
    {
        while (true)
        {
            if (activeNPCs.Count < maxNPCCount)
            {
                SpawnNPC();
            }

            float waitTime = Random.Range(minSpawn, maxSpawn);
            yield return new WaitForSeconds(waitTime);

            activeNPCs.RemoveAll(npc => npc == null);
        }
    }

    public void SpawnNPC()
    {
        int randomIndex = Random.Range(0, npcPrefab.Length);
        GameObject npc = Instantiate(npcPrefab[randomIndex]);

        // 0 ~ 1±¸¸Å, 2 ¿Þ->¿À, 3 ¿À->¿Þ
        int routeType = Random.Range(0, 4);
        Debug.Log("Route Type: " + routeType);

        float randomY = leftPoint.position.y + Random.Range(-1f, 1f);
        Vector3 startPos, endPos;

        switch (routeType)
        {
            case 0:
            case 1:
                npc.GetComponent<NPCController>().Init(
                    spawnPoint.position, vendingPoint.position, minX.position.x, maxX.position.x, NPCController.NPCType.Vending);
                break;
            case 2:
                startPos = new Vector3(leftPoint.position.x, randomY, leftPoint.position.z);
                endPos = new Vector3(rightPoint.position.x, randomY, rightPoint.position.z);

                npc.GetComponent<NPCController>().Init(
                    startPos, endPos, minX.position.x, maxX.position.x, NPCController.NPCType.Decoration);
                break;
            case 3:
                startPos = new Vector3(rightPoint.position.x, randomY, rightPoint.position.z);
                endPos = new Vector3(leftPoint.position.x, randomY, leftPoint.position.z);

                npc.GetComponent<NPCController>().Init(
                    startPos, endPos, minX.position.x, maxX.position.x, NPCController.NPCType.Decoration);
                break;
        }

        activeNPCs.Add(npc);
    }
}
