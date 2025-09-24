using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UIElements;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance { get; private set; }

    [SerializeField] private LayerMask playerLayerMask; // player 레이어 체크

    // UI 입력 상태
    public bool IsUIInputActive { get; private set; }

    public PlayerInfo playerInfoUI;

    // 클릭시 수행할 작업 상태 => enum으로 리팩토링하면 좋을것같음
    public bool isCropMode = false;
    public bool IsDestroyBuildingMode { get; private set; }
    public bool IsMoveBuildingMode { get; private set; }
    public bool IsMovePreviewEnabled { get; private set; }
    private BuildingEntity selectedBuilding;


    public CropData CurrentCropData { get; private set; }
    private Camera mainCamera;

    // UI클릭 체크용 
    private List<RaycastResult> rayResults = new();


    public void SetCropMode(CropData data)
    {
        ResetClickMode();

        if (data == null)
        {
            Debug.LogWarning("작물 선택 모드 진입시 작물종류 설정 문제");
        }
        isCropMode = true;
        CurrentCropData = data;
    }

    public void EndCropMode()
    {
        CurrentCropData = null;
        isCropMode = false;
        // 크롭모드 종료 트리거 
        EventManager.Trigger(new EndCropModeEvent());
    }

    public void SetUIInputState(bool isActive)
    {
        IsUIInputActive = isActive;
        Debug.Log($"UI Input State Changed: {isActive}");
    }

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        mainCamera = Camera.main;
    }

    private T GetBuildingComponentAtMouse<T>() where T : Component
    {
        Vector2 mousePos = Input.mousePosition;
        Vector2 mousePosWorld = mainCamera.ScreenToWorldPoint(mousePos);

        var hits = Physics2D.OverlapPointAll(mousePosWorld);
        foreach (var hit in hits)
        {
            if (hit.gameObject.TryGetComponent<T>(out var comp))
                return comp;
        }
        return null;
    }


    private void Update()
    {
        // 삭제 테스트
        //if (Input.GetKeyDown(KeyCode.D))
        //{
        //    StartDestroyBuildingMode();
        //}
        //if(Input.GetKeyDown(KeyCode.M))
        //{
        //    StartMoveBuildingMode();
        //}
        // 건물 갯수에 비례한 가격 체크
        if (Input.GetKeyDown(KeyCode.D))
        {
            int cur3x3Farm = BuildManager.Instance.FarmCount[2];
            var farmData =  DataManager.Instance.GetBuildingData(BuildingType.Farm_3);
            (int gold, int crop, int tree) = farmData.IncrementalPriceData.GetCost(cur3x3Farm);
            Debug.Log($"현재 3x3 농장 갯수 : {cur3x3Farm} / 골드가격 : {gold}, 작물포인트 : {crop}, 나무포인트 : {tree}");
        }

        if (Input.GetKeyDown(KeyCode.Mouse0))
        {
            if (IsPointerOverUI()) return; // UI클릭시 건설하는거 막기

            Vector2 mousePosWorld = mainCamera.ScreenToWorldPoint(Input.mousePosition);
            RaycastHit2D hit = Physics2D.Raycast(mousePosWorld, Vector2.zero, Mathf.Infinity, playerLayerMask);

            if (hit.collider != null)
            {
                if (hit.collider.TryGetComponent<ClickableCharacter>(out var clickableChar))
                {
                    clickableChar.HandleClick();
                }

                return;
            }

            if (isCropMode)
            {
                var farm = GetBuildingComponentAtMouse<FarmController>();
                if (farm != null)
                {
                    farm.SetNextCrop(GameManager.Instance.CurrentCropData.type);
                    GameManager.Instance.EndCropMode();
                }
                return;
            }


            else if (IsDestroyBuildingMode)
            {
                var building = GetBuildingComponentAtMouse<BuildingEntity>();
                if (building != null)
                {
                    building.EnterDestroySequence();
                    ResetClickMode();
                }
                return;
            }
            else if (IsMoveBuildingMode)
            {
                if (!IsMovePreviewEnabled)
                {
                    //var building = GetBuildingComponentAtMouse<BuildingEntity>();
                    //if (building != null)
                    //{
                    //    selectedBuilding = building;
                    //    BuildManager.Instance.SetPreview(building.buildingData.type);
                    //    IsMovePreviewEnabled = true;
                    //}
                }
                else
                {
                    var field = BuildManager.Instance.Build();
                    if (field == null) return; // Build 실패인 경우 그대로 미리보기 모드 이어감
                    if (selectedBuilding != null)
                    {
                        selectedBuilding.EnterMoveSequence(field);
                    }
                    IsMovePreviewEnabled = false;
                    selectedBuilding = null;
                    ResetClickMode();
                }
                return;
            }


            else
            {
                if (BuildManager.Instance.Build(out var data) != null)
                    OnBuild(data);
            }
        }

        //if (Input.GetKeyDown(KeyCode.Mouse1) && isCropMode)
        //{
        //    if (isCropMode)
        //        EndCropMode();
        //}

        if (Input.GetKeyDown(KeyCode.Mouse1))
        {
            if (isCropMode || IsMoveBuildingMode || IsDestroyBuildingMode)
                ResetClickMode();

            BuildManager.Instance.CancelPreview();
            IsMovePreviewEnabled = false;
        }
    }

    /// <summary>
    /// 건물을 짓기 시작했을 때, 재화 소모 처리
    /// </summary>
    /// <param name="data"></param>
    private void OnBuild(BuildingData data)
    {
        if (data.IncrementalPriceData == null)
        {
            SpendGold((int)data.Cost[0]);
            SpendCropPoint((int)data.Cost[1]);
            SpendTreePoint((int)data.Cost[2]);
        }
        else
        {
            int buildingCount = BuildManager.Instance.GetCurrentBuildingNumber(data);
            (int gold, int crop, int tree) = data.IncrementalPriceData.GetCost(buildingCount - 1);

            SpendGold(gold);
            SpendCropPoint(crop);
            SpendTreePoint(tree);

            Debug.Log("asdf");
        }
    }

    public void StartBuildingMovePreview(BuildingEntity building)
    {
        IsMoveBuildingMode = true;
        selectedBuilding = building;
        BuildManager.Instance.SetPreview(building.buildingData.type);
        IsMovePreviewEnabled = true;
    }

    public void Save()
    {
        SaveManager.Instance.SaveData1();
    }

    public void Exit()
    {
        Save();
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
    }

    public void AddGold(int value)
    {
        SaveManager.Instance.nowPlayer.gold += value;
        playerInfoUI.UpdateInfo();
    }

    public void AddCropPoint(int value)
    {
        SaveManager.Instance.nowPlayer.cropPoint += value;
        playerInfoUI.UpdateInfo();
    }

    public void AddTreePoint(int value)
    {
        SaveManager.Instance.nowPlayer.treePoint += value;
        playerInfoUI.UpdateInfo();
    }

    public void AddCharacterPoint(int value)
    {
        SaveManager.Instance.nowPlayer.characterPoint += value;
        playerInfoUI.UpdateInfo();
    }

    public void SpendGold(int value)
    {
        if (SaveManager.Instance.nowPlayer.gold - value < 0)
            return;
        SaveManager.Instance.nowPlayer.gold -= value;
        playerInfoUI.UpdateInfo();
    }

    public void SpendCropPoint(int value)
    {
        if (SaveManager.Instance.nowPlayer.cropPoint - value < 0)
            return;
        SaveManager.Instance.nowPlayer.cropPoint -= value;
        playerInfoUI.UpdateInfo();
    }

    public void SpendTreePoint(int value)
    {
        if (SaveManager.Instance.nowPlayer.treePoint - value < 0)
            return;
        SaveManager.Instance.nowPlayer.treePoint -= value;
        playerInfoUI.UpdateInfo();
    }

    public void SpendCharacterPoint(int value)
    {
        if (SaveManager.Instance.nowPlayer.characterPoint - value < 0)
            return;
        SaveManager.Instance.nowPlayer.characterPoint -= value;
        playerInfoUI.UpdateInfo();
    }

    public void StartDestroyBuildingMode()
    {
        ResetClickMode();
        IsDestroyBuildingMode = true;
    }

    public void EndDestroyBuildingMode()
    {
        IsDestroyBuildingMode = false;
    }

    public void StartMoveBuildingMode()
    {
        ResetClickMode();
        IsMoveBuildingMode = true;
    }

    public void EndMoveBuildingMode()
    {
        IsMoveBuildingMode = false;
    }

    private void ResetClickMode()
    {
        if (isCropMode) EndCropMode();
        if (IsDestroyBuildingMode) EndDestroyBuildingMode();
        if (IsMoveBuildingMode) EndMoveBuildingMode();
    }

    private bool IsPointerOverUI()
    {
        if (EventSystem.current == null) return false;

        var ped = new PointerEventData(EventSystem.current)
        {
            position = Input.mousePosition
        };

        rayResults.Clear();
        EventSystem.current.RaycastAll(ped, rayResults);

        for (int i = 0; i < rayResults.Count; i++)
        {
            if (rayResults[i].module is GraphicRaycaster)
                return true;
        }
        return false;
    }
}
