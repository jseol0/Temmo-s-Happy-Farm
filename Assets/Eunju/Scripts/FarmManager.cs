using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public enum TileState { Wet, Dry }

public class FarmManager : MonoBehaviour
{
    public static FarmManager Instance;

    public Tilemap tilemap;
    public TileBase wetTile;
    public TileBase dryTile;
    public CharacterController character;

    Dictionary<Vector3Int, TileState> tileStates = new();

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        InitFarm();
        Debug.Log($"[FarmManager] InitFarm 완료: 타일 수 = {tileStates.Count}");
    }

    void Update()
    {
        if (character.taskQueue.Count == 0)
        {
            if (TryFindDryTile(out Vector3Int dryTilePos))
            {
                Debug.Log($"[FarmManager] Dry 타일 발견 → 작업 추가 {dryTilePos}");
                character.EnqueueTask(new Task(TaskType.Water, tilemap.GetCellCenterWorld(dryTilePos)));
            }
        }
    }

    void InitFarm()
    {
        BoundsInt bounds = tilemap.cellBounds;

        for (int x = bounds.xMin; x < bounds.xMax; x++)
        {
            for (int y = bounds.yMin; y < bounds.yMax; y++)
            {
                Vector3Int pos = new(x, y, 0);
                if (tilemap.HasTile(pos))
                {
                    tileStates[pos] = TileState.Dry;
                    tilemap.SetTile(pos, dryTile);
                }
            }
        }
    }

    public void SetTileWet(Vector3 worldPos)
    {
        Vector3Int cellPos = tilemap.WorldToCell(worldPos);

        if (tileStates.ContainsKey(cellPos))
        {
            tileStates[cellPos] = TileState.Wet;
            tilemap.SetTile(cellPos, wetTile);

            Debug.Log($"[FarmManager] {cellPos}에 물을 주었습니다!");

            StartCoroutine(BackToDryAfterDelay(cellPos, 8f));
        }
    }

    IEnumerator BackToDryAfterDelay(Vector3Int cellPos, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (tileStates.ContainsKey(cellPos))
        {
            tileStates[cellPos] = TileState.Dry;
            tilemap.SetTile(cellPos, dryTile);
            Debug.Log($"[FarmManager] {cellPos}가 다시 Dry 상태가 되었습니다.");
        }
    }

    public bool TryFindDryTile(out Vector3Int dryTilePos)
    {
        foreach (var kvp in tileStates)
        {
            if (kvp.Value == TileState.Dry)
            {
                dryTilePos = kvp.Key;
                return true;
            }
        }

        dryTilePos = default;
        return false;
    }
}
