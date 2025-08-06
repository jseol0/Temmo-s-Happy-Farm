using UnityEngine;

public class Storage : MonoBehaviour
{
    public static Storage Instance;

    public Transform storagePoint;  // 창고 위치 (여기다가 위치만 할당해주면 돼요)

    private void Awake()
    {
        Instance = this;
    }

    public Vector2 GetNearestStorage(Vector2 fromPosition)
    {
        // 현재는 하나만 있으니 그냥 위치 리턴
        return storagePoint.position;
    }

    public void StoreItem()
    {
        Debug.Log("[Storage] 아이템 저장 완료!");
    }
}
