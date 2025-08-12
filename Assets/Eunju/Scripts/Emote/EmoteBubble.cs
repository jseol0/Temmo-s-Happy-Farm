using System;
using UnityEngine;

public class EmoteBubble : MonoBehaviour
{
    private Action onComplete;

    public void StartEmote(Action onCompleteCallback)
    {
        onComplete = onCompleteCallback;
        StartCoroutine(EmoteRoutine());
    }

    private System.Collections.IEnumerator EmoteRoutine()
    {
        yield return new WaitForSeconds(2.7f);

        // 이모트 종료 콜백 실행
        onComplete?.Invoke();

        Destroy(gameObject);
    }
}
