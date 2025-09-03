using UnityEngine;

public abstract class AnimalController : MonoBehaviour
{
    protected Animator anim;
    protected SpriteRenderer sr;

    protected float moveRange;
    protected float moveSpeed;
    protected float movePeriod;
    protected float moveTimer;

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
    }

    protected virtual void Update()
    {
        if (!isMoving)
        {
            moveTimer -= Time.deltaTime;
            if (moveTimer < 0)
            {
                StartMove();
            }
        }
        else
        {
            MovingToDestination();
        }
    }

    protected virtual void MovingToDestination()
    {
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

        anim.SetBool("Move", true);
    }

    protected void StartMove(Vector2 destination)
    {
        this.destination = destination;
        OnStartMove();

    }

    protected virtual void SetDestination()
    {
        int count = 0;
        while (count < 20)
        {
            Vector2 randVector = new Vector2(Random.Range(-moveRange, moveRange), Random.Range(-moveRange, moveRange));
            Vector2 destinationTile = centerPos + randVector;

            if (!IsBuildingAtPoint(destinationTile))
            {
                destination = destinationTile;
                break;
            }
            count++;
        }
        if (count >= 20)
        {
            Debug.Log($"{name} 주변에 빈 공간이 충분하지 않을지도?");

            destination = centerPos;
        }


    }


    /// <summary>
    /// 대상 위치에 빌딩이 있는지 체크
    /// </summary>
    /// <param name="pos"></param>
    /// <returns></returns>
    protected bool IsBuildingAtPoint(Vector2 pos)
    {
        var hits = Physics2D.OverlapBox(pos, new Vector2(0.1f, 0.1f), 0f, buildingLayerMask);


        return hits != null;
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
}
