using System;
using System.Collections.Generic;
using UnityEngine;

public class ZoneManager : MonoBehaviour
{
    public static ZoneManager Instance;

    [Serializable]
    public class ZoneEntry
    {
        public int regionId;     // 고유 ID (반드시 유니크, 0 금지 권장)
        public RevealZone zone;  // 영역 컨트롤러
    }

    [Header("Zone Map")]
    public List<ZoneEntry> zones = new List<ZoneEntry>();

    const string PPKey = "UnlockedRegions";
    HashSet<int> unlocked = new HashSet<int>();          // ← int로 통일
    Dictionary<int, ZoneEntry> map = new Dictionary<int, ZoneEntry>(); // ← int 키로 통일

    void Awake()
    {
        if (Instance == null) Instance = this;
        else { Destroy(gameObject); return; }

        BuildMap();
        HideAllZones();
    }

    void Start()
    {
        // 1) 전부 숨김
        

        // 2) 저장값 적용
        Load();
        ApplyUnlockedOnLoad();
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
            {
                Debug.LogError("[ZoneManager] regionId가 0입니다. 반드시 고유한 양수로 지정하세요.", z.zone);
            }
            if (seen.Contains(z.regionId))
            {
                Debug.LogError($"[ZoneManager] 중복 regionId: {z.regionId}", z.zone);
                continue;
            }
            seen.Add(z.regionId);
            map[z.regionId] = z;
        }
    }

    void HideAllZones()
    {
        foreach (var kv in map)
        {
            kv.Value.zone?.Hide();
        }
    }

    public bool IsUnlocked(int regionId) => unlocked.Contains(regionId);

    public bool TryUnlock(int regionId, Action onComplete = null)
    {
        if (regionId == 0)
        {
            Debug.LogError("[ZoneManager] regionId가 0입니다. 유효한 ID를 지정하세요.");
            return false;
        }

        if (unlocked.Contains(regionId)) { onComplete?.Invoke(); return false; }

        if (!map.TryGetValue(regionId, out var entry) || entry.zone == null)
        {
            Debug.LogWarning($"[ZoneManager] Zone not found: {regionId}");
            return false;
        }

        entry.zone.Reveal();                 // 즉시 드러내기
        unlocked.Add(regionId);              // 저장
        Save();
        onComplete?.Invoke();
        return true;
    }

    void ApplyUnlockedOnLoad()
    {
        Debug.Log("[ZoneManager] Loaded unlocked: " + string.Join(",", unlocked));
        foreach (var id in unlocked)
        {
            if (map.TryGetValue(id, out var entry) && entry.zone != null)
                entry.zone.Reveal();
        }
    }

    void Save()
    {
        // int CSV 저장
        string data = string.Join(",", unlocked);
        PlayerPrefs.SetString(PPKey, data);
        PlayerPrefs.Save();
    }

    void Load()
    {
        unlocked.Clear();
        string data = PlayerPrefs.GetString(PPKey, "");
        if (string.IsNullOrEmpty(data)) return;
        foreach (var s in data.Split(','))
        {
            if (int.TryParse(s, out var id))
                unlocked.Add(id);
        }
    }

#if UNITY_EDITOR
    [ContextMenu("DEBUG: Clear Unlocked Regions")]
    void _DebugClear()
    {
        PlayerPrefs.DeleteKey(PPKey);
        PlayerPrefs.Save();
        Debug.Log("[ZoneManager] Cleared saved unlocked regions.");
    }
#endif
}
