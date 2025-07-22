using UnityEngine;
using UnityEditor;
using UnityEngine.Tilemaps;
using System.IO;

public class TilemapCaptureFromScene : EditorWindow
{
    private Tilemap targetTilemap;
    private int pixelsPerUnit = 100;
    private Vector3Int startCell;
    private Vector3Int endCell;
    private bool isDragging = false;

    [MenuItem("Tools/Building/씬뷰 타일맵 캡처")]
    public static void ShowWindow()
    {
        GetWindow<TilemapCaptureFromScene>("씬뷰 타일맵 캡처");
    }

    private void OnEnable()
    {
        SceneView.duringSceneGui += OnSceneGUI;
    }

    private void OnDisable()
    {
        SceneView.duringSceneGui -= OnSceneGUI;
    }

    private void OnGUI()
    {
        targetTilemap = (Tilemap)EditorGUILayout.ObjectField("🎯 타일맵", targetTilemap, typeof(Tilemap), true);
        pixelsPerUnit = EditorGUILayout.IntField("🧮 Pixels Per Unit", pixelsPerUnit);
    }

    private void OnSceneGUI(SceneView sceneView)
    {
        if (targetTilemap == null) return;

        Event e = Event.current;
        Ray worldRay = HandleUtility.GUIPointToWorldRay(e.mousePosition);
        Plane plane = new Plane(Vector3.back, Vector3.zero);
        plane.Raycast(worldRay, out float enter);
        Vector3 worldMouse = worldRay.GetPoint(enter);
        Vector3Int cellMouse = targetTilemap.WorldToCell(worldMouse);

        if (e.type == EventType.MouseDown && e.button == 0 && !isDragging)
        {
            startCell = cellMouse;
            endCell = cellMouse;
            isDragging = true;
            e.Use();
        }
        else if (e.type == EventType.MouseDrag && isDragging)
        {
            endCell = cellMouse;
            sceneView.Repaint();
            e.Use();
        }
        else if (e.type == EventType.MouseUp && isDragging)
        {
            isDragging = false;
            Vector3Int min = Vector3Int.Min(startCell, endCell);
            Vector3Int max = Vector3Int.Max(startCell, endCell) + Vector3Int.one;

            BoundsInt bounds = new BoundsInt(min.x, min.y, 0, max.x - min.x, max.y - min.y, 1);
            Export(bounds);
            e.Use();
        }

        // 시각적 박스
        if (isDragging)
        {
            Vector3 p1 = targetTilemap.CellToWorld(startCell);
            Vector3 p2 = targetTilemap.CellToWorld(endCell);
            Vector3 center = (p1 + p2) / 2f;
            Vector3 size = new Vector3(Mathf.Abs(p1.x - p2.x) + 1, Mathf.Abs(p1.y - p2.y) + 1, 0.1f);
            Handles.color = Color.green;
            Handles.DrawWireCube(center + Vector3.one * 0.5f, size);
        }
    }

    private void Export(BoundsInt bounds)
    {
        float cellSize = targetTilemap.cellSize.x;
        int texWidth = Mathf.RoundToInt(bounds.size.x * cellSize * pixelsPerUnit);
        int texHeight = Mathf.RoundToInt(bounds.size.y * cellSize * pixelsPerUnit);

        RenderTexture rt = new RenderTexture(texWidth, texHeight, 24);
        Texture2D tex = new Texture2D(texWidth, texHeight, TextureFormat.ARGB32, false);

        // 중심 좌표 정확히 계산
        Vector3 worldStart = targetTilemap.CellToWorld(bounds.position);
        Vector3 center = worldStart + new Vector3(bounds.size.x, bounds.size.y, 0) * 0.5f * cellSize;

        GameObject camObj = new GameObject("TilemapCaptureCamera");
        Camera cam = camObj.AddComponent<Camera>();
        cam.orthographic = true;
        cam.orthographicSize = bounds.size.y * cellSize * 0.5f;
        cam.aspect = (float)bounds.size.x / bounds.size.y;
        cam.clearFlags = CameraClearFlags.Color;
        cam.backgroundColor = new Color(0, 0, 0, 0); // 투명
        cam.transform.position = center + Vector3.back * 10f;
        cam.targetTexture = rt;

        cam.Render();
        RenderTexture.active = rt;
        tex.ReadPixels(new Rect(0, 0, texWidth, texHeight), 0, 0);
        tex.Apply();

        string path = EditorUtility.SaveFilePanel("Save Captured Tile PNG", "Assets/", "TileCaptured", "png");
        if (!string.IsNullOrEmpty(path))
        {
            File.WriteAllBytes(path, tex.EncodeToPNG());
            Debug.Log($"✅ 저장 완료: {path}");
        }

        // 정리
        RenderTexture.active = null;
        cam.targetTexture = null;
        DestroyImmediate(camObj);
        rt.Release();
        AssetDatabase.Refresh();
    }
}
