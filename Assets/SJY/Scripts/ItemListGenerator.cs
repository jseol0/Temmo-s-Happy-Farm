using System.Collections.Generic;
using UnityEngine;

public class ItemListGenerator : MonoBehaviour
{
    public Transform contentParent;
    public GameObject itemButtonPrefab;
    public List<ItemDataParent> itemDataList;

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
            go.GetComponent<ItemButton>().SetData(itemData);
        }
    }
}
