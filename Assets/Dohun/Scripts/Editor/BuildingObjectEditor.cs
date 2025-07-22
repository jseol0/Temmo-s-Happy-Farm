#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.IO;

public class BuildingObjectEditor : EditorWindow
{
    //private float previewAlpha = 0.4f;
    private string buildingDataPath = "Assets/Dohun/Data/BuildingData";
    private string prefabPath = "Assets/Dohun/Prefabs/BuildingPrefabs";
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

        //GUILayout.Label("프리뷰 프리팹 자동 생성", EditorStyles.boldLabel);
        //previewAlpha = EditorGUILayout.Slider("알파값", previewAlpha, 0f, 1f);

        //if (GUILayout.Button("🪄 Preview 프리팹 생성"))
        //{
        //    CreatePreviewPrefabs();
        //}

        //EditorGUILayout.Space();

        //GUILayout.Label("전체 자동 처리 (Preview 생성 + 연결)", EditorStyles.boldLabel);
        //if (GUILayout.Button("⚙️ Preview 생성 후 연결까지"))
        //{
        //    CreatePreviewPrefabs();
        //    LinkAllBuildingData();
        //}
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

            //string previewPath = Path.Combine(previewOutputPath, name + "Preview.prefab");
            //var preview = AssetDatabase.LoadAssetAtPath<GameObject>(previewPath);
            //if (preview != null)
            //{
            //    buildingData.PreviewPrefab = preview;
            //}
            //else
            //{
            //    Debug.LogWarning($"⚠️ Preview 프리팹이 {name} 에 대해 존재하지 않습니다.");
            //}

            EditorUtility.SetDirty(buildingData);

            var entity = prefab.GetComponent<BuildingEntity>();
            if (entity != null)
            {
                entity.buildingData = buildingData;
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

    //private void CreatePreviewPrefabs()
    //{
    //    if (!Directory.Exists(previewOutputPath))
    //        Directory.CreateDirectory(previewOutputPath);

    //    string[] prefabGuids = AssetDatabase.FindAssets("t:Prefab", new[] { prefabPath });

    //    foreach (var guid in prefabGuids)
    //    {
    //        string path = AssetDatabase.GUIDToAssetPath(guid);

    //        // preview 폴더 안은 무시
    //        if (path.StartsWith(previewOutputPath))
    //            continue;


    //        var original = AssetDatabase.LoadAssetAtPath<GameObject>(path);
    //        if (original == null) continue;

    //        var sr = original.GetComponentInChildren<SpriteRenderer>();
    //        if (sr == null)
    //        {
    //            Debug.LogWarning($"❌ SpriteRenderer가 {original.name}에 없습니다.");
    //            continue;
    //        }

    //        GameObject previewObj = new GameObject(original.name + "Preview");
    //        var previewSR = previewObj.AddComponent<SpriteRenderer>();
    //        previewSR.sprite = sr.sprite;
    //        previewSR.color = new Color(1f, 1f, 1f, previewAlpha);

    //        // Collider 복사
    //        var sourceCollider = original.GetComponent<Collider2D>();
    //        if (sourceCollider != null)
    //        {
    //            System.Type colliderType = sourceCollider.GetType();
    //            var targetCollider = previewObj.AddComponent(colliderType) as Collider2D;

    //            if (targetCollider != null)
    //            {
    //                EditorUtility.CopySerialized(sourceCollider, targetCollider);
    //                targetCollider.isTrigger = true;
    //            }
    //        }

    //        string savePath = Path.Combine(previewOutputPath, previewObj.name + ".prefab");

    //        if (File.Exists(savePath))
    //        {
    //            File.Delete(savePath);
    //            File.Delete(savePath + ".meta");
    //        }

    //        PrefabUtility.SaveAsPrefabAsset(previewObj, savePath);
    //        Debug.Log($"✅ Preview 생성됨 (덮어쓰기): {previewObj.name}");
    //        DestroyImmediate(previewObj);

    //    }

    //    AssetDatabase.Refresh();
    //}
}
#endif
