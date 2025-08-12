using System;
using UnityEngine;

public class EmoteController : MonoBehaviour
{
    public GameObject[] emoteBubblePrefabs;

    public void SpawnEmoteBubble(Transform anchor, Action onComplete)
    {
        int index = UnityEngine.Random.Range(0, emoteBubblePrefabs.Length);
        GameObject prefab = emoteBubblePrefabs[index];

        Debug.Log($"[EmoteController] 생성된 Emote 이름: {prefab.name}");

        GameObject emoteBubble = Instantiate(prefab, anchor.position, Quaternion.identity);
        emoteBubble.transform.SetParent(anchor, worldPositionStays: true);

        EmoteBubble bubbleScript = emoteBubble.GetComponent<EmoteBubble>();
        if (bubbleScript != null)
        {
            bubbleScript.StartEmote(onComplete);
        }
    }

}
