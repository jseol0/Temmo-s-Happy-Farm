#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using System.Collections.Generic;
using UnityEditor.U2D.Sprites;

public class SpriteRenamer : EditorWindow
{
    private Texture2D texture;
    private string prefix = "tree_pear_";

    private List<string> sections = new() { "appear", "idle" };
    private List<int> counts = new() { 4, 4 };

    [MenuItem("Tools/Building/Sprite Renamer")]
    public static void ShowWindow()
    {
        GetWindow<SpriteRenamer>("Sprite Renamer");
    }

    private void OnGUI()
    {
        texture = (Texture2D)EditorGUILayout.ObjectField("Sprite Texture", texture, typeof(Texture2D), false);
        prefix = EditorGUILayout.TextField("Prefix", prefix);

        EditorGUILayout.Space();
        EditorGUILayout.LabelField("Sections", EditorStyles.boldLabel);

        for (int i = 0; i < sections.Count; i++)
        {
            EditorGUILayout.BeginHorizontal();
            sections[i] = EditorGUILayout.TextField(sections[i]);
            counts[i] = EditorGUILayout.IntField(counts[i]);
            if (GUILayout.Button("✖", GUILayout.Width(20)))
            {
                sections.RemoveAt(i);
                counts.RemoveAt(i);
                break;
            }
            EditorGUILayout.EndHorizontal();
        }

        if (GUILayout.Button("+ Add Section"))
        {
            sections.Add("new_section");
            counts.Add(1);
        }

        EditorGUILayout.Space();

        if (GUILayout.Button("🔁 Rename Sprites"))
        {
            RenameSprites();
        }
    }

    private void RenameSprites()
    {
        if (texture == null)
        {
            Debug.LogWarning("텍스처를 선택하세요.");
            return;
        }

        string path = AssetDatabase.GetAssetPath(texture);
        var importer = AssetImporter.GetAtPath(path) as TextureImporter;

        if (importer == null || importer.spriteImportMode != SpriteImportMode.Multiple)
        {
            Debug.LogError("❌ Sprite Mode는 Multiple이어야 합니다.");
            return;
        }

        // Readable이 아니면 강제로 켜줌
        if (!importer.isReadable)
        {
            importer.isReadable = true;
            EditorUtility.SetDirty(importer);
            importer.SaveAndReimport();
            Debug.Log("🛠 Read/Write 설정을 자동으로 켰습니다.");
        }

        // ISpriteEditorDataProvider 얻기
        var dataProviderFactory = new SpriteDataProviderFactories();
        ISpriteEditorDataProvider dataProvider = dataProviderFactory.GetSpriteEditorDataProviderFromObject(importer);
        if (dataProvider == null)
        {
            Debug.LogError("❌ ISpriteEditorDataProvider를 가져올 수 없습니다.");
            return;
        }

        dataProvider.InitSpriteEditorDataProvider();
        var spriteMeta = dataProvider.GetSpriteRects();
        int index = 0;

        for (int s = 0; s < sections.Count; s++)
        {
            for (int i = 0; i < counts[s]; i++)
            {
                if (index >= spriteMeta.Length) break;
                spriteMeta[index].name = $"{prefix}{sections[s]}_{i}";
                index++;
            }
        }

        dataProvider.SetSpriteRects(spriteMeta);
        dataProvider.Apply();
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

        Debug.Log("✅ 스프라이트 이름이 변경되었습니다.");
    }
}
#endif
