using UnityEngine;
using System;
using System.Collections;

public class CameraController : MonoBehaviour
{
    [Header("Speeds")]
    public float moveSpeed = 5f;
    public float returnSpeed = 5f;

    [Header("Behavior")]
    public float arriveTolerance = 0.02f;   // 도착 판정 허용 오차
    public bool keepOriginalZ = true;       // z는 항상 카메라 원래 z 유지

    Coroutine running;

    void Awake()
    {
        if (returnSpeed <= 0f) returnSpeed = moveSpeed;
    }

    // 단방향 이동
    public void MoveToPosition(Vector3 targetWorldPos, Action onArrived = null)
    {
        if (keepOriginalZ) targetWorldPos.z = transform.position.z;
        CancelSequence();
        running = StartCoroutine(MoveRoutine(targetWorldPos, moveSpeed, onArrived));
    }

    // 목적지로 이동 → hold → 원래 자리로 복귀
    public void MoveToAndBack(Vector3 targetWorldPos, float holdSeconds = 0.8f,
                              Action onReachTarget = null, Action onReturned = null)
    {
        Vector3 origin = transform.position;                  // 호출 시점의 ‘원래 자리’
        if (keepOriginalZ) targetWorldPos.z = origin.z;

        CancelSequence();
        running = StartCoroutine(MoveAndBackRoutine(origin, targetWorldPos, holdSeconds, onReachTarget, onReturned));
    }

    public void CancelSequence()
    {
        if (running != null) StopCoroutine(running);
        running = null;
    }

    IEnumerator MoveAndBackRoutine(Vector3 origin, Vector3 target, float holdSeconds,
                                   Action onReachTarget, Action onReturned)
    {
        // 1) 목적지로
        yield return MoveRoutine(target, moveSpeed, onReachTarget);

        // 2) 잠깐 대기
        if (holdSeconds > 0f)
        {
            float t = 0f;
            while (t < holdSeconds) { t += Time.deltaTime; yield return null; }
        }

        // 3) 원래 자리로 복귀
        if (keepOriginalZ) origin.z = transform.position.z;   // z 유지(대개 동일)
        yield return MoveRoutine(origin, (returnSpeed > 0 ? returnSpeed : moveSpeed), onReturned);

        running = null;
    }

    IEnumerator MoveRoutine(Vector3 target, float speed, Action onArrived)
    {
        // MoveTowards는 일정 속도로 ‘반드시’ 도착함 (Lerp의 무한히 근접 문제 회피)
        float sqTol = arriveTolerance * arriveTolerance;
        while ((transform.position - target).sqrMagnitude > sqTol)
        {
            transform.position = Vector3.MoveTowards(transform.position, target, speed * Time.deltaTime);
            yield return null;
        }
        transform.position = target;
        onArrived?.Invoke();
    }
}
