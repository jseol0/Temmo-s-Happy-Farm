using UnityEngine;

public class BuildUIButton : MonoBehaviour
{
    public int prefabIndex;

    public void OnClick()
    {
        ObjectManager.Instance.StartConstruction(prefabIndex);
    }
}
