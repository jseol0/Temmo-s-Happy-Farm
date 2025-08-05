using UnityEngine;

public class ObjectManager : MonoBehaviour
{
    public GameObject objectPrefab;
    public GameObject ghostPrefab;
    public PlacementUI placementUI;  
    public float gridSize = 1f;

    private GameObject currentGhost;
    private SpriteRenderer ghostRenderer;
    public GridRenderer gridRenderer;
    private GameObject selectedObject;

    private int placeableMask;

    void Start()
    {
        placeableMask = LayerMask.GetMask("Placeable");

        currentGhost = Instantiate(ghostPrefab);
        ghostRenderer = currentGhost.GetComponent<SpriteRenderer>();
        currentGhost.SetActive(false);

        placementUI.gameObject.SetActive(false); // 초기에는 꺼두기
    }

    void Update()
    {
        if (!gridRenderer || !gridRenderer.IsGridVisible())
        {
            if (currentGhost != null)
                currentGhost.SetActive(false);
            return;
        }

        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0;

        Vector3 snappedPos = new Vector3(
            Mathf.Round(mouseWorld.x / gridSize) * gridSize,
            Mathf.Round(mouseWorld.y / gridSize) * gridSize,
            0f
        );

        currentGhost.SetActive(true);
        currentGhost.transform.position = snappedPos;

        Collider2D hit = Physics2D.OverlapCircle(snappedPos, 0.1f, placeableMask);

        ghostRenderer.color = (hit == null) ?
            new Color(0f, 1f, 0f, 0.5f) :
            new Color(1f, 0f, 0f, 0.5f);

        if (Input.GetMouseButtonDown(0) && hit == null)
        {
            GameObject placed = Instantiate(objectPrefab, snappedPos, Quaternion.identity);
            SelectObject(placed);
        }

        if (Input.GetMouseButtonDown(0) && hit != null)
        {
            SelectObject(hit.gameObject);
        }
    }

    void SelectObject(GameObject obj)
    {
        selectedObject = obj;

        placementUI.gameObject.SetActive(true);
        placementUI.FollowTarget(obj.transform);
        placementUI.SetupButtons(obj, MoveObject, ConfirmPlacement, DeleteObject);
    }

    void MoveObject(GameObject obj)
    {
        obj.GetComponent<PlaceableObject>().EnableDragging();
    }

    void ConfirmPlacement(GameObject obj)
    {
        placementUI.Hide();
        obj.GetComponent<PlaceableObject>().DisableDragging();
    }

    void DeleteObject(GameObject obj)
    {
        Destroy(obj);
        placementUI.Hide();
    }
}
