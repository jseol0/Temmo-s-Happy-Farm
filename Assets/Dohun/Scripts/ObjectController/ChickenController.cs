using UnityEngine;

public enum ChickenState { None, BabyChick, Chicken }

public class ChickenController : AnimalController
{
    private float spawnTime;
    private float spawnTimer = 0f;
    private float growtTime;
    private float growtTimer = 0f;

    [SerializeField] private AnimatorOverrideController chickenAOC;

    private ChickenCoopController chickenCoop;
    private ChickenState state = ChickenState.None;

    private AnimalData data;
    public DroppedItemData EggData; // private로 하고 데이터매니저를 통해서 Egg 가져올것

    private void Start()
    {
        centerPos = Vector3.zero;

        state = ChickenState.BabyChick;
    }

    protected override void Update()
    {
        if (state == ChickenState.None) return;

        base.Update();

        switch (state)
        {
            case ChickenState.BabyChick:
                GrowSequence();
                break;
            case ChickenState.Chicken:
                SpawnEggSequence();
                break;
        }
    }

    /// <summary>
    /// 병아리 상태에서 닭이 될때까지 update마다 호출되는 성장 시퀀스
    /// </summary>
    private void GrowSequence()
    {
        growtTimer += Time.deltaTime;
        if (growtTimer > growtTime)
        {
            Grow();
            growtTimer = 0f;
        }
    }

    private void Grow()
    {
        state = ChickenState.None;
        anim.SetTrigger("Grow");
    }

    private void OnGrowComplete()
    {
        // 애니메이션클립 오버라이드
        anim.runtimeAnimatorController = chickenAOC;

        state = ChickenState.Chicken;
        Debug.Log($"{name} : 성장 완료");
    }

    /// <summary>
    /// 닭 상태에서 일정 시간마다 알을 낳는 시퀀스
    /// </summary>
    private void SpawnEggSequence()
    {
        spawnTimer += Time.deltaTime;
        if (spawnTimer > spawnTime)
        {
            SpawnEgg();
            spawnTimer = 0f;
        }
    }

    private void SpawnEgg()
    {
        var go = PoolManager.Instance.Get(EggData.Prefab);
        var egg = go.GetComponent<DroppedItemController>();
        egg.SetUp(EggData, transform.position);
    }

    public override void SetUp(GameObject go)
    {
        centerPos = go.transform.position;
        chickenCoop = go.GetComponent<ChickenCoopController>();
        if(chickenCoop == null)
            Debug.LogWarning($"{go.name} is not a chicken coop");
        data = DataManager.Instance.GetAnimalData(AnimalType.Chicken);
        EggData = data.DroppedItemData;

        this.spawnTime = data.SpawnTime;
        this.growtTime = data.GrowTime;

        state = ChickenState.BabyChick;
    }
}
