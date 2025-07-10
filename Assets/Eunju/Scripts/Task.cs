using UnityEngine;

public enum TaskType
{
    Water,
    Hoe,
    Chop
}

public class Task
{
    public TaskType type;
    public Vector2 targetPosition;

    public Task(TaskType type, Vector2 targetPosition)
    {
        this.type = type;
        this.targetPosition = targetPosition;
    }
}
