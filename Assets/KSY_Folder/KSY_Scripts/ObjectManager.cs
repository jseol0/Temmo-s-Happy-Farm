using UnityEngine;

public class ObjectManager : MonoBehaviour
{
    public GameObject objectPrefab;
    public GameObject ghostPrefab;
    public GridRenderer gridRenderer;
    public float gridSize = 1f;

    private GameObject currentGhost;
    private SpriteRenderer ghostRenderer;

    private int placeableMask;

    void Start()
    {
        placeableMask = LayerMask.GetMask("Placeable");

        currentGhost = Instantiate(ghostPrefab);
        ghostRenderer = currentGhost.GetComponent<SpriteRenderer>();
        currentGhost.SetActive(false);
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

        // 고스트
        currentGhost.SetActive(true);
        currentGhost.transform.position = snappedPos;

        Collider2D hit = Physics2D.OverlapCircle(snappedPos, 0.1f, placeableMask);

        ghostRenderer.color = (hit == null) ?
            new Color(0f, 1f, 0f, 0.5f) :
            new Color(1f, 0f, 0f, 0.5f);

        // 배치
        if (Input.GetMouseButtonDown(0) && hit == null)
        {
            Instantiate(objectPrefab, snappedPos, Quaternion.identity);
        }

        // 삭제
        if (Input.GetMouseButtonDown(1) && hit != null)
        {
            Destroy(hit.gameObject);
        }
    }
}
