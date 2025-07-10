using UnityEngine;

public class GridVisualizer : MonoBehaviour
{
    public int width = 20;
    public int height = 20;
    public float cellSize = 1f;
    public Color gridColor = Color.gray;

    void OnDrawGizmos()
    {
        Gizmos.color = gridColor;

        for (int x = 0; x <= width; x++)
        {
            Vector3 from = new Vector3(x * cellSize, 0, 0);
            Vector3 to = new Vector3(x * cellSize, height * cellSize, 0);
            Gizmos.DrawLine(from, to);
        }

        for (int y = 0; y <= height; y++)
        {
            Vector3 from = new Vector3(0, y * cellSize, 0);
            Vector3 to = new Vector3(width * cellSize, y * cellSize, 0);
            Gizmos.DrawLine(from, to);
        }
    }
}
