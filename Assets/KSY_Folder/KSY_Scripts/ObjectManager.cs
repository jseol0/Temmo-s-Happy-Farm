using UnityEngine;
using UnityEngine.UI;

public class ObjectManager : MonoBehaviour
{
    public static ObjectManager Instance;

    public GameObject objectPrefab;
    public GameObject ghostPrefab;
    public bool deleteMode = false;
    public Button toggleDeleteButton;

    private GameObject currentGhost;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        if (toggleDeleteButton != null)
        {
            toggleDeleteButton.onClick.AddListener(ToggleDeleteMode);
        }

        // 초기 미리보기 오브젝트 생성
        currentGhost = Instantiate(ghostPrefab);
    }

    void Update()
    {
        Vector3 gridPos = GetMouseGridPosition();

        // 배치 모드일 때만 미리보기 보이기
        if (!deleteMode && currentGhost != null)
        {
            currentGhost.SetActive(true);
            currentGhost.transform.position = gridPos;
        }
        else if (currentGhost != null)
        {
            currentGhost.SetActive(false);
        }

        // 실제 배치
        if (Input.GetMouseButtonDown(0) && !deleteMode)
        {
            Instantiate(objectPrefab, gridPos, Quaternion.identity);
        }
    }

    public void ToggleDeleteMode()
    {
        deleteMode = !deleteMode;
        Debug.Log("Delete Mode: " + deleteMode);
    }

    Vector3 GetMouseGridPosition()
    {
        Vector3 mousePos = Input.mousePosition;
        mousePos.z = 5f; // 카메라 거리
        Vector3 worldPos = Camera.main.ScreenToWorldPoint(mousePos);

        // 격자 스냅
        float gridSize = 1f;
        float x = Mathf.Round(worldPos.x / gridSize) * gridSize;
        float y = Mathf.Round(worldPos.y / gridSize) * gridSize;
        float z = Mathf.Round(worldPos.z / gridSize) * gridSize;

        return new Vector3(x, y, z);
    }
}
