using UnityEngine;

public class GridManager : MonoBehaviour
{
    public static GridManager Instance;

    public GameObject gridParent;  // 선들이 붙을 부모 오브젝트
    public Material lineMaterial;
    public int width = 20;
    public int height = 20;
    public float cellSize = 1f;

    private bool gridVisible = false;

    void Awake()
    {
        Instance = this;
        if (gridParent != null) gridParent.SetActive(false);
    }

    public void ToggleGrid()
    {
        gridVisible = !gridVisible;

        if (gridParent == null)
        {
            GenerateGrid();
        }

        gridParent.SetActive(gridVisible);
    }

    void GenerateGrid()
    {
        gridParent = new GameObject("GridParent");

        for (int x = 0; x <= width; x++)
        {
            CreateLine(
                new Vector3(x * cellSize, 0, 0),
                new Vector3(x * cellSize, height * cellSize, 0)
            );
        }

        for (int y = 0; y <= height; y++)
        {
            CreateLine(
                new Vector3(0, y * cellSize, 0),
                new Vector3(width * cellSize, y * cellSize, 0)
            );
        }

        gridParent.SetActive(gridVisible);
    }

    void CreateLine(Vector3 start, Vector3 end)
    {
        GameObject line = new GameObject("GridLine");
        line.transform.parent = gridParent.transform;

        LineRenderer lr = line.AddComponent<LineRenderer>();
        lr.positionCount = 2;
        lr.SetPosition(0, start);
        lr.SetPosition(1, end);
        lr.material = lineMaterial;
        lr.startWidth = 0.02f;
        lr.endWidth = 0.02f;
        lr.sortingOrder = -1; // 다른 오브젝트 뒤로 가게
    }
}
