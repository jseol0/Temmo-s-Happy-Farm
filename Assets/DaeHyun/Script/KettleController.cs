using UnityEngine;
using System.Collections;
<<<<<<< Updated upstream
=======
using System;
using DG.Tweening;
>>>>>>> Stashed changes


public class KettleController : MonoBehaviour, ISaveable
{

    public static KettleController Instance { get; private set; }

    [SerializeField] private SpriteRenderer spriteRenderer;
    [SerializeField] private Sprite[] makingSprites; // ¹İº¹ÇÒ 4°³ ½ºÇÁ¶óÀÌÆ®
    [SerializeField] private Sprite idleSprite;      // ±âº» ½ºÇÁ¶óÀÌÆ®

    public bool isMaking = false;
    private float currentTime = 0f;
    private float targetTime = 0f;
    private int potionIndex = 0;


    private int currentSpriteIndex = 0;
    private float spriteChangeInterval = 0.2f; // 0.2ÃÊ¸¶´Ù º¯°æ
    private float spriteChangeTimer = 0f;

    private string UniqueID = "";
<<<<<<< Updated upstream
    // ÀúÀåÇÒ µ¥ÀÌÅÍ ±¸Á¶
    [System.Serializable]
    public class KettleSaveData
    {
        public bool IsMaking;
        public float CurrentTime;
        public float TargetTime;
        public int PotionIndex;
    }
=======
    // ì €ì¥í•  ë°ì´í„° êµ¬ì¡°

    private PotionData potionData;
>>>>>>> Stashed changes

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
            Debug.Log("¼Ü : ÀÛµ¿Áß ");
            // Sprite ¹İº¹ Ãâ·Â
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
            Debug.Log("¼Ü : ÈŞ½ÄÁß ");
            currentSpriteIndex = 0;
            spriteChangeTimer = 0f;

            if (spriteRenderer != null)
            {
                if (idleSprite != null)
                    spriteRenderer.sprite = idleSprite; // idle ¿ì¼±
                else if (makingSprites != null && makingSprites.Length > 0)
                    spriteRenderer.sprite = makingSprites[0]; // idleÀÌ ºñ¾úÀ» ¶§¸¸ ´ëÃ¼
            }
        }
    }

    // Á¦ÀÛ ½ÃÀÛ
    public void StartMakePotion(PotionData potionData)
    {
        Debug.Log("¼Ü : Æ÷¼Ç Á¦ÀÛ ½ÃÀÛ " + potionData.name);

<<<<<<< Updated upstream
        if (isMaking) return; // ÀÌ¹Ì Á¦ÀÛ ÁßÀÌ¸é ¹«½Ã
=======
        if (isMaking) return; // ì´ë¯¸ ì œì‘ ì¤‘ì´ë©´ ë¬´ì‹œ
        this.potionData = potionData;
>>>>>>> Stashed changes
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
            // ÇÊ¿ä½Ã UI¿¡ ÁøÇà »óÈ² Ç¥½Ã
        }
        CompletePotion();
    }

    private void CompletePotion()
    {
        isMaking = false;
        SaveManager.Instance.nowPlayer.AddPotion(potionIndex);
<<<<<<< Updated upstream
        Debug.Log("Æ÷¼Ç Á¦ÀÛ ¿Ï·á!");
=======
        Debug.Log("í¬ì…˜ ì œì‘ ì™„ë£Œ!");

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
>>>>>>> Stashed changes
    }

    // ISaveable ±¸Çö
    public object CaptureState()
    {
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
        isMaking = data.IsMaking;
        currentTime = data.CurrentTime;
        targetTime = data.TargetTime;
        potionIndex = data.PotionIndex;
        potionData = data.PotionData;

        // º¹¿ø ½Ã Á¦ÀÛ ÁßÀÌ¾ú´Ù¸é ÄÚ·çÆ¾ Àç½ÃÀÛ
        if (isMaking)
        {
            StopAllCoroutines();
            StartCoroutine(MakePotionCoroutine());
        }
    }

    public void ResetState()
    {
        StopAllCoroutines();

        Debug.Log("ì†¥ ìƒíƒœ ì´ˆê¸°í™”");
        isMaking = false;
        currentTime = 0f;
        targetTime = 0f;
        potionIndex = 0;
        potionData = null;
        if (spriteRenderer != null && idleSprite != null)
            spriteRenderer.sprite = idleSprite; // ì´ˆê¸°í™” ì‹œ idle ìŠ¤í”„ë¼ì´íŠ¸ë¡œ ì„¤ì •
    }

    public string GetUniqueID()
    {
        return (UniqueID);
    }
}