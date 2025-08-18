using UnityEngine;

public class SignpostZone : MonoBehaviour
{
    public int regionId;        // 해금할 지역 ID
    public int cost;            // 해금 비용
    public bool useCameraCut = true;

    public void Interact()
    {
        int currentGold = SaveManager.Instance.nowPlayer.gold;

        if (currentGold >= cost)
        {
            // 골드 차감
            SaveManager.Instance.nowPlayer.gold -= cost;

            // 지역 해금
            ZoneManager.Instance.TryUnlock(regionId, () =>
            {
                Debug.Log("지역 해금 완료!");
                SFXManager.Instance?.PlayClick();
            });
        }
        else
        {
            Debug.Log("골드가 부족합니다.");
        }
    }
}
