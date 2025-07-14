using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(DataManager))]
public class DataManagerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector(); // 기본 인스펙터 유지

        DataManager manager = (DataManager)target;

        if (GUILayout.Button("💾 BuildingData 다시 불러오기"))
        {
            manager.LoadAllDataList(); // 데이터 갱신 메서드
            EditorUtility.SetDirty(manager); // 변경 내용 저장
            Debug.Log("BuildingData 리스트 갱신 완료!");
        }
    }
}