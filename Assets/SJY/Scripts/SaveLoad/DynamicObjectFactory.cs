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
        Debug.Log("1");
        var prefab = Resources.Load<GameObject>($"Prefabs/Buildings/{prefabName}");

        Debug.Log("2");

        GameObject obj;
        if (prefab.GetComponent<IPoolable>() != null)
        {
            // 풀매니저에서 Get
            obj = PoolManager.Instance.Get(prefab);
            obj.transform.position = position;
        }
        else
        {
            obj = Instantiate(prefab, position, Quaternion.identity);
        }

        Debug.Log("3");
        var dyn = obj.GetComponent<IDynamicSpawned>();
        if (dyn != null)
        {
            dyn.SetUniqueID(Guid.NewGuid().ToString()); // 또는 다른 방식
        }

        return obj;
    }
}