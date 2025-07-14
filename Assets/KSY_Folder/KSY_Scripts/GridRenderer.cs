using UnityEngine;

public class GridRenderer : MonoBehaviour
{
    public int width = 20;
    public int height = 20;
    public float cellSize = 1f;
    public Material lineMaterial;

    void Start()
    {
        DrawGrid();
    }

    void DrawGrid()
    {
        for (int x = 0; x <= width; x++)
        {
            DrawLine(
                new Vector3(x * cellSize, 0, -0.1f),
                new Vector3(x * cellSize, height * cellSize, -0.1f)
            );
        }

        for (int y = 0; y <= height; y++)
        {
            DrawLine(
                new Vector3(0, y * cellSize, -0.1f),
                new Vector3(width * cellSize, y * cellSize, -0.1f)
            );
        }
    }

    void DrawLine(Vector3 start, Vector3 end)
    {
        GameObject lineObj = new GameObject("GridLine");
        lineObj.transform.SetParent(transform);

        LineRenderer lr = lineObj.AddComponent<LineRenderer>();
        lr.positionCount = 2;

        start.z = -0.1f;
        end.z = -0.1f;

        lr.SetPosition(0, start);
        lr.SetPosition(1, end);
        lr.material = lineMaterial;
        lr.widthMultiplier = 0.02f;
        lr.useWorldSpace = true;
    }

}
