using UnityEngine;

public class BuildTester : MonoBehaviour
{
    private FruitTreeController tree;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            BuildManager.Instance.Build(BuildingType.Well);
        }

        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            BuildManager.Instance.SetPreview(BuildingType.Well);
        }

        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            BuildManager.Instance.SetPreview(BuildingType.AppleTree);
        }

        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            BuildManager.Instance.Build(BuildingType.AppleTree);
        }
    }
}
