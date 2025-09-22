using System.Collections.Generic;
using UnityEngine;

public class CropFieldController : MonoBehaviour
{
    [SerializeField] private GameObject tile;
    [SerializeField] private GameObject plantPlace;

    [SerializeField] private Sprite dirtTile;
    [SerializeField] private Sprite wetTile;
    [SerializeField] private Sprite emptyPlantPlace;
    [SerializeField] private Sprite seedPlantPlace;
    private List<Sprite> cropSprites = new();

    private CropData data;

    private SpriteRenderer tileSR;
    private SpriteRenderer plantPlaceSR;

    public bool isPlanted = false;
    public bool isWatered = false;
    public bool isHarvested = false;
    public bool isWaitingPickup = false;

    private void Awake()
    {
        tileSR = tile.GetComponent<SpriteRenderer>();
        plantPlaceSR = plantPlace.GetComponent<SpriteRenderer>();
    }


    /// <summary>
    /// 작물 데이터 설정 및 초기화
    /// 심을 작물이 없을 땐 파라미터에 null(농장 건물 생성시 초기화 및 아무것도 심지 않을 때)
    /// </summary>
    /// <param name="data"></param>
    public void ResetCropField()
    {
        SetTileDry();

        plantPlaceSR.sprite = emptyPlantPlace;

    }

    /// <summary>
    /// 작물 필드에 작물데이터 설정
    /// 기존 데이터와 같은 데이터면 리턴
    /// 파라미터가 null이면 스프라이트 리스트 리셋
    /// </summary>
    /// <param name="data"></param>
    public void SetCropData(CropData data)
    {
        if (this.data == data) return;

        cropSprites.Clear();
        this.data = data;
        if (data == null) return;


        cropSprites = new List<Sprite>(data.Sprites);

    }

    /// <summary>
    /// 캐릭터가 심기 작업 후 씨앗 심기
    /// </summary>
    public void Plant()
    {
        plantPlaceSR.sprite = seedPlantPlace;
    }

    public bool IsReadyToHarvest()
    {
        return isPlanted && !isHarvested;
    }

    /// <summary>
    /// 성장 단계에 맞춰 스프라이트 설정 (1 ~ MaxGrowhStage)
    /// </summary>
    /// <param name="growthStage"></param>
    public void SetSpriteByGrowthStage(int growthStage)
    {
        if (growthStage > data.MaxGrowthStage)
        {
            Debug.LogWarning($"{data.name} : SetCropGrowhStage 인덱스 오류");
            return;
        }

        plantPlaceSR.sprite = cropSprites[growthStage - 1];
    }

    public void SetTileDry()
    {
        tileSR.sprite = dirtTile;
    }

    public void SetTileWet()
    {
        tileSR.sprite = wetTile;
    }

    public void NotifyPlantedToFarm()
    {
        isPlanted = true;
        isHarvested = false;
        plantPlaceSR.sprite = seedPlantPlace;
        GetComponentInParent<FarmController>().NotifyTilePlanted();
    }

    public void NotifyWateredToFarm()
    {
        isWatered = true;
        tileSR.sprite = wetTile;
        GetComponentInParent<FarmController>().NotifyTileWatered();
    }

    public void NotifyHarvestedToFarm()
    {
        isPlanted = false;
        isWatered = false;
        plantPlaceSR.sprite = emptyPlantPlace;

        DropCrop();

        isHarvested = true;

        GetComponentInParent<FarmController>().NotifyTileHarvested();
    }

    public void DropCrop()
    {
        if (data == null)
        {
            Debug.LogError("[DropCrop] data is NULL (로드/초기화 순서를 확인하세요)");
            return;
        }
        if (data.Prefab == null)
        {
            Debug.LogError($"[DropCrop] data.Prefab is NULL (CropData='{data.name}')");
            return;
        }
        if (PoolManager.Instance == null)
        {
            Debug.LogError("[DropCrop] PoolManager.Instance is NULL (씬 초기화 순서 확인)");
            return;
        }

        // 작물의 드랍아이템 생성
        var go = PoolManager.Instance.Get(data.Prefab);
        var obj = go.GetComponent<DroppedItemController>();
        obj.SetUp(data, transform.position);
        obj.PopUp();

        // 아이템에 상위 FarmController 정보를 저장합니다.
        obj.ownerFarm = GetComponentInParent<FarmController>();
        obj.ownerCropField = this;

        // 아이템이 드롭될 때, FarmController에게 해당 아이템을 알려줍니다.
        GetComponentInParent<FarmController>().AddDroppedItem(obj);
        isWaitingPickup = true;
    }

    public void NotifyPickupTaskComplete()
    {
        isWaitingPickup = false;
    }
}
