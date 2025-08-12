using System;
using UnityEngine;

public class DynamicObjectFactory : MonoBehaviour
{
    public static DynamicObjectFactory Instance;

    private void Awake()
    {
        Instance = this;
    }

    public GameObject Create(string prefabName, Vector3 position)
    {
        var prefab = Resources.Load<GameObject>($"Prefabs/Buildings/{prefabName}");

        var obj = Instantiate(prefab, position, Quaternion.identity);

        var dyn = obj.GetComponent<IDynamicSpawned>();
        if (dyn != null)
        {
            dyn.SetUniqueID(Guid.NewGuid().ToString()); // 또는 다른 방식
        }

        return obj;
    }
}