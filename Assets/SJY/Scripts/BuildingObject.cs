using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class BuildingObject : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler/*, IPointerClickHandler*/
{
    public GameObject buildingObject;
    public TextMeshProUGUI itemName;
    public TextMeshProUGUI itemPoint;
    public Image itemImage;
    private int index;

    public GameObject mouseOnImage;
    public GameObject lockImage;



    public void SetData(int i)
    {
        index = i;
        //ObjectManager.Instantiate. 인덱스를 받아서 프리팹을 받기
        GameObject bo = ObjectManager.Instance.GetPrefabByIndex(i);
        itemImage.sprite = bo.GetComponent<SpriteRenderer>().sprite;
        itemName.text = bo.name;
    }

    public void OnPointerClick(/*PointerEventData eventData*/)
    {
        //ObjectManager에서 건물생성 메서드 실행;
        if (ObjectManager.Instance != null)
        {
            Debug.Log("BuildingObject OnClick: " + index);
            ObjectManager.Instance.StartConstruction(index);
        }
        else
        {
            Debug.LogWarning("ObjectManager Instance is null.");
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (mouseOnImage != null || !lockImage.activeSelf)
            mouseOnImage.SetActive(true);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (mouseOnImage != null)
            mouseOnImage.SetActive(false);
    }
}
