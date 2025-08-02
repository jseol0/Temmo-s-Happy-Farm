using UnityEngine;
using UnityEngine.UI;
using System;

public class PlacementUI : MonoBehaviour
{
    public Button moveButton;
    public Button confirmButton;
    public Button deleteButton;

    private Transform target;

    public void FollowTarget(Transform target)
    {
        this.target = target;
    }

    void Update()
    {
        if (target != null)
        {
            Vector3 screenPos = Camera.main.WorldToScreenPoint(target.position + Vector3.down * 0.5f);
            transform.position = screenPos;
        }
    }

    public void SetupButtons(GameObject obj, Action<GameObject> onMove, Action<GameObject> onConfirm, Action<GameObject> onDelete)
    {
        moveButton.onClick.RemoveAllListeners();
        confirmButton.onClick.RemoveAllListeners();
        deleteButton.onClick.RemoveAllListeners();

        moveButton.onClick.AddListener(() => onMove(obj));
        confirmButton.onClick.AddListener(() => onConfirm(obj));
        deleteButton.onClick.AddListener(() => onDelete(obj));
    }

    public void Hide()
    {
        gameObject.SetActive(false);
        target = null;
    }
}
