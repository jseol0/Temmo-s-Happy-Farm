using UnityEngine;

public class GridRenderer : MonoBehaviour
{
    public int width = 20;
    public int height = 20;
    public float cellSize = 1f;
    public Material lineMaterial;

    private bool isGridVisible = false;

    public void ToggleGrid()
    {
        isGridVisible = !isGridVisible;

        // 이전 격자 제거
        foreach (Transform child in transform)
        {
            Destroy(child.gameObject);
        }

        if (isGridVisible)
        {
            DrawGrid();
        }
    }

    void DrawGrid()
    {
        for (int x = 0; x <= width; x++)
        {
            DrawLine(new Vector3(x * cellSize, 0, -0.1f), new Vector3(x * cellSize, height * cellSize, -0.1f));
        }

        for (int y = 0; y <= height; y++)
        {
            DrawLine(new Vector3(0, y * cellSize, -0.1f), new Vector3(width * cellSize, y * cellSize, -0.1f));
        }
    }
    public bool IsGridVisible()
    {
        return isGridVisible;
    }

    void DrawLine(Vector3 start, Vector3 end)
    {
        GameObject line = new GameObject("GridLine");
        line.transform.SetParent(transform);

        LineRenderer lr = line.AddComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.SetPosition(0, start);
        lr.SetPosition(1, end);
        lr.material = lineMaterial;
        lr.widthMultiplier = 0.02f;
        lr.useWorldSpace = true;
        lr.sortingOrder = 10; // 그리드가 위에 표시되도록
    }
}
