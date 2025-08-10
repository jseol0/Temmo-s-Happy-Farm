using UnityEngine;
using System.Collections.Generic;

public class ObjectManager : MonoBehaviour
{
    public static ObjectManager Instance; 

    [Header("Prefabs")]
    public List<GameObject> objectPrefabs; 
    public PlacementUI placementUI;
    public GridRenderer gridRenderer;
    public float gridSize = 1f;

    private GameObject selectedPrefab;     // 현재 선택된 프리팹
    private GameObject currentGhost;       // 화면에 따라다니는 고스트
    private SpriteRenderer ghostRenderer;
    private GameObject selectedObject;     // 클릭한 실제 오브젝트

    private int placeableMask;

    void Awake()
    {
        
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        placeableMask = LayerMask.GetMask("Placeable");
        placementUI.gameObject.SetActive(false);
    }

    void Update()
    {
        // 조건이 맞지 않으면 고스트 비활성화
        if (!gridRenderer || !gridRenderer.IsGridVisible() || selectedPrefab == null)
        {
            if (currentGhost != null) currentGhost.SetActive(false);
            return;
        }

        // 마우스 위치 → 월드 그리드 스냅
        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0;

        Vector3 snappedPos = new Vector3(
            Mathf.Round(mouseWorld.x / gridSize) * gridSize,
            Mathf.Round(mouseWorld.y / gridSize) * gridSize,
            0f
        );

        // 고스트 표시
        if (currentGhost != null)
        {
            currentGhost.SetActive(true);
            currentGhost.transform.position = snappedPos;

            // 겹치는 오브젝트 있는지 체크
            Collider2D hit = Physics2D.OverlapCircle(snappedPos, 0.1f, placeableMask);
            ghostRenderer.color = (hit == null) ? new Color(0f, 1f, 0f, 0.5f) : new Color(1f, 0f, 0f, 0.5f);

            // 클릭 시 배치
            if (Input.GetMouseButtonDown(0) && hit == null)
            {
                GameObject placed = Instantiate(selectedPrefab, snappedPos, Quaternion.identity);

                // 배치된 건물은 투명도 복구
                SpriteRenderer placedRenderer = placed.GetComponent<SpriteRenderer>();
                if (placedRenderer != null)
                {
                    Color c = placedRenderer.color;
                    c.a = 1f;
                    placedRenderer.color = c;
                }

                ResetGhost();
                SelectObject(placed);
            }

            // 이미 존재하는 오브젝트 클릭 → 선택
            if (Input.GetMouseButtonDown(0) && hit != null)
            {
                SelectObject(hit.gameObject);
            }
        }
    }

    public GameObject GetPrefabByIndex(int index)
    {
        if (index < 0 || index >= objectPrefabs.Count)
        {
            Debug.LogWarning("Invalid prefab index");
            return null;
        }
        return objectPrefabs[index];
    }

    public void StartConstruction(int index)
    {
        GameObject prefab = GetPrefabByIndex(index);
        if (prefab == null) return;

        selectedPrefab = prefab;

        if (currentGhost != null) Destroy(currentGhost);

        currentGhost = Instantiate(selectedPrefab);
        ghostRenderer = currentGhost.GetComponent<SpriteRenderer>();

        if (ghostRenderer != null)
        {
            Color c = ghostRenderer.color;
            c.a = 0.5f; // 반투명 고스트
            ghostRenderer.color = c;
        }

        currentGhost.SetActive(true);
    }

    void ResetGhost()
    {
        selectedPrefab = null;
        if (currentGhost != null)
        {
            Destroy(currentGhost);
            currentGhost = null;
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
