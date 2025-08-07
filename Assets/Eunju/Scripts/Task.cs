using UnityEngine;

/// 작업의 세부 타입 정의
public enum TaskType
{
    WaterGround,   // 밭에 물주기
    FillTrough,    // 물통에 물 채우기
    FillWater,     // 물 채우기 (우물)
    Plant,         // 씨앗 심기 (→ PlantingState)
    Harvest,       // 작물 수확 (→ HarvestingState)
    Chop,          // 나무 열매 수확 (→ ChoppingState)
    Potion ,       // 포션 제작 (→ PotionState)
    Storage        // 창고로 운반
}

/// 우선순위 조정을 위한 작업 그룹 분류
public enum TaskGroup
{
    Water,  // 모든 물 관련 작업
    Plant,    // 씨앗심기
    Chop,
    Harvest,
    Potion
}

/// 실제로 처리되는 작업 정보 클래스
public class Task
{
    public TaskType type;
    public Vector2 targetPosition;              // 경로 목적지 (주변 비어있는 셀)
    public Vector2 originalTargetPosition;      // 실제 오브젝트 위치 ← 방향 계산에 사용
    public GameObject targetObject;
    public bool isAssigned = false;
    public CharacterController reservedBy = null;

    public Task(TaskType type, Vector2 targetPos, GameObject obj = null)
    {
        this.type = type;
        this.targetPosition = targetPos;
        this.originalTargetPosition = obj != null ? (Vector2)obj.transform.position : targetPos;
        this.targetObject = obj;
    }

    public bool IsReservedOrAssigned() => reservedBy != null || isAssigned;
}


