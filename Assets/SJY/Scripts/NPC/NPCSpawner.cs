using UnityEngine;

public class NPCSpawner : MonoBehaviour
{
    [SerializeField] private GameObject npcPrefab;
    [SerializeField] private Transform spawnPoint;
    [SerializeField] private Transform vendingPoint;
    [SerializeField] private Transform minX;
    [SerializeField] private Transform maxX;

    public void SpawnNPC()
    {
        GameObject npc = Instantiate(npcPrefab);
        npc.GetComponent<NPCController>().Init(spawnPoint.position, vendingPoint.position, minX.position.x, maxX.position.x);
    }
}
