using UnityEngine;
using System.Collections;


public class KettleController : MonoBehaviour, ISaveable
{
    public bool isMaking = false;
    private float currentTime = 0f;
    private float targetTime = 0f;
    private int potionIndex = 0;

    private string UniqueID = "";
    // 저장할 데이터 구조
    [System.Serializable]
    public class KettleSaveData
    {
        public bool IsMaking;
        public float CurrentTime;
        public float TargetTime;
        public int PotionIndex;
    }

    // 제작 시작
    public void StartMakePotion(PotionData potionData)
    {
        if (isMaking) return; // 이미 제작 중이면 무시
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
        }
        CompletePotion();
    }

    private void CompletePotion()
    {
        isMaking = false;
        SaveManager.Instance.nowPlayer.AddPotion(potionIndex);
        Debug.Log("포션 제작 완료!");
    }

    // ISaveable 구현
    public object CaptureState()
    {
        return new KettleSaveData
        {
            IsMaking = isMaking,
            CurrentTime = currentTime,
            TargetTime = targetTime,
            PotionIndex = potionIndex
        };
    }

    public void RestoreState(object state)
    {
        var data = (KettleSaveData)state;
        isMaking = data.IsMaking;
        currentTime = data.CurrentTime;
        targetTime = data.TargetTime;
        potionIndex = data.PotionIndex;

        // 복원 시 제작 중이었다면 코루틴 재시작
        if (isMaking)
        {
            StopAllCoroutines();
            StartCoroutine(MakePotionCoroutine());
        }
    }

    public string GetUniqueID()
    {
        return(UniqueID);
    }
}