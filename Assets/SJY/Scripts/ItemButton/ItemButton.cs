using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler, IPointerClickHandler
{
    [Header("공용")]
    public Image itemImage;
    public GameObject mouseOnImage;
    public GameObject lockImage;
    //public TextMeshProUGUI cost;
    public TextMeshProUGUI itemName;


    protected BaseData baseData;

    public GameObject toolTip;

    public bool isLocked = false;

    [Header("마우스 따라다니는 이미지")]
    public bool isFollowing = false;
    [SerializeField]
    private Vector2 followOffset = new Vector2(50, -50);
    public Image followImage;

    protected float[] oldCost = new float[3];

    void Update()
    {
        if (isFollowing)
        {
            Vector2 mousePos = Input.mousePosition;
            Vector2 newPos = mousePos + followOffset;
            followImage.rectTransform.position = newPos;
        }
    }

    public virtual void SetData(BaseData data)
    {
        baseData = data;

        itemImage.sprite = baseData.Icon;
        //cost.text = baseData.Cost.ToString();
        itemName.text = baseData.NameString;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (mouseOnImage != null && !lockImage.activeSelf)
            mouseOnImage.SetActive(true);

        //if (toolTip != null)
        //{
        //    toolTip.GetComponent<ToolTip>().ShowToolTip();
        //}
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        if (mouseOnImage != null)
            mouseOnImage.SetActive(false);

        //if (toolTip != null)
        //{
        //    toolTip.GetComponent<ToolTip>().HideToolTip();
        //}
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (isLocked && lockImage.activeSelf)
            return;

        if (!isLocked && lockImage.activeSelf)
        {
            lockImage.SetActive(false);

            return;
        }

        switch (baseData.DataType)
        {
            case DataType.BuildingData:
                if (CanPurchase(baseData))
                {
                    //Purchase(); 실제 건물 건설하면 구입하는걸로 변경
                    var buildingData = baseData as BuildingData;
                    BuildManager.Instance.SetPreview(buildingData.type);
                }
                break;
            case DataType.FruitData:
                if (CanPurchase(baseData))
                {
                    //Purchase(); 실제 건물 건설하면 구입하는걸로 변경
                    var fruitData = baseData as FruitData;
                    BuildManager.Instance.SetPreview(fruitData.type);
                }
                break;
            case DataType.CropData:
                if (GameManager.Instance.isCropMode == false)
                {
                    GameManager.Instance.SetCropMode(baseData as CropData);
                    EventManager.AddListener<EndCropModeEvent>(StopFollowing);

                    isFollowing = true;

                    followImage.sprite = baseData.Icon;
                    followImage.gameObject.SetActive(true);
                }
                break;
            case DataType.AnimalData:
                if (CanPurchase(baseData))
                    if (TryBuyAnimal())
                        Purchase();
                break;
        }
    }

    public void StopFollowing(EndCropModeEvent _)
    {
        if (followImage == null) return;

        Debug.Log("StopFollowing called");
        isFollowing = false;
        followImage.gameObject.SetActive(false);
        EventManager.RemoveListener<EndCropModeEvent>(StopFollowing);
    }

    private bool CanPurchase(BaseData data)
    {
        var player = SaveManager.Instance.nowPlayer;

        if (data.Cost[0] > 0 && player.gold < data.Cost[0])
            return false;
        if (data.Cost[1] > 0 && player.cropPoint < data.Cost[1])
            return false;
        if (data.Cost[2] > 0 && player.treePoint < data.Cost[2])
            return false;

        return true;
    }

    protected virtual void Purchase()
    {
        for (int i = 0; i < baseData.Cost.Length; i++)
        {
            int costValue = (int)baseData.Cost[i];
            if (costValue > 0)
            {
                if (i == 0) // 골드
                    GameManager.Instance.SpendGold(costValue);
                else if (i == 1) // 작물 포인트
                    GameManager.Instance.SpendCropPoint(costValue);
                else if (i == 2) // 나무 포인트
                    GameManager.Instance.SpendTreePoint(costValue);
            }
        }
    }


    private bool TryBuyAnimal()
    {
        return BuildManager.Instance.TryAddAnimal(baseData);
    }

}
