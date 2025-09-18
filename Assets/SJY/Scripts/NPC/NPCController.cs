using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCController : MonoBehaviour
{
    public float moveSpeed = 2f;
    private Vector3 spawnPosition;
    private Vector3 targetPosition;
    private float minX, maxX;

    //추후에 애니메이션 추가
    //private Animator anim;

    //테스트용 색변경
    private SpriteRenderer sr;

    public void Init(Vector3 spawnPos, Vector3 targetPos, float minXPos, float maxXPos)
    {
        sr = GetComponent<SpriteRenderer>();

        spawnPosition = spawnPos;
        targetPosition = targetPos;
        transform.position = spawnPosition;
        minX = minXPos;
        maxX = maxXPos;

        StartCoroutine(NPCLifecycle());
    }

    private IEnumerator NPCLifecycle()
    {
        yield return StartCoroutine(MoveTo(targetPosition));

        // 잠깐 멈춰서 물약 구매
        PurchasePotion();
        yield return new WaitForSeconds(2f);

        yield return StartCoroutine(MoveTo(spawnPosition));

        Destroy(gameObject);
    }

    private IEnumerator MoveTo(Vector3 target)
    {
        Vector3 currentPos = transform.position;
        List<Vector3> waypoints = GenerateRandomPath(currentPos, target);

        foreach (var point in waypoints)
        {
            yield return StartCoroutine(MoveAxis(point));

            Color randomColor = new Color(Random.value, Random.value, Random.value);
            sr.color = randomColor;
        }

        yield return StartCoroutine(MoveAxis(target));
    }

    private List<Vector3> GenerateRandomPath(Vector3 start, Vector3 target)
    {
        List<Vector3> points = new List<Vector3>();

        int waypointCount = Random.Range(3, 6);
        Vector3 lastPos = start;

        for (int i = 0; i < waypointCount; i++)
        {
            // 랜덤 좌표 생성
            float randX = Random.Range(minX, maxX);
            float randY = Random.Range(Mathf.Min(start.y, target.y), Mathf.Max(start.y, target.y));

            //X 먼저 갈지, Y 먼저 갈지 랜덤 결정
            bool xFirst = Random.value > 0.5f;

            if (xFirst)
            {
                Vector3 pointX = new Vector3(randX, lastPos.y, lastPos.z);
                Vector3 pointY = new Vector3(pointX.x, randY, pointX.z);

                points.Add(pointX);
                points.Add(pointY);
                lastPos = pointY;
            }
            else
            {
                Vector3 pointY = new Vector3(lastPos.x, randY, lastPos.z);
                Vector3 pointX = new Vector3(randX, pointY.y, pointY.z);

                points.Add(pointY);
                points.Add(pointX);
                lastPos = pointX;
            }
        }

        points.Add(new Vector3(target.x, lastPos.y, lastPos.z));
        points.Add(new Vector3(target.x, target.y, lastPos.z));

        return points;
    }

    private IEnumerator MoveAxis(Vector3 target)
    {
        while (Vector3.Distance(transform.position, target) > 0.05f)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
            yield return null;
        }
    }

    private void PurchasePotion()
    {
        List<int> PotionList = new List<int>();
        int potionIndex;

        for (int i = 0; i < 22; i++)
        {
            if (SaveManager.Instance.nowPlayer.PotionCount[i] != 0)
            {
                PotionList.Add(i);
            }
        }

        if (PotionList.Count == 0)
        {
            return;
        }
        else
        {
            int index = Random.Range(0, PotionList.Count);
            potionIndex = PotionList[index];

            int count = SaveManager.Instance.nowPlayer.PotionCount[potionIndex];
            if (count > 0)
            {
                int purchaseCount = Random.Range(1, count + 1);
                // count를 랜덤으로 구매
                SaveManager.Instance.nowPlayer.SpendPotion(potionIndex, purchaseCount);
                GameManager.Instance.AddGold(SaveManager.Instance.nowPlayer.PotionCost[potionIndex] * purchaseCount);
                // 캐릭터 포인트
                TryGetCharacterPoint();
            }
        }
    }

    private void TryGetCharacterPoint()
    {
        int chance = Random.Range(1, 101);
        if (chance <= 20) // 20%
        {
            int value = 1;  // 얻을 포인트       얻을 포인트도 랜덤으로?
            GameManager.Instance.AddCharacterPoint(value);
            Debug.Log($"포션 판매로 {value} 캐릭터 포인트 획득");

            //여기서 NPC 머리위로 포인트 획득 이펙트 띄우기
        }
    }
}
