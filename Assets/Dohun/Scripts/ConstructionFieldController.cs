using UnityEngine;

public class ConstructionFieldController : MonoBehaviour
{
    [SerializeField] private float alpha = 0.6f;
    [SerializeField] private SpriteRenderer buildingSprite;
    [SerializeField] private ConstructionFieldProgressBar barObject;
    private float buildTimer;
    private float buildTime;
    private float buildPercent;
    private GameObject buildingPrefab;
    
    private BoxCollider2D col;
    private bool isBuilding;
    private void Awake()
    {
        buildingSprite = GetComponentInChildren<SpriteRenderer>();
    }

    private void OnEnable()
    {
        buildTimer = 0;
        isBuilding = false;
    }

    // Update is called once per frame
    void Update()
    {

        if (!isBuilding) return;

        buildTimer += Time.deltaTime;

        // 건설진행도 막대 설정
        buildPercent = buildTimer / buildTime;
        barObject.SetBarScale(buildPercent);
        // 건설 완료시
        if(buildTimer > buildTime)
        {
            Build();
        }
    }

    private void Build()
    {
        GameObject building = Instantiate(buildingPrefab, transform.position, Quaternion.identity);
        var buildingScript = building.GetComponent<BuildingEntity>();

        buildingScript.SetUp(transform.position);

        Debug.Log("건설 완료");
        isBuilding = false;
        gameObject.SetActive(false);
        barObject.gameObject.SetActive(false);
    }

    public void SetConstruction(BuildingType type, Vector3 pos)
    {
        transform.position = pos;


        var data = DataManager.Instance.GetBuildingData(type);
        buildTimer = 0;
        this.buildTime = data.BuildTime;
        this.buildingPrefab = data.Prefab;


        // 스프라이트 설정
        GameObject original = data.Prefab;
        var sourceSR = original.GetComponentInChildren<SpriteRenderer>();
        buildingSprite.sprite = sourceSR.sprite;
        buildingSprite.color = new Color(1, 1, 1, alpha); // 반투명

        // 기존 콜라이더 제거
        if (col != null)
            Destroy(col);

        // 콜라이더 복사
        var sourceCol = original.GetComponent<BoxCollider2D>();
        if (sourceCol != null)
        {
            col = gameObject.AddComponent(sourceCol.GetType()) as BoxCollider2D;
            col.size = sourceCol.size;
            col.offset = sourceCol.offset;
            col.isTrigger = data.IsTrigger_Collider;
        }

        Debug.Log("건설 시작");
        isBuilding = true;
        barObject.gameObject.SetActive(true);
    }
}
