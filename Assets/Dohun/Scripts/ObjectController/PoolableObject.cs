
using UnityEngine;


/// <summary>
/// 오브젝트 풀링을 사용하는 오브젝트가 상속할 수 있는 기본 클래스.
///
/// - OnEnable에서 OnReuse()를 호출하여 재사용 시 초기화를 보장.
/// - Release()를 통해 풀로 반환하며, 반환 시 OnRelease()에서 정리 작업 수행.
/// - IsReleased 플래그로 중복 반환을 방지.
///
/// 기본적으로 이 클래스를 상속해서 사용하며,
/// 다중상속 제한 때문에 상속이 어려운 경우에는 IPoolable 인터페이스를 직접 구현.
/// </summary>
public class PoolableObject : MonoBehaviour, IPoolable
{
    public bool IsReleased {get; protected set;}

    protected virtual void OnEnable()
    {
        OnReuse();
    }

    public virtual void OnRelease()
    {
    }

    public virtual void OnReuse()
    {
        IsReleased = false;
    }

    public void Release()
    {
        if (IsReleased) return;
        IsReleased = true;

        OnRelease();

        PoolManager.Instance.Return(gameObject);
        gameObject.SetActive(false);
    }
}
