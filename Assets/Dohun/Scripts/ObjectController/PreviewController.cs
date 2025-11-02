using DG.Tweening;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.Tilemaps;
using UnityEngine.UIElements;

public class PreviewController : MonoBehaviour
{
    private Camera cam;
    private Vector3 mousePos;
    private BoxCollider2D col;
    private LayerMask layerMask;
    [SerializeField] private float cellSize = 1f;
    [SerializeField] private Tilemap groundTilemap;
    private Vector2 size;

    public BuildingType buildingType { get; private set; }

    private SpriteRenderer sr;
    void Start()
    {
        cam = Camera.main;
        sr = GetComponentInChildren<SpriteRenderer>();
        col = GetComponent<BoxCollider2D>();
        layerMask = LayerMask.GetMask("Placeable") + LayerMask.GetMask("CannotBuild");

        gameObject.SetActive(false);
    }

    public void SetCellSize(float cellSize)
    {
        this.cellSize = cellSize;
    }

    public void SetPreview(BuildingData data)
    {
        // 스프라이트 설정
        var original = data.Prefab;
        var sourceSR = original.GetComponentInChildren<SpriteRenderer>();
        sr.sprite = sourceSR.sprite;
        sr.color = new Color(1, 1, 1, 0.4f); // 반투명

        if (data.Prefab.TryGetComponent<BuildingEntity>(out var building))
        {
            size = building.Size;
            sr.transform.localScale = building.sr.transform.localScale;
        }

        buildingType = data.type;
        // 기존 콜라이더 제거
        if (col != null)
            Destroy(col);

        // 콜라이더 복사
        var sourceCol = original.GetComponent<BoxCollider2D>();
        if (sourceCol == null)
        {
            Debug.LogWarning($"{original.name} 의 콜라이더가 없습니다");
            return;
        }
        if (sourceCol != null)
        {
            col = gameObject.AddComponent(sourceCol.GetType()) as BoxCollider2D;
            col.size = sourceCol.size;
            col.offset = sourceCol.offset;
            col.isTrigger = true;
        }


        gameObject.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        GridSnap();
        sr.color = CanBuild() ? new Color(1, 1, 1, 0.4f) : new Color(1, 0, 0, 0.4f);
    }

    private void GridSnap()
    {
        mousePos = cam.ScreenToWorldPoint(Input.mousePosition);
        mousePos.z = 0;

        mousePos.x = Mathf.Floor(mousePos.x / cellSize) * cellSize + cellSize / 2f;
        mousePos.y = Mathf.Floor(mousePos.y / cellSize) * cellSize + cellSize / 2f;

        float halfOffset = cellSize / 2f; // 짝수사이즈인 건물은 0.5칸 보정
        if (Mathf.RoundToInt(size.x) % 2 == 0)
            mousePos.x += halfOffset;
        if (Mathf.RoundToInt(size.y) % 2 == 0)
            mousePos.y += halfOffset;

        transform.position = mousePos;
    }

    public void TurnOff()
    {
        gameObject.SetActive(false);
    }

    public bool CanBuild()
    {
        Bounds bound = col.bounds;
        bound.Expand(-1e-3f);

        Vector2 center = bound.center;
        Vector2 size = bound.size;
        //Vector2 size = Vector2.Scale(col.size, lossyScale);
        //Vector2 offset = Vector2.Scale(col.offset, lossyScale);
        //Vector2 center = (Vector2)col.transform.position + offset;

        Collider2D hit = Physics2D.OverlapBox(center, size, 0f, layerMask);
        if (hit != null) return false;



        Vector3Int min = groundTilemap.WorldToCell(bound.min);
        Vector3Int max = groundTilemap.WorldToCell(bound.max);

        for (int i = min.x; i <= max.x; i++)
        {
            for (int j = min.y; j <= max.y; j++)
            {
                var cell = new Vector3Int(i, j, 0);
                if (!(groundTilemap.HasTile(cell)|| ZoneManager.Instance.HasTile(cell))) return false;
            }
        }

        return true;

    }

}
