using System;
using UnityEditor;
using UnityEngine;

public class DroppedItemController : PoolableObject, ISaveable, IDynamicSpawned
{

    private SpriteRenderer sr;
    private ItemData data;
    private float shakeTimer;
    [SerializeField] private float shakeTime;
    [SerializeField] private float shakeAmount;
    [SerializeField] private string prefabName;
    private int shakeDir = 1;
    string UniqueID;

    private void Awake()
    {
        sr = GetComponent<SpriteRenderer>();

        if (string.IsNullOrEmpty(GetUniqueID()))
        {
            SetUniqueID(Guid.NewGuid().ToString());
            Debug.Log($"{name} 오브젝트의 Unique ID는 {UniqueID}입니다");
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

    //private void Start()
    //{
    //    // 테스트용
    //    var data = DataManager.Instance.GetDroppedItemData(DroppedItemType.Milk);
    //    SetUp(data, Vector3.zero);
    //}

    public void SetUp(ItemData data, Vector3 pos)
    {
        this.data = data;

        transform.position = pos;

        sr.sprite = data.droppedSprite;
        sr.enabled = true;

        // 드랍된 아이템 줍기 task 등록 
    }

    public ItemData PickUp()
    {
        Release();
        return data;
    }

    public override void OnReuse()
    {
        base.OnReuse();

        sr.enabled = false;
        data = null;
        shakeTimer = shakeTime;
        shakeDir = 1;
    }

    private void Update()
    {
        shakeTimer -= Time.deltaTime;
        if(shakeTimer < 0)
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
        DroppedItemSaveData data = new()
        {
            data = this.data,
            shakeTimer= this.shakeTimer,
            shakeDir= this.shakeDir,
        };

        return data;
    }

    public void RestoreState(object state)
    {
        var data = state as DroppedItemSaveData;
        this.data = data.data;
        this.shakeTimer = data.shakeTimer;
        this.shakeDir = data.shakeDir;
    }
}
