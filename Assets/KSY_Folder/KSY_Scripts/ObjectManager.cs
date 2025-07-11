using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UI;

public class ObjectManager : MonoBehaviour
{
    public static ObjectManager Instance;

    public GameObject objectPrefab;
    public GameObject ghostPrefab;
    public Tilemap tilemap;
    public Button toggleDeleteButton;

    public bool deleteMode = false;
    private GameObject currentGhost;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (toggleDeleteButton != null)
            toggleDeleteButton.onClick.AddListener(ToggleDeleteMode);
    }

    void Update()
    {
        Vector3Int cellPos = tilemap.WorldToCell(Camera.main.ScreenToWorldPoint(Input.mousePosition));
        Vector3 cellCenter = tilemap.GetCellCenterWorld(cellPos);

        // 고스트 표시
        if (!deleteMode)
        {
            if (currentGhost == null)
                currentGhost = Instantiate(ghostPrefab);

            currentGhost.transform.position = cellCenter;
        }

        // 좌클릭 배치
        if (Input.GetMouseButtonDown(0) && !deleteMode)
        {
            Collider2D hit = Physics2D.OverlapCircle(cellCenter, 0.1f); 
            if (hit == null)
            {
                Instantiate(objectPrefab, cellCenter, Quaternion.identity);
                Debug.Log("프리팹 생성 at " + cellCenter);
            }
        }
    }


    public void ToggleDeleteMode()
    {
        deleteMode = !deleteMode;
    }
}
