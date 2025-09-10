using TMPro;
using UnityEngine;

public class PlayerInfo : MonoBehaviour
{
    public TextMeshProUGUI cropPoint;
    public TextMeshProUGUI treePoint;
    public TextMeshProUGUI gold;
    public TextMeshProUGUI characterPoint;

    public void UpdateInfo()
    {
        cropPoint.text = SaveManager.Instance.nowPlayer.cropPoint.ToString();
        treePoint.text = SaveManager.Instance.nowPlayer.treePoint.ToString();
        gold.text = SaveManager.Instance.nowPlayer.gold.ToString();
        characterPoint.text = SaveManager.Instance.nowPlayer.characterPoint.ToString();
    }
}
