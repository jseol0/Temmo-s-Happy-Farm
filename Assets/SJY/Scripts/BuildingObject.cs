using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuildingObject : MonoBehaviour
{
    public GameObject buildingObject;
    public TextMeshProUGUI itemName;
    public TextMeshProUGUI itemPoint;
    public Sprite itemImage;

    private void Start()
    {

    }
    public void SetData()
    {
        itemImage = buildingObject.GetComponent<SpriteRenderer>().sprite;
        itemName.text = buildingObject.name;
    }
}
