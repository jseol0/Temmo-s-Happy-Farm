using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuildingObject : MonoBehaviour
{
    public GameObject buildingObject;
    public TextMeshProUGUI itemName;
    public TextMeshProUGUI itemPoint;
    public Sprite itemImage;

    public void SetData(int i)
    {
        //ObjectManager.Instantiate. 인덱스를 받아서 프리팹을 받기
        //itemImage = buildingObject.GetComponent<SpriteRenderer>().sprite;
        //itemName.text = buildingObject.name;
    }

    public void OnClick()
    {
        //ObjectManager에서 건물생성 메서드 실행;
    }
}
