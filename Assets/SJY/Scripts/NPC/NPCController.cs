using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCController : MonoBehaviour
{
    private static Dictionary<int, Sprite> potionSprites;
    private static bool spritesLoaded = false;

    public enum NPCType { Vending, Decoration }
    private NPCType npcType;

    public float moveSpeed = 2f;

    [SerializeField] private GameObject emoteObject;
    [SerializeField] private GameObject emoteImage;

    private Vector3 spawnPosition;
    private Vector3 targetPosition;
    private float minX, maxX;

    private Animator anim;
    private Vector3 lastDirection;

    private void Awake()
    {
        if (!spritesLoaded)
        {
            LoadPotionSprites();
            spritesLoaded = true;
        }
    }

    public void Init(Vector3 spawnPos, Vector3 targetPos, float minXPos, float maxXPos, NPCType type = NPCType.Vending)
    {
        anim = GetComponent<Animator>();

        spawnPosition = spawnPos;
        targetPosition = targetPos;
        transform.position = spawnPosition;
        minX = minXPos;
        maxX = maxXPos;
        npcType = type;

        if (npcType == NPCType.Vending)
            StartCoroutine(NPCLifecycle());
        else
            StartCoroutine(DecorationLifecycle());
    }

    private void LoadPotionSprites()
    {
        potionSprites = new Dictionary<int, Sprite>();

        Sprite[] allSprites = Resources.LoadAll<Sprite>("Potions");

        foreach (var sprite in allSprites)
        {
            string[] parts = sprite.name.Split('_');

            if (parts.Length >= 2 && int.TryParse(parts[1], out int index))
            {
                potionSprites[index] = sprite;
            }
        }
    }

    private Sprite GetPotionSprite(int index)
    {
        if (potionSprites != null && potionSprites.TryGetValue(index, out Sprite sprite))
            return sprite;

        return null;
    }

    private IEnumerator NPCLifecycle()
    {
        yield return StartCoroutine(MoveTo(targetPosition));

        // 잠깐 멈춰서 물약 구매
        PurchaseAnimtion();
        PurchasePotion();
        yield return new WaitForSeconds(2.5f);

        yield return StartCoroutine(MoveTo(spawnPosition));

        Destroy(gameObject);
    }

    private IEnumerator DecorationLifecycle()
    {
        yield return StartCoroutine(MoveTo(targetPosition));
        Destroy(gameObject);
    }

    private IEnumerator MoveTo(Vector3 target)
    {
        Vector3 currentPos = transform.position;
        List<Vector3> waypoints = GenerateRandomPath(currentPos, target);

        foreach (var point in waypoints)
        {
            yield return StartCoroutine(MoveAxis(point));

            if (Random.value < 0.5f)
            {
                SetIdleAnimation();
                yield return new WaitForSeconds(1f);
            }
        }

        //yield return StartCoroutine(MoveAxis(target));
    }

    private List<Vector3> GenerateRandomPath(Vector3 start, Vector3 target)
    {
        List<Vector3> points = new List<Vector3>();

        int waypointCount = Random.Range(3, 6);
        Vector3 lastPos = start;

        for (int i = 0; i < waypointCount; i++)
        {
            // 랜덤 좌표 생성
            float randX = Random.Range(minX, maxX);
            float randY = Random.Range(Mathf.Min(start.y, target.y), Mathf.Max(start.y, target.y));

            //X 먼저 갈지, Y 먼저 갈지 랜덤 결정
            bool xFirst = Random.value > 0.5f;

            if (xFirst)
            {
                Vector3 pointX = new Vector3(randX, lastPos.y, lastPos.z);
                Vector3 pointY = new Vector3(pointX.x, randY, pointX.z);

                points.Add(pointX);
                points.Add(pointY);
                lastPos = pointY;
            }
            else
            {
                Vector3 pointY = new Vector3(lastPos.x, randY, lastPos.z);
                Vector3 pointX = new Vector3(randX, pointY.y, pointY.z);

                points.Add(pointY);
                points.Add(pointX);
                lastPos = pointX;
            }
        }

        float finalX = Random.Range(target.x - 1.0f, target.x + 1.0f);
        Vector3 finalPos = new Vector3(finalX, target.y, lastPos.z);

        points.Add(new Vector3(finalPos.x, lastPos.y, lastPos.z));
        points.Add(finalPos);

        return points;
    }

    private IEnumerator MoveAxis(Vector3 target)
    {
        while (Vector3.Distance(transform.position, target) > 0.05f)
        {
            Vector3 dir = (target - transform.position).normalized;
            lastDirection = dir;

            UpdateAnimation(dir);

            transform.position = Vector3.MoveTowards(transform.position, target, moveSpeed * Time.deltaTime);
            yield return null;
        }
    }

    private void PurchasePotion()
    {
        List<int> PotionList = new List<int>();

        for (int i = 0; i < 22; i++)
        {
            if (SaveManager.Instance.nowPlayer.SalePotion[i] && SaveManager.Instance.nowPlayer.PotionCount[i] != 0)
            {
                PotionList.Add(i);
            }
        }

        if (PotionList.Count == 0)
            return;

        int potionIndex = PotionList[Random.Range(0, PotionList.Count)];
        int count = SaveManager.Instance.nowPlayer.PotionCount[potionIndex];

        if (count <= 0) return;

        SaveManager.Instance.nowPlayer.SpendPotion(potionIndex, 1);
        GameManager.Instance.AddGold(SaveManager.Instance.nowPlayer.PotionCost[potionIndex]);

        bool gotPoint = TryGetCharacterPoint();

        // 포인트 못 얻었을 때만 포션 이모트 표시
        if (!gotPoint)
        {
            Sprite potionSprite = GetPotionSprite(potionIndex);
            if (potionSprite != null)
            {
                // 기본 이미지 변경
                emoteImage.GetComponent<SpriteRenderer>().sprite = potionSprite;
                StartCoroutine(ShowEmote());
            }
        }
    }

    private bool TryGetCharacterPoint()
    {
        int chance = Random.Range(1, 101);
        if (chance <= 20)
        {
            int value = 1;
            GameManager.Instance.AddCharacterPoint(value);
            Debug.Log($"포션 판매로 {value} 캐릭터 포인트 획득");

            StartCoroutine(ShowEmote());
            return true;
        }

        return false;
    }

    private IEnumerator ShowEmote()
    {
        if (emoteObject == null)
            yield break;

        emoteObject.SetActive(true);

        yield return new WaitForSeconds(1.5f); // 이모지 표시 시간

        emoteObject.SetActive(false);
    }

    private void UpdateAnimation(Vector3 dir)
    {
        if (anim == null) return;

        anim.SetFloat("MoveX", dir.x);
        anim.SetFloat("MoveY", dir.y);
        anim.SetBool("isMove", true);
    }

    private void SetIdleAnimation()
    {
        if (anim == null) return;

        anim.SetBool("isMove", false);
        anim.SetFloat("MoveX", lastDirection.x);
        anim.SetFloat("MoveY", lastDirection.y);
    }

    private void PurchaseAnimtion()
    {
        if (anim == null) return;

        anim.SetBool("isMove", false);
        anim.SetFloat("MoveX", 0);
        anim.SetFloat("MoveY", 1);
    }
}
