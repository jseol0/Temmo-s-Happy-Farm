using UnityEngine;

public class PreviewController : MonoBehaviour
{
    private Camera cam;
    private Vector3 mousePos;
    [SerializeField] private float cellSize = 1f;
    [SerializeField] private Vector2 size;
    [SerializeField] private GameObject buildingPrefab;
    void Start()
    {
        cam = Camera.main;
    }

    // Update is called once per frame
    void Update()
    {
        mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        mousePos.x = Mathf.Floor(mousePos.x / cellSize) * cellSize + cellSize / 2f;
        mousePos.y = Mathf.Floor(mousePos.y / cellSize) * cellSize + cellSize / 2f;

        transform.position = mousePos;
    }
}
