using UnityEngine;

public class BuildTester : MonoBehaviour
{
    public ConstructionFieldController controller;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            controller.SetConstruction(BuildingType.Well);
        }

        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            BuildManager.Instance.SetPreview(BuildingType.Well);
        }
    }
}
