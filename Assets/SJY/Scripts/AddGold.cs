using UnityEngine;

public class AddGold : MonoBehaviour
{
    public void addGold()
    {
        SaveManager.Instance.nowPlayer.gold += 1000;
    }
}
