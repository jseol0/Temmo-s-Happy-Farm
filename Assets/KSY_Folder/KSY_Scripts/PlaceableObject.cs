using System.Xml;
using UnityEngine;

public class PlaceableObjectSaveData
{

}

public class PlaceableObject : MonoBehaviour, ISaveable, IDynamicSpawned
{
    private bool isDragging = false;
    private Vector3 offset;
    private float zDepth = 5f;

    private string UniqueID = "";
    [SerializeField]
    private string prefabName;

    public void EnableDragging()
    {
        isDragging = true;
    }

    public void DisableDragging()
    {
        isDragging = false;
    }

    void Update()
    {
        if (isDragging)
        {
            Vector3 pos = GetMouseWorldPosition() + offset;
            float gridSize = 1f;
            float x = Mathf.Round(pos.x / gridSize) * gridSize;
            float y = Mathf.Round(pos.y / gridSize) * gridSize;

            transform.position = new Vector3(x, y, transform.position.z);
        }
    }

    void OnMouseDown()
    {
        offset = transform.position - GetMouseWorldPosition();
    }

    Vector3 GetMouseWorldPosition()
    {
        Vector3 screenPos = Input.mousePosition;
        screenPos.z = zDepth;
        return Camera.main.ScreenToWorldPoint(screenPos);
    }

    public string GetUniqueID()
    {
        return UniqueID;
    }

    public object CaptureState()
    {
        PlaceableObjectSaveData tmp = new PlaceableObjectSaveData();
        return tmp;
    }

    public void RestoreState(object state)
    {
    }

    public string GetPrefabName()
    {
        return prefabName;
    }

    public void SetUniqueID(string id)
    {
        UniqueID = id;
    }
}
