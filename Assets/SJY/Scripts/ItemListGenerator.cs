using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ItemListGenerator : MonoBehaviour
{
    public Transform contentParent;
    public GameObject itemButtonPrefab;
    public GameObject buildingObectPrefab;
    public List<BaseData> itemDataList;

    public Image mouseFollowImage;

    private bool isPopulated = false;

    void Start()
    {
        if (!isPopulated)
        {
            Populate();
            isPopulated = true;
        }
    }

    public void Populate()
    {
        foreach (var itemData in itemDataList)
        {
            GameObject go = Instantiate(itemButtonPrefab, contentParent);

            ItemButton btn = go.GetComponent<ItemButton>();
            btn.followImage = mouseFollowImage;
            btn.SetData(itemData);
        }

        /*
        if (buildingObectPrefab != null && ObjectManager.Instance.prefablist 가 있으면)
        {
            for (int i = 0; i < ObjectManager.prefablist.Count; i++)
            {
                GameObject go = Instantiate(buildingObectPrefab, contentParent);
                go.GetComponent<BuildingObject>().SetData(i);
            }
        }
        */
    }
}
