using UnityEngine;

/// 작업의 세부 타입 정의
public enum TaskType
{
    WaterGround,    // 밭에 직접 물 주기
    FillTrough,     // 동물 물통 채우기
    Hoe,            // 괭이질
    Chop            // 열매 수확 (도끼질)
}

/// 우선순위 조정을 위한 작업 그룹 분류
public enum TaskGroup
{
    Water,  // 모든 물 관련 작업
    Hoe,    // 괭이질 관련
    Chop    // 나무 관련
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


