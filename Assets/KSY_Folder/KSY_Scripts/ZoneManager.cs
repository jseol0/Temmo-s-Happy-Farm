using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class ZoneManager : MonoBehaviour
{
    public static ZoneManager Instance;

    [Serializable]
    public class ZoneEntry
    {
        public int regionId;    // 고유 ID
        public RevealZone zone; // 씬 반영 컨트롤러
    }

    [Header("Zone Map")]
    public List<ZoneEntry> zones = new List<ZoneEntry>();

    readonly HashSet<int> unlocked = new HashSet<int>();
    readonly Dictionary<int, ZoneEntry> map = new Dictionary<int, ZoneEntry>();

    public event Action<int> OnRegionUnlocked;
    public event Action OnAllCleared;

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        BuildMap();
        HideAllZones();
    }

    void BuildMap()
    {
        map.Clear();
        var seen = new HashSet<int>();
        foreach (var z in zones)
        {
            if (z == null || z.zone == null)
            {
                Debug.LogWarning("[ZoneManager] ZoneEntry가 비어있습니다.", this);
                continue;
            }
            if (z.regionId == 0)
                Debug.LogError("[ZoneManager] regionId가 0입니다.", z.zone);

            if (!seen.Add(z.regionId))
            {
                Debug.LogError($"[ZoneManager] 중복 regionId: {z.regionId}", z.zone);
                continue;
            }
            map[z.regionId] = z;
        }
    }

    void HideAllZones()
    {
        foreach (var kv in map)
            kv.Value.zone?.Hide();
    }

    void RevealIfExists(int id)
    {
        if (map.TryGetValue(id, out var e) && e.zone != null)
            e.zone.Reveal();
    }

    // ---- 공개 API ----

    public bool IsUnlocked(int id) => unlocked.Contains(id);

    public bool Unlock(int id)
    {
        if (id == 0) { Debug.LogError("regionId 0 금지"); return false; }
        if (unlocked.Contains(id)) return false;
        if (!map.ContainsKey(id))
        {
            Debug.LogWarning($"[ZoneManager] Zone not found: {id}");
            return false;
        }

        unlocked.Add(id);
        RevealIfExists(id);
        OnRegionUnlocked?.Invoke(id);
        return true;
    }
    
    public bool TryUnlock(int id, System.Action onComplete = null)
    {
        var ok = Unlock(id);
        if (ok) onComplete?.Invoke();
        return ok;
    }

    public bool Lock(int id, bool hideInScene = true)
    {
        if (!unlocked.Remove(id)) return false;
        if (hideInScene && map.TryGetValue(id, out var e) && e.zone != null)
            e.zone.Hide();
        return true;
    }

    public void ResetAll(bool hideZonesInScene = true)
    {
        unlocked.Clear();
        if (hideZonesInScene) HideAllZones();
        OnAllCleared?.Invoke();
    }

    public IReadOnlyCollection<int> ExportUnlocked()
        => unlocked.ToArray();

    public void ApplyUnlocked(IEnumerable<int> ids, bool reveal = true)
    {
        unlocked.Clear();
        foreach (var id in ids)
            unlocked.Add(id);

        if (reveal)
        {
            HideAllZones();
            foreach (var id in unlocked) RevealIfExists(id);
        }
    }
}
