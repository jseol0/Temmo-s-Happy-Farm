using UnityEngine;

[CreateAssetMenu(menuName = "Building/BuildingData")]
public class BuildingData : ScriptableObject
{
    public string Name;
    public string Tooltip;
    public float Cost;
    public float BuildTime;
    public GameObject Prefab;
    public GameObject PreviewPrefab;
}
