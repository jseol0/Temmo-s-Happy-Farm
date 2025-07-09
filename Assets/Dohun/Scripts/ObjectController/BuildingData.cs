using UnityEngine;

public enum BuildingType
{
    Farm,
    Well,
}

[CreateAssetMenu(menuName = "Building/BuildingData")]
public class BuildingData : ScriptableObject
{
    public int index;
    public BuildingType type;
    public string Name;
    public string Tooltip;
    public Vector2 Size;
    public float Cost;
    public float BuildTime;
    public GameObject Prefab;
}
