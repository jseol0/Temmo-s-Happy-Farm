using System;
using System.Xml;
using UnityEditor;
using UnityEngine;

public class ConstructionFieldController : PoolableObject ,ISaveable,IDynamicSpawned
{
    [SerializeField] private float alpha = 0.6f;
    [SerializeField] private SpriteRenderer buildingSprite;
    [SerializeField] private ProgressBarController barObject;
    private float buildTimer;
    private float buildTime;
    private float buildPercent;
    private GameObject buildingPrefab;
    private BuildingEntity buildingScript;
    BuildingType buildingType;

    private bool isForMove;
    
    private string UniqueId;
    [SerializeField] private string prefabName;
    
    private BoxCollider2D col;
    private bool isBuilding;
    private void Awake()
    {
        buildingSprite = GetComponentInChildren<SpriteRenderer>();

        if (string.IsNullOrEmpty(GetUniqueID()))
        {
            SetUniqueID(Guid.NewGuid().ToString());
        }
    }

    protected override void OnEnable()
    {
        base.OnEnable();
        isForMove = false;
        buildTimer = 0;
        isBuilding = false;
    }

    // Update is called once per frame
    void Update()
    {

        if (!isBuilding || isForMove) return;

        buildTimer += Time.deltaTime;

        // 건설진행도 막대 설정
        buildPercent = buildTimer / buildTime;
        barObject.SetBarScale(buildPercent);
        // 건설 완료시
        if(buildTimer > buildTime)
        {
            CompleteBuild();
        }
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        if (!Application.isPlaying && PrefabUtility.IsPartOfPrefabAsset(this))
        {
            prefabName = name; // 현재 프리팹 이름 저장
            EditorUtility.SetDirty(this); // 저장 반영
        }
    }
#endif

    private void InitialBuildAndDeactivate()
    {
        GameObject building = Instantiate(buildingPrefab, transform.position, Quaternion.identity);
        buildingScript = building.GetComponent<BuildingEntity>();
        buildingScript.SetUp(transform.position);
        building.SetActive(false);
    }

    private void CompleteBuild()
    {
        buildingScript.gameObject.SetActive(true);
        buildingScript.MarkCompleted();
        Debug.Log("건설 완료");
        Release();
    }

    public void SetConstruction(BuildingType type, Vector3? pos)
    {
        if(pos.HasValue)
            transform.position = pos.Value;
        buildingType = type;


        var data = DataManager.Instance.GetBuildingData(type);
        buildTimer = 0;
        this.buildTime = data.BuildTime;
        this.buildingPrefab = data.Prefab;

        if(buildingPrefab.TryGetComponent<BuildingEntity>(out var building))
        {
            buildingSprite.transform.localScale = building.sr.transform.localScale;
        }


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

        if(!isForMove)
            InitialBuildAndDeactivate();
    }

    public void SetConstructionFieldForMove(BuildingType type, Vector3? pos)
    {
        isForMove = true;
        SetConstruction(type, pos);
        barObject.SetBar(false);
    }

    public string GetPrefabName()
    {
        return prefabName;
    }

    public void SetUniqueID(string id)
    {
        UniqueId = id;
    }

    public string GetUniqueID()
    {
        return UniqueId;
    }

    public object CaptureState()
    {
        var data = new ConstructionFieldSave()
        {
            type = buildingType,
            buildTimer = this.buildTimer,
            IsForMove = this.isForMove,
        };

        return data;
    }

    public void RestoreState(object state)
    {
        ConstructionFieldSave data = (ConstructionFieldSave)state;

        buildingType = data.type;


        if (data.IsForMove) // 이동용인경우 로드하지않고 새로 생성
        {
            Release();
            return;
        }
        else
            SetConstruction(data.type, null);

        buildTimer = data.buildTimer;
    }

    public void DestroySelf()
    {
        Destroy(gameObject);
    }

    public override void OnRelease()
    {
        base.OnRelease();

        barObject.gameObject.SetActive(false);
        isBuilding = false;

    }
}
