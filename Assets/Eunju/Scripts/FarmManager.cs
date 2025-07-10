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

    public Dictionary<Vector3Int, TileState> tileStates = new();
    public List<Tree> treesWithFruit = new();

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
        // 마우스로 클릭하면 Hoe 작업
        if (Input.GetMouseButtonDown(0))
        {
            Vector3 worldPos = Camera.main.ScreenToWorldPoint(Input.mousePosition);
            Vector3Int cellPos = tilemap.WorldToCell(worldPos);

            Debug.Log($"[FarmManager] 마우스로 클릭한 위치: {cellPos}");

            character.EnqueueTask(new Task(TaskType.Hoe, tilemap.GetCellCenterWorld(cellPos)));
        }

        // 자동 작업 처리
        if (character.taskQueue.Count == 0)
        {
            // Dry → Water
            if (FindClosestDryTile(character.transform.position, out Vector3Int dryTilePos))
            {
                Debug.Log($"[FarmManager] 가장 가까운 Dry 타일 → {dryTilePos}");
                character.EnqueueTask(new Task(TaskType.Water, tilemap.GetCellCenterWorld(dryTilePos)));
            }
            // 열매 달린 나무 → Chop
            else if (treesWithFruit.Count > 0)
            {
                Tree tree = treesWithFruit[0];
                treesWithFruit.RemoveAt(0);

                Debug.Log($"[FarmManager] 열매 수확 작업 추가: {tree.name}");
                character.EnqueueTask(new Task(TaskType.Chop, tree.transform.position));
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

            StartCoroutine(BackToDryAfterDelay(cellPos, 20f));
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

    /// <summary>
    /// 현재 위치 기준으로 가장 가까운 Dry 타일을 찾는다.
    /// </summary>
    public bool FindClosestDryTile(Vector3 worldPosition, out Vector3Int closestPos)
    {
        float closestDistance = float.MaxValue;
        closestPos = default;
        bool found = false;

        foreach (var kvp in tileStates)
        {
            if (kvp.Value == TileState.Dry)
            {
                Vector3 tileWorldPos = tilemap.GetCellCenterWorld(kvp.Key);
                float distance = Vector3.Distance(worldPosition, tileWorldPos);

                if (distance < closestDistance)
                {
                    closestDistance = distance;
                    closestPos = kvp.Key;
                    found = true;
                }
            }
        }

        return found;
    }

    /// <summary>
    /// 열매 달린 나무를 등록
    /// </summary>
    public void RegisterTreeWithFruit(Tree tree)
    {
        if (!treesWithFruit.Contains(tree))
        {
            treesWithFruit.Add(tree);
            Debug.Log($"[FarmManager] 열매 달린 나무 등록: {tree.name}");
        }
    }
}
