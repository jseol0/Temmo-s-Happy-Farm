using UnityEngine;
using System.Collections;
using System;
using DG.Tweening;


public class KettleController : MonoBehaviour, ISaveable
{

    public static KettleController Instance { get; private set; }

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite[] makingSprites; // 반복할 4개 스프라이트
    [SerializeField] private Sprite idleSprite;      // 기본 스프라이트

    public bool isMaking = false;
    private float currentTime = 0f;
    private float targetTime = 0f;
    private int potionIndex = 0;


    private int currentSpriteIndex = 0;
    private float spriteChangeInterval = 0.2f; // 0.2초마다 변경
    private float spriteChangeTimer = 0f;

    private string UniqueID = "";
    // ������ ������ ����
    [System.Serializable]
    public class KettleSaveData
    {
        public bool IsMaking;
        public float CurrentTime;
        public float TargetTime;
        public int PotionIndex;
    }
    // 저장할 데이터 구조

    private PotionData potionData;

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

    private void Update()
    {
        if (isMaking)
        {
            Debug.Log("솥 : 작동중 ");
            // Sprite 반복 출력
            spriteChangeTimer += Time.deltaTime;
            if (spriteChangeTimer >= spriteChangeInterval)
            {
                spriteChangeTimer = 0f;
                currentSpriteIndex = (currentSpriteIndex + 1) % makingSprites.Length;
                if (spriteRenderer != null && makingSprites.Length > 0)
                    spriteRenderer.sprite = makingSprites[currentSpriteIndex];
            }
        }
        else
        {
            Debug.Log("솥 : 휴식중 ");
            currentSpriteIndex = 0;
            spriteChangeTimer = 0f;

            if (spriteRenderer != null)
            {
                if (idleSprite != null)
                    spriteRenderer.sprite = idleSprite; // idle 우선
                else if (makingSprites != null && makingSprites.Length > 0)
                    spriteRenderer.sprite = makingSprites[0]; // idle이 비었을 때만 대체
            }
        }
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
        StartCoroutine(MakePotionCoroutine());
    }

    private IEnumerator MakePotionCoroutine()
    {
        while (currentTime < targetTime)
        {
            yield return new WaitForSeconds(1f);
            currentTime += 1f;
            // 필요시 UI에 진행 상황 표시
            Debug.Log("진행시간" + currentTime);
        }
        CompletePotion();
    }

    private void CompletePotion()
    {
        isMaking = false;
        SaveManager.Instance.nowPlayer.AddPotion(potionIndex);
        Debug.Log("포션 제작 완료!");

        ShowPotionEffect();
    }

    private void ShowPotionEffect()
    {
        GameObject effect = new GameObject("PotionEffect");
        effect.transform.position = transform.position + new Vector3(0, 0.5f, 0);
        effect.transform.localScale = Vector3.one * 2f;

        SpriteRenderer sr = effect.AddComponent<SpriteRenderer>();
        sr.sprite = potionData.Icon;
        sr.sortingOrder = 10;

        effect.transform.DOMoveY(effect.transform.position.y + 1.5f, 1f);
        sr.DOFade(0f, 2f);

        Destroy(effect, 2.2f);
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
            PotionData = potionData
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
        if (spriteRenderer != null && idleSprite != null)
            spriteRenderer.sprite = idleSprite; // 초기화 시 idle 스프라이트로 설정
    }

    public string GetUniqueID()
    {
        return (UniqueID);
    }
}