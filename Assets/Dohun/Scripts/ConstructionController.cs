using UnityEngine;

public class ConstructionController : MonoBehaviour
{
    private float buildTimer;
    private float buildTime;
    private GameObject buildingPrefab;
    private bool isBuilding;

    void Start()
    {
        buildTimer = 0;
        isBuilding = false;
    }

    // Update is called once per frame
    void Update()
    {

        if (!isBuilding) return;

        buildTimer += Time.deltaTime;

        // 건설진행도 막대 설정

        // 건설 완료시
        if(buildTimer > buildTime)
        {
            Build();
        }
    }

    private void Build()
    {
        Instantiate(buildingPrefab, transform.position, Quaternion.identity);
        Debug.Log("건설 완료");
        isBuilding = false;
        Destroy(gameObject);
    }

    public void SetConstruction(float buildTime, GameObject buildingPrefab)
    {
        buildTimer = 0;
        this.buildTime = buildTime;
        this.buildingPrefab = buildingPrefab;
        isBuilding=true;

        Debug.Log("건설 시작");
    }
}
