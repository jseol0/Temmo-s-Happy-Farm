using UnityEngine;
using UnityEngine.Tilemaps;

public abstract class AnimalController : MonoBehaviour
{
    [SerializeField] private float baseTimeToWaitAnim = 2f;
    [SerializeField] private float distibutionTimeToWaitAnim = 1f;
    [SerializeField] private int WaitAnimNums;
    [SerializeField] private float heartAnimDuration = 2f;
    [SerializeField] private float heartAnimCooltime = 5f;

    private Tilemap groundTile;

    protected Animator anim;
    protected SpriteRenderer sr;


    protected AnimalData data;

    protected float moveRange;
    protected float moveSpeed;
    protected float movePeriod;
    protected float moveTimer;
    protected float heartTimer;
    protected float heartCooltimer;

    protected float waitTimer;
    protected int nextWaitAnimIndex;
    protected bool isOnWaitAnim;
    protected bool isAdult;
    protected bool isOnHeartAnim;

    protected bool isMoving;
    protected Vector2 destination;
    protected Vector2 centerPos;

    protected LayerMask buildingLayerMask ;

    /// <summary>
    /// 소속될 건물 기준으로 셋업
    /// centerPos 설정 필요
    /// moveRange, moveSpeed, movePeriod 설정 필요
    /// </summary>
    /// <param name="go"></param>
    public abstract void SetUp(GameObject go);
    public abstract object CaptureState();
    public abstract void RestoreState(object state, GameObject go);

    private void Awake()
    {
        anim = GetComponent<Animator>();
        sr = GetComponent<SpriteRenderer>();
        buildingLayerMask = LayerMask.GetMask("Placeable");
        groundTile = ZoneManager.Instance.baseTilemap;
    }

    private void Start()
    {
    }

    private void OnDestroy()
    {
        EventManager.Trigger(new AnimalDestroyed(this.data));
    }

    protected virtual void Update()
    {
        if(isOnHeartAnim)
        {
            heartTimer -= Time.deltaTime;
            if(heartTimer < 0)
            {
                SetHeartAnimation(false);
            }
        }
        else
        {
            heartCooltimer-= Time.deltaTime;
        }
        if (!isMoving)
        {
            moveTimer -= Time.deltaTime;
            if (moveTimer < 0)
            {
                StartMove();
                return;
            }


            waitTimer -= Time.deltaTime;
            if (waitTimer < 0)
            {
                TriggerWaitAnimation();
            }
        }
        else
        {
            MovingToDestination();
        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            CancelWaitAnim();
        }
    }

    protected virtual void MovingToDestination()
    {
        if (isOnHeartAnim) return;

        transform.position = Vector3.MoveTowards(transform.position, destination, moveSpeed * Time.deltaTime);



        if (Vector2.Distance(transform.position, destination) < 0.01f)
        {
            StopMove();
        }
    }

    protected void StopMove()
    {
        isMoving = false;
        moveTimer = movePeriod;

        anim.SetBool("Move", false);

        CheckStopStatus();
    }

    /// <summary>
    /// 목적지에 도착했을 때 각자 상태에 따라 수행할 일이 있는지 체크용
    /// 소가 물마시러 갈 때 등
    /// </summary>
    protected virtual void CheckStopStatus()
    {
        SetRandomWaitAnim();
    }

    protected virtual void SetRandomWaitAnim()
    {
        waitTimer = baseTimeToWaitAnim + distibutionTimeToWaitAnim * Random.Range(-1f, 1f);
        nextWaitAnimIndex = Random.Range(0, WaitAnimNums);
        isOnWaitAnim = false;

    }

    protected virtual void TriggerWaitAnimation()
    {
        if (isOnWaitAnim || !isAdult || isMoving || isOnHeartAnim) return;
        //Debug.Log($"{name} 대기모션 트리거됨");
        isOnWaitAnim = true;
        anim.SetInteger("WaitIndex", nextWaitAnimIndex);
        anim.SetBool("Wait", true);

        // 애니메이터 트리거는 상속받은 클래스에서 오버라이드
    }

    public void OnWaitAnimationEnd()
    {
        CancelWaitAnim();
        SetRandomWaitAnim();
    }

    protected void StartMove()
    {
        SetDestination();

        OnStartMove();
    }

    private void OnStartMove()
    {
        Vector2 dir = (destination - (Vector2)transform.position).normalized;
        sr.flipX = dir.x < 0;

        isMoving = true;

        CancelWaitAnim();
        anim.SetBool("Move", true);
    }

    private void CancelWaitAnim()
    {
        isOnWaitAnim = false;
        anim.SetBool("Wait", false);

    }

    protected void StartMove(Vector2 destination)
    {
        if (isOnHeartAnim) return;

        this.destination = destination;
        OnStartMove();

    }

    protected virtual void SetDestination()
    {
        int count = 0;
        while (count < 100)
        {
            Vector2 randVector = new Vector2(Random.Range(-moveRange, moveRange), Random.Range(-moveRange, moveRange));
            Vector2 destinationTile = centerPos + randVector;



            if (CanMoveToPoint(destinationTile))
            {
                destination = destinationTile;
                return ;
            }
            count++;
        }
        if (count >= 100)
        {
            Debug.Log($"{name} 주변에 빈 공간이 충분하지 않을지도?");

            destination = centerPos;
        }


    }


    /// <summary>
    /// 대상 위치에 이동 가능한지 체크
    /// </summary>
    /// <param name="pos"></param>
    /// <returns></returns>
    protected bool CanMoveToPoint(Vector2 pos)
    {
        var hits = Physics2D.OverlapCircleAll(pos, 0.3f, buildingLayerMask);
        if (!groundTile) Debug.Log("groundTile is null");
        Vector3Int targetPosV3 = groundTile.WorldToCell(pos);


        //var hits = Physics2D.OverlapPointAll(pos, buildingLayerMask);
        bool isBuilding = hits.Length > 0;
        bool isNotGround = !(groundTile.HasTile(targetPosV3) || ZoneManager.Instance.HasTile(targetPosV3));


        return !(isBuilding || isNotGround);
    }

    public void UpdateCenterPosition(Vector2 pos)
    {
        centerPos = pos;
    }

    public void ResetPositionToParent()
    {
        transform.position = centerPos;

        StartMove();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.TryGetComponent<CharacterController>(out var controller))
        {
            if (controller.role == CharacterRole.Main)
            {
                PlayHeartAnimation();
            }
        }
    }


    private void PlayHeartAnimation()
    {
        if (!isAdult || heartCooltimer > 0) return;
        Debug.Log("하트 애니매이션 재생");
        CancelWaitAnim();
        heartTimer = heartAnimDuration;
        heartCooltimer = heartAnimCooltime;
        SetHeartAnimation(true);
    }

    private void SetHeartAnimation(bool flag)
    {
        if (flag)
        {
            isOnHeartAnim = true;
            anim.SetBool("Heart", true);
        }
        else
        {
            isOnHeartAnim = false;
            anim.SetBool("Heart", false);
        }
    }
}
