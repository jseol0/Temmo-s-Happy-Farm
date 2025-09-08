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
        //// 닭장 테스트
        //if (Input.GetKeyDown(KeyCode.Space))
        //{
        //    BuildManager.Instance.Build();
        //}

        ////if (Input.GetKeyDown(KeyCode.Alpha1))
        ////{
        ////    BuildManager.Instance.SetPreview(BuildingType.ChickenCoop);
        ////}


        //if (Input.GetKeyDown(KeyCode.Alpha1))
        //{
        //    BuildManager.Instance.SetPreview(BuildingType.Farm_4);
        //}



        //if (Input.GetKeyDown(KeyCode.Alpha3))
        //{
        //    //BuildManager.Instance.SetPreview(BuildingType.Farm);
        //    BuildManager.Instance.SetPreview(FruitType.Apple);
        //}

        //if (Input.GetKeyDown(KeyCode.Alpha4))
        //{
        //    BuildManager.Instance.Build();
        //}

    }
}
