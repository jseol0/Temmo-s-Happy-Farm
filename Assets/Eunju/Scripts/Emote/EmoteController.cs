using UnityEngine;
using System.Collections.Generic;
using System.Linq;

#if UNITY_EDITOR
using UnityEditor;
using System.IO;
#endif

[System.Serializable]
public class CharacterEmotePair
{
    public string characterID;
    public List<GameObject> emotePrefab;
}

public class EmoteController : MonoBehaviour
{
    public List<CharacterEmotePair> characterEmotes;

#if UNITY_EDITOR
    [SerializeField]
    private string emoteBaseFolderPath = "Assets/Eunju/Prefab/emoteUI";

    public void LoadAllEmotesFromFolders()
    {
        characterEmotes.Clear(); // 리스트 초기화

        string[] subDirectories = Directory.GetDirectories(emoteBaseFolderPath);

        Debug.Log($"[{subDirectories.Length}]개의 캐릭터 ID 폴더를 찾았습니다.");

        foreach (string dirPath in subDirectories)
        {
            string charID = new DirectoryInfo(dirPath).Name;

            List<GameObject> prefabsInFolder = CustomLoadAssetFromPath<GameObject>(dirPath);

            if (prefabsInFolder.Count > 0)
            {
                characterEmotes.Add(new CharacterEmotePair
                {
                    characterID = charID,
                    emotePrefab = prefabsInFolder
                });
            }
        }

        EditorUtility.SetDirty(this); // 변경사항 저장
        Debug.Log("모든 이모트 프리팹 자동 로드 완료!");
    }

    private List<T> CustomLoadAssetFromPath<T>(string path) where T : UnityEngine.Object
    {
        List<T> list = new();
        list = AssetDatabase.FindAssets($"t:{typeof(T).Name}", new[] { path })
            .Select(guid => AssetDatabase.LoadAssetAtPath<T>(
                AssetDatabase.GUIDToAssetPath(guid))).ToList();
        return list;
    }
#endif

    public GameObject SpawnEmoteBubble(Transform anchor, string characterID)
    {
        CharacterEmotePair pair = characterEmotes.Find(p => p.characterID == characterID);

        if (pair == null || pair.emotePrefab == null || pair.emotePrefab.Count == 0)
        {
            Debug.LogError(characterID + "에 해당하는 이모트 프리팹을 찾을 수 없습니다!");
            return null;
        }

        List<GameObject> specificEmoteList = pair.emotePrefab;

        int index = Random.Range(0, specificEmoteList.Count);

        GameObject prefab = specificEmoteList[index];

        GameObject emoteBubble = Instantiate(prefab, anchor);

        return emoteBubble;
    }
}