#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

public class BuildingObjectEditor : EditorWindow
{
    //private float previewAlpha = 0.4f;
    private string buildingDataPath = "Assets/Dohun/Data/BuildingData";
    private string prefabPath = "Assets/Resources/Prefabs/Buildings";
    //private string previewOutputPath = "Assets/Dohun/BuildingPrefabs/Preview";

    [MenuItem("Tools/Building/Building Object Editor")]
    public static void ShowWindow()
    {
        GetWindow<BuildingObjectEditor>("Building Object Editor");
    }

    private void OnGUI()
    {
        GUILayout.Label("Building-Data 자동 연결", EditorStyles.boldLabel);
        if (GUILayout.Button("🔗 양방향 연결 수행"))
        {
            LinkAllBuildingData();
        }

        EditorGUILayout.Space();

    }

    private void LinkAllBuildingData()
    {
        string[] guids = AssetDatabase.FindAssets("t:BuildingData", new[] { buildingDataPath });

        foreach (var guid in guids)
        {
            string assetPath = AssetDatabase.GUIDToAssetPath(guid);
            var buildingData = AssetDatabase.LoadAssetAtPath<BuildingData>(assetPath);
            if (buildingData == null) continue;

            string name = buildingData.name;
            string fullPrefabPath = Path.Combine(prefabPath, name + ".prefab");
            var prefab = AssetDatabase.LoadAssetAtPath<GameObject>(fullPrefabPath);
            if (prefab == null)
            {
                Debug.LogWarning($"❌ Prefab not found for {name}");
                continue;
            }

            buildingData.Prefab = prefab;

            EditorUtility.SetDirty(buildingData);

            var entity = prefab.GetComponent<BuildingEntity>();
            if (entity != null)
            {
                entity.buildingData = buildingData;
                entity.SetPrefabName(prefab.name);
                EditorUtility.SetDirty(entity);
            }
            else
            {
                Debug.LogWarning($"⚠️ BuildingEntity 컴포넌트가 {prefab.name}에 없습니다.");
            }

            Debug.Log($"🔗 연결 완료: {name}");
        }

        AssetDatabase.SaveAssets();
    }

}
#endif
