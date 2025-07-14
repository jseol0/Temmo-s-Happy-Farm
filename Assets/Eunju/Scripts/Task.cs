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
    public Vector2 targetPosition;
    public bool isAssigned = false;
    public CharacterController reservedBy = null;

    public Task(TaskType type, Vector2 targetPosition)
    {
        this.type = type;
        this.targetPosition = targetPosition;
    }

    public bool IsReservedOrAssigned()
    {
        return reservedBy != null || isAssigned;
    }
}
