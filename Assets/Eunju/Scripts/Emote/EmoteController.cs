using System;
using UnityEngine;

public class EmoteController : MonoBehaviour
{
    public GameObject[] emoteBubblePrefabs;

    public GameObject SpawnEmoteBubble(Transform anchor)
    {
        if (emoteBubblePrefabs == null || emoteBubblePrefabs.Length == 0)
        {
            Debug.LogError("이모트 프리팹이 없습니다!");
            return null;
        }

        int index = UnityEngine.Random.Range(0, emoteBubblePrefabs.Length);
        GameObject prefab = emoteBubblePrefabs[index];

        GameObject emoteBubble = Instantiate(prefab, anchor.position, Quaternion.identity);
        emoteBubble.transform.SetParent(anchor, worldPositionStays: true);

        // EmoteBubble 스크립트에 StartEmote 같은 타이머 기능이 있다면, 그 스크립트는 이제 필요 없습니다.

        return emoteBubble; // 생성된 이모트 오브젝트를 반환
    }
}