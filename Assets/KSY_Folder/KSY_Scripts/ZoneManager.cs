using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class ZoneManager : MonoBehaviour
{
    public static ZoneManager Instance;

    [Serializable]
    public class ZoneEntry
    {
        public int regionId;     // 유니크 ID (0 금지 권장)
        public RevealZone zone;  // 덮개 제어
    }

    [Header("Zone Map")]
    public Tilemap baseTilemap;
    public List<ZoneEntry> zones = new List<ZoneEntry>();

    private readonly Dictionary<int, ZoneEntry> map = new Dictionary<int, ZoneEntry>();

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        BuildMap();
    }

    void BuildMap()
    {
        map.Clear();
        var seen = new HashSet<int>();
        foreach (var z in zones)
        {
            if (z == null || z.zone == null) continue;
            if (z.regionId == 0)
                Debug.LogError("[ZoneManager] regionId=0 금지", z.zone);
            if (seen.Contains(z.regionId))
            {
                Debug.LogError($"[ZoneManager] 중복 regionId: {z.regionId}", z.zone);
                continue;
            }
            seen.Add(z.regionId);
            map[z.regionId] = z;
        }
    }

    public void ResetAllZonesAndApply(IReadOnlyCollection<int> unlocked)
    {
        // 전부 숨기기
        foreach (var kv in map) kv.Value.zone?.Hide();

        // 해금 목록만 드러내기
        if (unlocked == null) return;
        foreach (var id in unlocked)
        {
            if (map.TryGetValue(id, out var e) && e.zone != null)
                e.zone.Reveal();
        }
    }

    public bool IsUnlocked(int regionId)
    {
        return SaveManager.Instance != null && SaveManager.Instance.IsRegionUnlocked(regionId);
    }

    public bool TryUnlock(int regionId, Action onComplete = null)
    {
        if (regionId == 0) { Debug.LogError("[ZoneManager] regionId=0 금지"); return false; }
        if (SaveManager.Instance == null) { Debug.LogError("[ZoneManager] SaveManager 없음"); return false; }

        // 이미 해금?
        if (SaveManager.Instance.IsRegionUnlocked(regionId)) { onComplete?.Invoke(); return false; }

        // 존재 여부 확인
        if (!map.TryGetValue(regionId, out var entry) || entry.zone == null)
        {
            Debug.LogWarning($"[ZoneManager] Zone not found: {regionId}");
            return false;
        }

        // 화면 반영
        entry.zone.Reveal();

        // 저장원장에 기록 (regionId만 전달)
        SaveManager.Instance.TryUnlockRegion(regionId);

        onComplete?.Invoke();
        return true;
    }

    public bool HasTile(Vector3Int v3int)
    {
        if (baseTilemap != null && baseTilemap.HasTile(v3int))
        {
            return true;
        }

        foreach (var zone in zones)
        {
            if (zone.zone.HasTile(v3int))
                return true;
        }
        return false;
    }

}
