using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Tilemaps;

/// 타일 상태 관리 (물 주기, 밭 초기화 등) 및 나무 관리 기능
public class FarmManager : MonoBehaviour
{
    public static FarmManager Instance;

    public Tilemap tilemap;
    public TileBase wetTile;
    public TileBase dryTile;

    public Dictionary<Vector3Int, TileState> tileStates = new(); // 위치별 물 상태
    private List<Tree> treesWithFruit = new(); // 열매 맺은 나무들

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        InitFarm();
    }

    /// 타일 초기화 (모든 타일 Dry로 시작)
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

    /// 특정 타일을 Wet 상태로 변경하고 일정 시간 후 다시 Dry 처리
    public void SetTileWet(Vector3 worldPos)
    {
        Vector3Int cellPos = tilemap.WorldToCell(worldPos);
        if (tileStates.ContainsKey(cellPos) && tileStates[cellPos] != TileState.Wet)
        {
            tileStates[cellPos] = TileState.Wet;
            tilemap.SetTile(cellPos, wetTile);
            StartCoroutine(BackToDryAfterDelay(cellPos, 15f));
            //Debug.Log($"[SetTileWet] {cellPos} → Dry → Wet");
        }
        else
        {
            //Debug.Log($"[SetTileWet] {cellPos} 이미 Wet 상태");
        }
    }

    IEnumerator BackToDryAfterDelay(Vector3Int cellPos, float delay)
    {
        yield return new WaitForSeconds(delay);

        if (tileStates.ContainsKey(cellPos))
        {
            tileStates[cellPos] = TileState.Dry;
            tilemap.SetTile(cellPos, dryTile);
        }
    }

    public List<Vector3Int> GetDryTiles()
    {
        return tileStates.Where(kvp => kvp.Value == TileState.Dry).Select(kvp => kvp.Key).ToList();
    }

    public bool IsWet(Vector3Int cellPos)
    {
        return tileStates.ContainsKey(cellPos) && tileStates[cellPos] == TileState.Wet;
    }

    public void RegisterTreeWithFruit(Tree tree)
    {
        if (!treesWithFruit.Contains(tree)) treesWithFruit.Add(tree);
    }

    public void UnregisterTree(Tree tree)
    {
        if (treesWithFruit.Contains(tree)) treesWithFruit.Remove(tree);
    }

    public List<Tree> GetTreesWithFruit() => treesWithFruit.ToList();
}

public enum TileState { Wet, Dry }
