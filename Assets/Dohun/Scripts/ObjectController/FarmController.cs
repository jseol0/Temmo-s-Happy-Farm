using Gpm.Common.ThirdParty.MessagePack.Resolvers;
using System.Collections.Generic;
using UnityEngine;

public enum FarmState
{
    None, // 건설 직후 아무것도 안하는 상태
    CropSelected, // 작물 종류를 선택해서 심어지길 기다리는 상태
    Growing, // 작물이 성장중인 상태
    ReadyToHarvest, // 성장이 끝나서 수확을 기다리는 상태
}
public class FarmController : BuildingEntity
{
    [Header("밭 속성")]
    [SerializeField] private ProgressBarController barObject;
    [SerializeField] private List<CropFieldController> crops;  // 밭 안에서 작물이 심어지는 타일 숫자만큼, 왼쪽위에서 오른쪽 순서로

    [Header("성장 관련 속성")]
    [SerializeField] private float wetTileDuration; // 물 준 타일이 마르는 시간

    public CropData CurrentCropData { private set; get; } // 지금 자라고 있는 작물
    public CropData NextCropData { private set; get; } // 다음에 심을 작물
    private FarmState state = FarmState.None;

    private float wetTimer;
    private bool isTileWet;

    private float growTime;
    private float growTimer;
    private float maxGrowthStage;
    private int currentGrowhStage;

    public void SetNextCrop(CropType type)
    {
        if (type == CropType.nothing)
            NextCropData = null;
        else
            NextCropData = DataManager.Instance.GetCropData(type);

        Debug.Log($"{gameObject.name}: 다음 심을 작물 설정 됨 : {type}");
    }

    public void PlantSeed()
    {
        CurrentCropData = NextCropData;
        if (CurrentCropData == null)
        {
            Debug.LogWarning($"농장건물에 작물 종류를 설정하기 전에 씨앗심기 호출");
        }
        foreach (var crop in crops)
        {
            crop.SetCropData(CurrentCropData);
            crop.Plant();
        }

        growTime = CurrentCropData.TimeToGrow;
        growTimer = 0;
        currentGrowhStage = 0;
        maxGrowthStage = CurrentCropData.MaxGrowthStage;

        barObject.SetBar(true);
        state = FarmState.Growing;

        Debug.Log($"{gameObject.name}: 씨앗 심기 완료");
    }

    protected override void Awake()
    {
        base.Awake();
    }

    protected override void Start()
    {
        base.Start();
        ResetFarm();
    }

    protected override void OnPointerClickEvent()
    {
        base.OnPointerClickEvent();
    }

    protected override void OnPointerEnterEvent()
    {
        base.OnPointerEnterEvent();
    }

    protected override void OnPointerExitEvent()
    {
        base.OnPointerExitEvent();
    }

    protected override void Update()
    {
        base.Update();

        //테스트용
        if (Input.GetKeyDown(KeyCode.A))
        {
            Debug.Log("A");
            SetNextCrop(CropType.carrot);
        }
        if (Input.GetKeyDown(KeyCode.B))
        {
            Debug.Log("B");
            PlantSeed();
        }
        if (Input.GetKeyDown(KeyCode.C))
        {
            Debug.Log("C");
            SetFieldsWet();
        }
        if (Input.GetKeyDown(KeyCode.D))
        {
            Debug.Log("D");
            Harvest();
        }

        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("E");
            SetNextCrop(CropType.nothing);
        }



        switch (state)
        {
            case FarmState.None: // 대기중, 심을 작물을 선택하면 SetNextCrop을 통해 다음상태로 진행
                if (NextCropData == null) return;
                StartGrowCycle();
                break;
            case FarmState.CropSelected: // 대기중, 캐릭터가 와서 씨앗을 심으면 PlantSeed를 통해 다음상태로 진행
                return;
            case FarmState.Growing: // 작물 성장중, 타일에 물이 마르는지 체크, 성장이 끝나면 
                if (isTileWet) // 타일에 물이 있는동안만 성장
                {
                    wetTimer -= Time.deltaTime;
                    if (wetTimer < 0)
                        SetFieldsDry();

                    growTimer += Time.deltaTime;
                    float timePerStage = growTime / maxGrowthStage;
                    float growthPercentage = growTimer / growTime;
                    barObject.SetBarScale(growthPercentage);
                    // 성장 단계에 맞춰 작물 스프라이트 변경
                    while (growTimer > (currentGrowhStage + 1) * timePerStage && currentGrowhStage < maxGrowthStage)
                    {
                        Debug.Log($"{gameObject.name}: 농작물 성장 {currentGrowhStage} 단계 => {currentGrowhStage+1} 단계");
                        currentGrowhStage++;
                        foreach (var crop in crops)
                        {
                            crop.SetSpriteByGrowthStage(currentGrowhStage);
                        }
                    }
                    if (currentGrowhStage >= maxGrowthStage)
                    {
                        barObject.SetBar(false);
                        StartHarvestState();
                    }
                }
                break;
            case FarmState.ReadyToHarvest:
                break;
        }



    }

    private void StartHarvestState()
    {
        Debug.Log($"{gameObject.name}: 성장 완료");
        // 작물 수확 Task 발생 이벤트 트리거
        SetFieldsDry();
        state = FarmState.ReadyToHarvest;
    }

    /// <summary>
    /// 캐릭터가 작물 수확 시 농작물 필드 리셋
    /// </summary>
    public void Harvest()
    {
        // 농작물 획득 이벤트 트리거
        Debug.Log($"{gameObject.name}: 수확 완료");
        ResetFarm();

    }

    private void StartGrowCycle()
    {
        if (state != FarmState.None) return;

        Debug.Log($"{gameObject.name}: 성장 사이클 시작");
        state = FarmState.CropSelected;
        // 작물 심기 Task 발생 이벤트 트리거

    }

    public void SetFieldsWet()
    {
        
        isTileWet = true;
        wetTimer = wetTileDuration;
        foreach (var crop in crops)
        {
            crop.SetTileWet();
        }
        Debug.Log($"{gameObject.name}: 물주기 완료");
    }

    private void SetFieldsDry()
    {
        isTileWet = false;
        foreach (var crop in crops)
        {
            crop.SetTileDry();
        }
        Debug.Log($"{gameObject.name}: 타일에 물 마름");
        // 물주기 Task 이벤트 발생
    }

    /// <summary>
    /// 농장 초기화
    /// </summary>
    public void ResetFarm()
    {
        state = FarmState.None;

        foreach (var crop in crops)
        {
            crop.ResetCropField();
        }

        Debug.Log($"{gameObject.name}: 농장 초기화 완료");
    }
}
