using UnityEngine;
using System.Collections.Generic;
using System.Linq;

[System.Serializable]
public class CharacterEmotePair
{
    public string characterID;
    public GameObject emotePrefab;
}

public class EmoteController : MonoBehaviour
{
    //public GameObject[] emoteBubblePrefabs;
    public List<CharacterEmotePair> characterEmotes;

    public GameObject SpawnEmoteBubble(Transform anchor, string characterID)
    {
        // characterID와 일치하는 짝을 리스트에서 찾습니다.
        CharacterEmotePair pair = characterEmotes.Find(p => p.characterID == characterID);

        // 만약 일치하는 짝을 찾지 못했거나, 프리팹이 설정되지 않았다면 에러를 출력하고 종료합니다.
        if (pair == null || pair.emotePrefab == null)
        {
            Debug.LogError(characterID + "에 해당하는 이모트 프리팹을 찾을 수 없습니다!");
            return null;
        }

        // 찾은 짝의 프리팹을 가져옵니다.
        GameObject prefab = pair.emotePrefab;

        // --- 아래는 기존 코드와 동일 ---
        GameObject emoteBubble = Instantiate(prefab, anchor.position, Quaternion.identity);
        emoteBubble.transform.SetParent(anchor, worldPositionStays: true);

        return emoteBubble;
    }
}