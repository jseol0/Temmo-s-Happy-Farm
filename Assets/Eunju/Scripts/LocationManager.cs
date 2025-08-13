using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class LocationManager : MonoBehaviour
{
    public static LocationManager Instance;
    private List<Transform> wellLocations = new List<Transform>();
    private List<Transform> storageLocations = new List<Transform>();

    [Header("초기 배치 건물 (수동 할당)")]
    public Transform StartingWell;
    public Transform StartingStorage;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }

        if (StartingWell != null) AddWell(StartingWell);

        if (StartingStorage != null) AddStorage(StartingStorage);
    }

    public void AddWell(Transform well)
    {
        if (!wellLocations.Contains(well))
        {
            wellLocations.Add(well);
            Debug.Log($"[LocationManager] 우물 추가됨: {well.name}");
        }
    }

    public void RemoveWell(Transform well)
    {
        wellLocations.Remove(well);
        Debug.Log($"[LocationManager] 우물 제거됨: {well.name}");
    }

    public void AddStorage(Transform storage)
    {
        if (!storageLocations.Contains(storage))
        {
            storageLocations.Add(storage);
            Debug.Log($"[LocationManager] 저장소 추가됨: {storage.name}");
        }
    }

    public void RemoveStorage(Transform storage)
    {
        storageLocations.Remove(storage);
        Debug.Log($"[LocationManager] 저장소 제거됨: {storage.name}");
    }

    public Transform GetClosestWell(Vector3 currentPosition)
    {
        if (wellLocations.Count == 0) return null;
        return wellLocations.OrderBy(well => Vector3.Distance(currentPosition, well.position)).FirstOrDefault();
    }

    public Transform GetClosestStorage(Vector3 currentPosition)
    {
        if (storageLocations.Count == 0) return null;
        return storageLocations.OrderBy(storage => Vector3.Distance(currentPosition, storage.position)).FirstOrDefault();
    }
}