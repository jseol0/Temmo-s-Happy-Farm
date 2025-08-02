using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections;

public class RevealZone : MonoBehaviour
{
    public Tilemap overlayTilemap;       // 덮개 타일맵
    public Vector2Int startCell;         // 시작 위치 
    public Vector2Int size;              // 영역 크기 
    public CameraController cameraController; // 카메라 연결
    public float cameraOffsetZ = -10f;

    public void UnlockZoneWithCamera()
    {
        Vector3Int centerCell = new Vector3Int(startCell.x + size.x / 2, startCell.y + size.y / 2, 0);
        Vector3 worldCenter = overlayTilemap.CellToWorld(centerCell) + new Vector3(0.5f, 0.5f, cameraOffsetZ);

        cameraController.MoveToPosition(worldCenter, () =>
        {
            // 카메라 도착 후 해금
            StartCoroutine(RevealCoroutine());
            //RevealAllTilesAtOnce();
        });
    }

    IEnumerator RevealCoroutine()
    {
        for (int y = 0; y < size.y; y++)
        {
            for (int x = 0; x < size.x; x++)
            {
                Vector3Int cellPos = new Vector3Int(startCell.x + x, startCell.y + y, 0);
                overlayTilemap.SetTile(cellPos, null);
                yield return new WaitForSeconds(0.05f);
            }
        }
    }

    // 덮개가 한 번에 싹 사라짐
    public void RevealAllTilesAtOnce()
    {
        for (int y = 0; y < size.y; y++)
        {
            for (int x = 0; x < size.x; x++)
            {
                Vector3Int cellPos = new Vector3Int(startCell.x + x, startCell.y + y, 0);
                overlayTilemap.SetTile(cellPos, null);
            }
        }
    }

}
