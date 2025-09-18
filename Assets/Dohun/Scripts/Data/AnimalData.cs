using UnityEngine;

public enum AnimalType { Chicken, Cow }
[CreateAssetMenu(menuName = "Data/AnimalData")]
public class AnimalData : BaseData, IDataWithKey<AnimalType>
{
    [Header("동물 데이터")]
    public AnimalType Type;
    public float SpawnTime; // 생산물 생산 시간
    public float GrowTime; // 새끼에서 성체가 될때까지 걸리는 시간
    public float MoveRange;
    public float MoveSpeed;
    public float MovePeriod;
    public AnimalItemData DroppedItemData; // 생산하는 아이템 데이터
    public GameObject Prefab;
    public IncrementalPriceData IncrementalPriceData;


    public AnimalType GetKey()
    {
        return Type;
    }

#if UNITY_EDITOR
    private void OnValidate()
    {
        //if (DataType != DataType.AnimalData)
        //{
        //    DataType = DataType.AnimalData;
        //    UnityEditor.EditorUtility.SetDirty(this);
        //}
    }
#endif

}
