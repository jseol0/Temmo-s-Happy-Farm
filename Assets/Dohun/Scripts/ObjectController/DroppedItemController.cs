using DG.Tweening;
using System;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;

public class DroppedItemController : PoolableObject, ISaveable, IDynamicSpawned
{

    private SpriteRenderer sr;
    public ItemData Data { get; private set; }
    private float shakeTimer;
    [SerializeField] private float shakeTime;
    [SerializeField] private float shakeAmount;
    [SerializeField] private string prefabName;
    private int shakeDir = 1;
    string UniqueID;

    [Header("Pop Settings")]
    public float appearDuration = 0.28f;        // 스케일 커지는 시간
    public float overshoot = 1.6f;              // OutBack 튕김 강도
    public float jumpHeight = 0.3f;             // 점프 높이
    public float jumpDuration = 0.22f;          // 점프 시간
    public int jumpCount = 1;                   // 점프 횟수
    public Vector3 punchScale = new(0.15f, 0.15f, 0f); // 착지 후 흔들림

    private Vector3 initScale;
    private Vector3 initPos;

    // 이 아이템을 드롭한 농장(밭) 또는 과일나무 컨트롤러
    [HideInInspector] public FarmController ownerFarm;
    [HideInInspector] public CropFieldController ownerCropField;
    [HideInInspector] public FruitTreeController ownerFruitTree;


    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

        if (string.IsNullOrEmpty(GetUniqueID()))
        {
            SetUniqueID(Guid.NewGuid().ToString());
            Debug.Log($"{name} 오브젝트의 Unique ID는 {UniqueID}입니다");
        }

        initScale = transform.localScale;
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

    //private void Start()
    //{
    //    // 테스트용
    //    var data = DataManager.Instance.GetDroppedItemData(DroppedItemType.Milk);
    //    SetUp(data, Vector3.zero);
    //}

    public void SetUp(ItemData data, Vector3 pos)
    {
        this.Data = data;

        transform.position = pos;

        sr.sprite = data.droppedSprite;
        sr.enabled = true;

        ownerFarm = null;
        ownerCropField = null;
        ownerFruitTree = null;

        // 드랍된 아이템 줍기 task 등록 

        /*       Task pickupTask = new Task(TaskType.Pickup, this.transform.position, this.gameObject);
               TaskManager.Instance.AddTask(pickupTask);*/
    }

    public void PopUp()
    {
        transform.DOKill(); // DOTween 애니메이션 초기화
        transform.localScale = Vector3.zero;
        initPos = transform.position;

        Sequence seq = DOTween.Sequence().SetLink(gameObject);

        // 스케일 "OutBack"으로 튀어나오기 + 점프
        seq.Append(transform.DOScale(initScale, appearDuration)
                    .SetEase(Ease.OutBack, overshoot))
           .Join(transform.DOJump(initPos, jumpHeight, jumpCount, jumpDuration)) // 월드 좌표 점프
           .Append(transform.DOPunchScale(punchScale, 0.12f, 10, 0.9f)); // 가벼운 흔들림
    }

    public ItemData PickUp()
    {
        //Release();
        sr.enabled = false;
        return Data;
    }

    public override void OnReuse()
    {
        base.OnReuse();

        sr.enabled = false;
        Data = null;
        shakeTimer = shakeTime;
        shakeDir = 1;
    }

    private void Update()
    {
        shakeTimer -= Time.deltaTime;
        if (shakeTimer < 0)
        {
            shakeTimer = shakeTime;
            Shake();
        }
    }

    private void Shake()
    {
        transform.position += shakeAmount * shakeDir * Vector3.up;
        shakeDir *= -1;
    }

    public string GetPrefabName()
    {
        return prefabName;
    }

    public void SetUniqueID(string id)
    {
        UniqueID = id;
    }

    public string GetUniqueID()
    {
        return UniqueID;
    }

    public object CaptureState()
    {
        bool isAnimal = false;
        AnimalItemType type = AnimalItemType.None;
        if (Data is AnimalItemData)
        {
            type = (Data as AnimalItemData).Type;
            isAnimal = true;
        }

        DroppedItemSaveData data = new()
        {
            IsAnimalItem = isAnimal,
            type = type,
            shakeTimer = this.shakeTimer,
            shakeDir = this.shakeDir,
        };

        return data;
    }

    public void RestoreState(object state)
    {
        var data = state as DroppedItemSaveData;

        if (!data.IsAnimalItem)             // 과일, 작물 등의 아이템은 로드시 파괴하고 각 소유주가 다시 드랍함
        {
            Release();
            return;
        }

        var itemData = DataManager.Instance.GetAnimalItemData(data.type);
        if (itemData == null)
        {
            Debug.LogError($"[DroppedItem] Unknown AnimalItemType: {data.type}");
            Release();
            return;
        }

        this.shakeTimer = data.shakeTimer;
        this.shakeDir = data.shakeDir;

        SetUp(itemData, transform.position);
        
        // 달걀 우유 등 동물드랍아이템은 로드시 PickUp Task 생성
        Task pickupTask = new Task(TaskType.Pickup, this.transform.position, this.gameObject); 
        if (TaskManager.Instance != null)
            TaskManager.Instance.AddTask(pickupTask);
    }

    /// 아이템의 스프라이트 정보를 반환
    public Sprite GetSprite()
    {
        return sr.sprite;
    }
}
