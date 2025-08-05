using UnityEngine;

public class CameraController : MonoBehaviour
{
    public float moveSpeed = 5f;

    public void MoveToPosition(Vector3 targetWorldPos, System.Action onArrived = null)
    {
        StopAllCoroutines();
        StartCoroutine(MoveCoroutine(targetWorldPos, onArrived));
    }

    System.Collections.IEnumerator MoveCoroutine(Vector3 targetPos, System.Action onArrived)
    {
        while (Vector3.Distance(transform.position, targetPos) > 0.1f)
        {
            transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * moveSpeed);
            yield return null;
        }

        transform.position = targetPos;

        onArrived?.Invoke(); // 도착 후 콜백 실행
    }
}
