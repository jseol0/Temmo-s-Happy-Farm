using UnityEngine;
using System.Collections;
using System;
using DG.Tweening;
using UnityEngine.UI;
using System.Collections.Generic;


public class KettleController : MonoBehaviour, ISaveable
{

    public static KettleController Instance { get; private set; }

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite[] makingSprites; // 반복할 4개 스프라이트
    [SerializeField] private Sprite idleSprite;      // 기본 스프라이트
    [SerializeField] private Slider slider;

    public bool isMaking = false;
    private float currentTime = 0f;
    private float targetTime = 0f;
    private int potionIndex = 0;


    private int currentSpriteIndex = 0;
    private float spriteChangeInterval = 0.2f; // 0.2초마다 변경
    private float spriteChangeTimer = 0f;

    private string UniqueID = "";

    private PotionData potionData;

    private List<PotionData> potionQueue = new List<PotionData>();

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
            return;
        }
    }

    //private void Update()
    //{
    //    if (isMaking)
    //    {
    //        Debug.Log("솥 : 작동중 ");
    //        // Sprite 반복 출력
    //        spriteChangeTimer += Time.deltaTime;
    //        if (spriteChangeTimer >= spriteChangeInterval)
    //        {
    //            spriteChangeTimer = 0f;
    //            currentSpriteIndex = (currentSpriteIndex + 1) % makingSprites.Length;
    //            if (spriteRenderer != null && makingSprites.Length > 0)
    //                spriteRenderer.sprite = makingSprites[currentSpriteIndex];
    //        }
    //    }
    //    else
    //    {
    //        Debug.Log("솥 : 휴식중 ");
    //        currentSpriteIndex = 0;
    //        spriteChangeTimer = 0f;

    //        if (spriteRenderer != null)
    //        {
    //            if (idleSprite != null)
    //                spriteRenderer.sprite = idleSprite; // idle 우선
    //            else if (makingSprites != null && makingSprites.Length > 0)
    //                spriteRenderer.sprite = makingSprites[0]; // idle이 비었을 때만 대체
    //        }

    //        //자동 제작 체크
    //        if (potionData != null && SaveManager.Instance.nowPlayer.CreatePotion[potionData.index])
    //        {
    //            if (CanCraft(potionData))
    //            {
    //                SpendPotionRequiredItems(potionData);
    //                StartMakePotion(potionData);
    //            }
    //        }
    //    }
    //}

    private void Update()
    {
        if (isMaking)
        {
            // 제작 애니메이션
            spriteChangeTimer += Time.deltaTime;
            if (spriteChangeTimer >= spriteChangeInterval)
            {
                spriteChangeTimer = 0f;
                currentSpriteIndex = (currentSpriteIndex + 1) % makingSprites.Length;
                spriteRenderer.sprite = makingSprites[currentSpriteIndex];
            }
            return;
        }

        // idle 상태
        spriteRenderer.sprite = idleSprite;
        spriteChangeTimer = 0f;

        // 자동 제작 시도
        TryAutoCraft();
    }

    private void TryAutoCraft()
    {
        if (potionQueue.Count == 0) return;
        else
        {
            Debug.Log("솥 : 자동 제작 시도 " + potionQueue.Count + "개의 포션 대기열");
        }

        foreach (var potion in potionQueue)
        {
            if (CanCraft(potion))
            {
                SpendPotionRequiredItems(potion);
                StartMakePotion(potion);
                return;
            }
        }
    }

    private bool CanCraft(PotionData potionData)
    {
        if (potionData == null)
            Debug.LogError("CanCraft 호출 시 potionData가 null입니다.");
        for (int i = 0; i < potionData.RequiredCrops.Count; i++)
        {
            if (potionData.RequiredCrops[i].DataType == DataType.CropData)
            {
                if (SaveManager.Instance.nowPlayer.CropCount[potionData.RequiredCrops[i].index] < potionData.UseCropCounts[i])
                    return false;
            }
            else if (potionData.RequiredCrops[i].DataType == DataType.FruitData)
            {
                if (SaveManager.Instance.nowPlayer.FruitCount[potionData.RequiredCrops[i].index] < potionData.UseCropCounts[i])
                    return false;
            }
            else if (potionData.RequiredCrops[i].DataType == DataType.AnimalItemData)
            {
                if (SaveManager.Instance.nowPlayer.AnimalItemCount[potionData.RequiredCrops[i].index] < potionData.UseCropCounts[i])
                    return false;
            }
        }
        return true;
    }

    private void SpendPotionRequiredItems(PotionData potionData)
    {
        for (int i = 0; i < potionData.RequiredCrops.Count; i++)
        {
            if (potionData.RequiredCrops[i].DataType == DataType.CropData)
                SaveManager.Instance.nowPlayer.SpendCrop(potionData.RequiredCrops[i].index, potionData.UseCropCounts[i]);
            else if (potionData.RequiredCrops[i].DataType == DataType.FruitData)
                SaveManager.Instance.nowPlayer.SpendFruit(potionData.RequiredCrops[i].index, potionData.UseCropCounts[i]);
            else if (potionData.RequiredCrops[i].DataType == DataType.AnimalItemData)
                SaveManager.Instance.nowPlayer.SpendAnimalItem(potionData.RequiredCrops[i].index, potionData.UseCropCounts[i]);
        }
    }

    public void AddPotion(PotionData potion)
    {
        if (!potionQueue.Contains(potion))
        {
            potionQueue.Add(potion);
            potionQueue.Sort((a, b) => b.index.CompareTo(a.index)); // 내림차순
        }
    }

    public void RemovePotion(PotionData potion)
    {
        if (potionQueue.Remove(potion) == false)
            Debug.Log("솥 : 포션 제거 실패 " + potion.name);
    }

    public void GetPotionData(PotionData potion)
    {
        this.potionData = potion;
    }

    // 제작 시작
    public void StartMakePotion(PotionData potionData)
    {
        Debug.Log("솥 : 포션 제작 시작 " + potionData.name);

        if (isMaking) return; // 이미 제작 중이면 무시

        this.potionData = potionData;
        this.potionIndex = potionData.index;
        targetTime = potionData.TimeToMakeForSeconds;
        currentTime = 0f;
        isMaking = true;

        if (slider != null)
        {
            slider.gameObject.SetActive(true); // 보이게 만들기
            slider.minValue = 0f;
            slider.maxValue = targetTime;
            slider.value = 0f;
        }
        StartCoroutine(MakePotionCoroutine());
    }

    private IEnumerator MakePotionCoroutine()
    {
        while (currentTime < targetTime)
        {
            yield return new WaitForSeconds(1f);
            currentTime += 1f;
            // 필요시 UI에 진행 상황 표시
            if (slider != null)
                slider.value = currentTime;
        }
        CompletePotion();
    }

    private void CompletePotion()
    {
        isMaking = false;
        SaveManager.Instance.nowPlayer.AddPotion(potionIndex);
        Debug.Log("포션 제작 완료!");

        if (slider != null)
            slider.gameObject.SetActive(false);

        ShowPotionEffect();
    }

    private void ShowPotionEffect()
    {
        GameObject effect = new GameObject("PotionEffect");
        effect.transform.position = transform.position + new Vector3(0, 0.5f, 0);
        effect.transform.localScale = Vector3.one * 3f;

        SpriteRenderer sr = effect.AddComponent<SpriteRenderer>();
        sr.sprite = potionData.Icon;
        sr.sortingOrder = 10;

        effect.transform.DOMoveY(effect.transform.position.y + 1.5f, 1f);
        sr.DOFade(0f, 3f);

        Destroy(effect, 3.2f);
    }

    // ISaveable 구현
    public object CaptureState()
    {
        Debug.Log("저장된 IsMaking :" + isMaking);
        return new KettleSaveData
        {
            IsMaking = isMaking,
            CurrentTime = currentTime,
            TargetTime = targetTime,
            PotionIndex = potionIndex,
            PotionData = potionData,

            ActivePotions = potionQueue
        };
    }

    public void RestoreState(object state)
    {
        var data = (KettleSaveData)state;
        Debug.Log("로드된 IsMaking :" + data.IsMaking);
        isMaking = data.IsMaking;
        currentTime = data.CurrentTime;
        targetTime = data.TargetTime;
        potionIndex = data.PotionIndex;
        potionData = data.PotionData;

        potionQueue = data.ActivePotions ?? new List<PotionData>();

        // 복원 시 제작 중이었다면 코루틴 재시작
        if (isMaking)
        {
            StopAllCoroutines();
            StartCoroutine(MakePotionCoroutine());
        }
    }

    public void ResetState()
    {
        StopAllCoroutines();

        Debug.Log("솥 상태 초기화");
        isMaking = false;
        currentTime = 0f;
        targetTime = 0f;
        potionIndex = 0;
        potionData = null;

        potionQueue.Clear();

        if (spriteRenderer != null && idleSprite != null)
            spriteRenderer.sprite = idleSprite; // 초기화 시 idle 스프라이트로 설정
    }

    public string GetUniqueID()
    {
        return (UniqueID);
    }
}