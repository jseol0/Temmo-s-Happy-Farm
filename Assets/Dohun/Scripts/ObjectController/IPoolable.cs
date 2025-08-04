using UnityEngine;

/// <summary>
/// 오브젝트 풀링 대상이 반드시 구현해야 하는 인터페이스.
/// 
/// OnRelease()를 제외한 메서드는 외부에서 호출하지 않는 것이 원칙
///
/// - 각 오브젝트는 OnEnable에서 OnReuse()를 호출하여 재사용 시 초기화를 보장.
/// - OnRelease()는 코루틴 중단, 이펙트 종료 등 반환 시 필요한 정리 작업 수행.
/// - IsReleased를 통해 동일 오브젝트가 풀에 중복 반환되는 것을 방지.
/// - Release()를 통해 OnRelease를 호출하면서 오브젝트를 풀로 반환
/// 
/// 기본적으로는 PoolableObject 클래스를 상속해서 사용하되,
/// 다중상속 제한떄문에 상속이 힘든 경우에는 해당 인터페이스를 사용
/// 구현 내용은 PoolableObject.cs 클래스 참고
/// </summary>
public interface IPoolable
{
    bool IsReleased { get; }
    void OnReuse();
    void OnRelease();
    void Release();
}
