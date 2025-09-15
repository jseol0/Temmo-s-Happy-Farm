#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;

[CustomEditor(typeof(EmoteController))]
public class EmoteControllerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        // 기존 인스펙터 필드들을 그대로 그립니다.
        base.OnInspectorGUI();

        // 대상 스크립트(EmoteController)의 참조를 가져옵니다.
        EmoteController controller = (EmoteController)target;

        // "Load..." 버튼을 추가합니다.
        if (GUILayout.Button("Load All Emotes From Folders"))
        {
            // 버튼을 누르면 LoadAllEmotesFromFolders 함수를 실행합니다.
            controller.LoadAllEmotesFromFolders();
        }
    }
}
#endif