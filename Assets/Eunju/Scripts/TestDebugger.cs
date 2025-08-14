using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class TaskDebugger : MonoBehaviour
{
    [Header("전체 태스크 목록")]
    [SerializeField] private List<Task> allTasksInManager;

    [Header("캐릭터별 현재 태스크")]
    [SerializeField] private List<CharacterTaskInfo> characterTasks = new List<CharacterTaskInfo>();

    // 인스펙터에 표시할 캐릭터와 태스크 정보
    [System.Serializable]
    public class CharacterTaskInfo
    {
        public string characterName;
        public Task currentTask;
        public List<Task> taskQueue;
    }

    void Update()
    {
        // TaskManager의 전체 태스크 목록 업데이트
        if (TaskManager.Instance != null)
        {
            allTasksInManager = TaskManager.Instance.allTasks;
        }

        // 모든 캐릭터의 현재 태스크 및 큐 정보 업데이트
        UpdateCharacterTasks();
    }

    private void UpdateCharacterTasks()
    {
        // 기존 리스트를 지우고 새로 채운다
        characterTasks.Clear();

        // 씬에 있는 모든 CharacterController를 찾는다
        CharacterController[] characters = FindObjectsOfType<CharacterController>();
        foreach (var character in characters)
        {
            CharacterTaskInfo info = new CharacterTaskInfo
            {
                characterName = character.gameObject.name,
                currentTask = character.currentTask,
                taskQueue = character.taskQueue.ToList() // Queue를 List로 변환
            };
            characterTasks.Add(info);
        }
    }
}