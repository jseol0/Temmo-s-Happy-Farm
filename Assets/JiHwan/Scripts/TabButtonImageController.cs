using UnityEngine;
using UnityEngine.UI;

public class TabButtonImageController : MonoBehaviour
{
    [SerializeField] private GameObject selectedImage;
    [SerializeField] private GameObject unselectedImage;


    public void SetSelected(bool isSelected)
    {
        selectedImage.SetActive(isSelected);
        unselectedImage.SetActive(!isSelected);
    }
}
