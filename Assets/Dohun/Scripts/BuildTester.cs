using UnityEngine;

public class BuildTester : MonoBehaviour
{
    public ConstructionController controller;
    public PreviewController preview;
    public BuildingData data;
    public GameObject buildingPrefab;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            controller.SetConstruction(5, buildingPrefab);
        }

        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            preview.SetPreview(data);
        }
    }
}
