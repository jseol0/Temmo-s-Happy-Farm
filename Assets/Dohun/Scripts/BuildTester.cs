using UnityEngine;

public class BuildTester : MonoBehaviour
{
    private FruitTreeController tree;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    public FarmController farm;
    public GameObject farmPrefab;

    public object obj = new();
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        // 닭장 테스트
        if (Input.GetKeyDown(KeyCode.Space))
        {
            BuildManager.Instance.Build(BuildingType.ChickenCoop);
        }

        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            BuildManager.Instance.SetPreview(BuildingType.ChickenCoop);
        }

        // 소 테스트
        //if (Input.GetKeyDown(KeyCode.Space))
        //{
        //    BuildManager.Instance.Build(BuildingType.CowWaterTrough);
        //}

        //if (Input.GetKeyDown(KeyCode.Alpha1))
        //{
        //    BuildManager.Instance.SetPreview(BuildingType.CowWaterTrough);
        //}



        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            BuildManager.Instance.SetPreview(BuildingType.AppleTree);
        }

        if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            BuildManager.Instance.Build(BuildingType.AppleTree);
        }

        // 세이브 로드 테스트
        if(Input.GetKeyDown(KeyCode.S))
        {
            var go = Object.FindFirstObjectByType<ChickenCoopController>();
            obj = go.CaptureState();
            Destroy(go.gameObject);
        }

        if(Input.GetKeyDown(KeyCode.L))
        {
            var go = Instantiate(farmPrefab);
            var newfarm = go.GetComponent<ChickenCoopController>();
            newfarm.RestoreState(obj);
        }
    }
}
