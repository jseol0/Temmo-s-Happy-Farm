using System.Collections.Generic;

[System.Serializable]
public class TaskPriorityData
{
    public TaskGroup group;
    public int priority;
}

[System.Serializable]
public class CharacterData
{
    public string characterID;
    public string characterName;
    public float moveSpeed;
    public int maxCarryCount;
    public int maxWater;

    public int speedLevel;
    public int waterLevel;
    public int carryLevel;

    public List<TaskPriorityData> taskPriorities;
}