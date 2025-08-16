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

    private GameObject selectedPrefab;   // 배치할 프리팹
    private GameObject currentGhost;     // 미리보기 고스트
    private SpriteRenderer ghostRenderer;
    private GameObject selectedObject;   // 선택된 실제 오브젝트

    private int placeableMask;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else Destroy(gameObject);
    }

    void Start()
    {
        placeableMask = LayerMask.GetMask("Placeable");

        if (!placementUI)
            placementUI = Object.FindFirstObjectByType<PlacementUI>(FindObjectsInactive.Include);

        if (placementUI) placementUI.gameObject.SetActive(false);
    }

    void Update()
    {
        if (selectedPrefab == null) return;

        Vector3 mouseWorld = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mouseWorld.z = 0f;

        Vector3 snappedPos = new Vector3(
            Mathf.Round(mouseWorld.x / gridSize) * gridSize,
            Mathf.Round(mouseWorld.y / gridSize) * gridSize,
            0f
        );

        if (currentGhost != null)
        {
            currentGhost.SetActive(true);
            currentGhost.transform.position = snappedPos;

            Collider2D hit = Physics2D.OverlapCircle(snappedPos, 0.1f, placeableMask);

            if (!ghostRenderer)
            {
                ghostRenderer = currentGhost.GetComponent<SpriteRenderer>();
                if (!ghostRenderer) ghostRenderer = currentGhost.GetComponentInChildren<SpriteRenderer>();
            }
            if (ghostRenderer != null)
            {
                Color c = (hit == null) ? new Color(0f, 1f, 0f, 0.5f) : new Color(1f, 0f, 0f, 0.5f);
                ghostRenderer.color = c;
            }

            // 새 오브젝트 배치
            if (Input.GetMouseButtonDown(0) && hit == null)
            {
                GameObject placed = Instantiate(selectedPrefab, snappedPos, Quaternion.identity);

                var placedRenderer = placed.GetComponent<SpriteRenderer>();
                if (!placedRenderer) placedRenderer = placed.GetComponentInChildren<SpriteRenderer>();
                if (placedRenderer != null)
                {
                    Color c = placedRenderer.color;
                    c.a = 1f; // 고스트에서 실물로 복구
                    placedRenderer.color = c;
                }

                ResetGhost();
                SelectObject(placed);
            }

            // 기존 오브젝트 선택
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
        if (!ghostRenderer) ghostRenderer = currentGhost.GetComponentInChildren<SpriteRenderer>();

        if (ghostRenderer != null)
        {
            Color c = ghostRenderer.color;
            c.a = 0.5f; // 반투명 고스트
            ghostRenderer.color = c;
        }

        currentGhost.SetActive(true);

        int ignoreRaycast = LayerMask.NameToLayer("Ignore Raycast");
        currentGhost.layer = (ignoreRaycast >= 0) ? ignoreRaycast : 0;
    }

    void ResetGhost()
    {
        selectedPrefab = null;
        if (currentGhost != null)
        {
            Destroy(currentGhost);
            currentGhost = null;
            ghostRenderer = null;
        }
    }

    void SelectObject(GameObject obj)
    {
        selectedObject = obj;

        if (!placementUI)
        {
            placementUI = Object.FindFirstObjectByType<PlacementUI>(FindObjectsInactive.Include);
            if (!placementUI)
            {
                Debug.LogWarning("PlacementUI not found");
                return;
            }
        }

        placementUI.gameObject.SetActive(true);
        placementUI.FollowTarget(obj.transform);
        placementUI.SetupButtons(obj, ConfirmPlacement, DeleteObject);
    }

    void ConfirmPlacement(GameObject obj)
    {
        // 혹시 잠겨 있었다면 확정 시 풀어준다
        var drag = obj.GetComponent<DraggableObject>();
        if (drag != null) drag.DragLocked = false;

        if (placementUI) placementUI.Hide();
    }

    // Delete: UI를 먼저 닫고, 오브젝트 삭제
    void DeleteObject(GameObject obj)
    {
        if (placementUI) placementUI.Hide();
        selectedObject = null;
        Destroy(obj);
    }
}
