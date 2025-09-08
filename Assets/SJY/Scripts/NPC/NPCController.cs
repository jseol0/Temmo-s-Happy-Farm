using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCController : MonoBehaviour
{
    public float moveSpeed = 2f;
    private Vector3 spawnPosition;
    private Vector3 targetPosition;
    private float minX, maxX;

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

        int waypointCount = Random.Range(4, 10);

        Vector3 lastPos = start;

        for (int i = 0; i < waypointCount; i++)
        {
            bool moveX = Random.value > 0.4f;

            if (moveX)
            {
                // X축 방향으로 target.x 범위 안에서 랜덤 이동
                //float randX = Random.Range(Mathf.Min(lastPos.x, target.x), Mathf.Max(lastPos.x, target.x));
                float randX = Random.Range(minX, maxX);
                Debug.Log($"randX: {randX}, minX: {minX}, maxX: {maxX}");
                points.Add(new Vector3(randX, lastPos.y, lastPos.z));
                lastPos = points[points.Count - 1];

                if (i == waypointCount - 1)
                {
                    points[i] = new Vector3(target.x, lastPos.y, lastPos.z);
                }
            }
            else
            {
                // Y축 방향으로 target.y 범위 안에서 랜덤 이동
                float randY = Random.Range(Mathf.Min(lastPos.y, target.y), Mathf.Max(lastPos.y, target.y));
                points.Add(new Vector3(lastPos.x, randY, lastPos.z));
                lastPos = points[points.Count - 1];

                if (i == waypointCount - 1)
                {
                    points[i] = new Vector3(lastPos.x, target.y, lastPos.z);
                }
            }
        }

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
}
