using UnityEngine;
using UnityEngine.Tilemaps;

public class RevealZone : MonoBehaviour
{
    [Header("Tilemap (overlay to toggle)")]
    public Tilemap overlayTilemap;                 // 덮개 타일맵
    [SerializeField] private TilemapRenderer overlayRenderer; // 비워두면 자동 캐시

    [Header("Sorting Order Switch")]
    [Tooltip("숨김 상태의 TilemapRenderer.sortingOrder")]
    public int hiddenOrder;
    [Tooltip("드러난 상태의 TilemapRenderer.sortingOrder")]
    public int revealedOrder;
    [Tooltip("씬 시작 시 강제로 숨김으로 맞출지 여부")]
    public bool forceHiddenOnAwake = false;
    private bool isRevealed;


    void Awake()
    {
        if (!overlayRenderer && overlayTilemap)
            overlayRenderer = overlayTilemap.GetComponent<TilemapRenderer>();

        if (forceHiddenOnAwake && overlayRenderer)
            overlayRenderer.sortingOrder = hiddenOrder;
    }

    /// <summary>영역을 드러냄(정렬 순서만 변경)</summary>
    public void Reveal()
    {
        if (!EnsureRenderer()) return;
        overlayRenderer.sortingOrder = revealedOrder;
        isRevealed = true;
    }

    /// <summary>다시 가림</summary>
    public void Hide()
    {
        if (!EnsureRenderer()) return;
        overlayRenderer.sortingOrder = hiddenOrder;
        isRevealed = false;
    }

    bool EnsureRenderer()
    {
        if (!overlayRenderer && overlayTilemap)
            overlayRenderer = overlayTilemap.GetComponent<TilemapRenderer>();
        if (!overlayRenderer)
        {
            Debug.LogError($"[RevealZone:{name}] TilemapRenderer가 없습니다.");
            return false;
        }
        return true;
    }

    public bool HasTile(Vector3Int v3int)
    {
        if (!isRevealed) return false;
        return overlayTilemap.HasTile(v3int);
    }

    // 에디터 테스트용
    [ContextMenu("Test Reveal")] void _TestReveal() => Reveal();
    [ContextMenu("Test Hide")] void _TestHide() => Hide();
}
