using System;
using System.Collections.Generic;

/// <summary>
/// 옵저버 패턴을 위한 이벤트 매니저
/// 
/// 이벤트 이름(구조체)은 각 파트별 이벤트 리스트 파일에서 정의합니다.
/// 예: ObjectEvents.cs 파일 참고
/// 
/// 🔹 리스너 등록 방법:
///     EventManager.AddListener<이벤트이름>(리스너 메서드);
/// 
/// 🔹 이벤트 트리거 호출:
///     EventManager.Trigger(new 이벤트이름());
///     예: EventManager.Trigger(new CropHarvestReady { farm = this });
/// 
/// 🔹 리스너 메서드 예시:
///     void OnHarvestReady(CropHarvestReady e)
///     {
///         AddToHarvestList(e.farm);
///     }
/// </summary>
public class EventManager
{
    
    private static readonly Dictionary<Type, Delegate> _eventTable = new();

    public static void AddListener<T>(Action<T> listener)
    {
        if (_eventTable.TryGetValue(typeof(T), out var del))
        {
            _eventTable[typeof(T)] = (Action<T>)del + listener;
        }
        else
        {
            _eventTable[typeof(T)] = listener;
        }
    }

    public static void RemoveListener<T>(Action<T> listener)
    {
        if (_eventTable.TryGetValue(typeof(T), out var del))
        {
            var currentDel = (Action<T>)del - listener;
            if (currentDel == null)
                _eventTable.Remove(typeof(T));
            else
                _eventTable[typeof(T)] = currentDel;
        }
    }

    public static void Trigger<T>(T eventData)
    {
        if (_eventTable.TryGetValue(typeof(T), out var del))
        {
            ((Action<T>)del)?.Invoke(eventData);
        }
    }
}