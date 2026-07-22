using System.Collections;
using System.Runtime.CompilerServices;
using UnityEngine;

public class Fish : MonoBehaviour, IDamageable
{
    /*
    1. 동작 (IDLE)
        1-1. 화면 밖에서 생성되어 화면 안쪽으로 유영 (반대쪽 벽 밖으로 나간 후 돌아와야 하는지는 구현 후 결정)
    
    2. 동작 (어그로)
        2-1. 어그로 시작 시 아이콘 등장 시킨 후 물체로 돌진
        2-2. 물체에 근접하면 먹을지 말지 고민하는 듯한 움직임
        2-3. 물체와 상호작용이 오래되면 붙잡혀 수면 위로 이동

    3. 레벨
        3-1. 물고기별 체력 포인트가 미리 있어 플레이어의 공격 횟수만큼 버틸 수 있음
        3-2. 체력이 0이되면 화면 밖으로 방출(때린 방향의 반대 방향으로)
    */

    [Header("Manager")]
    private SpawnManager spawnManager;

    [Header("Animator")]
    private SpriteRenderer sprite;
    [SerializeField] private Sprite[] fishImages;

    [Header("Movement")]
    private Transform fishPosition;
    [SerializeField] public Transform bait;
    [SerializeField] private float moveSpeed = 3f;
    private bool isFlipped;
    private bool isDead;
    [SerializeField] private float hesitateSpeed = 3f;
    [SerializeField] private float hesitateDistance = 0.2f;
    private float hesitateTimer = 0;

    [Header("Knockback")]
    [SerializeField] private float knockbackPower = 10f;
    [SerializeField] private float knockbackDuration = 0.2f;
    private bool isKnockback = false;

    [SerializeField] private int hp = 2;
    private Vector2 startPosition; // Temporary line

    private void Awake()
    {
        fishPosition = transform;
        sprite = GetComponentInChildren<SpriteRenderer>();
        sprite.sprite = fishImages[Random.Range(0, fishImages.Length)];

        startPosition = (Vector2)transform.position; // Temporary line
    }

    private void Start()
    {
        Bait[] allBaits = FindObjectsByType<Bait>(FindObjectsInactive.Exclude);

        if (allBaits.Length > 0)
            bait = allBaits[Random.Range(0, allBaits.Length)].transform;

        spawnManager = SpawnManager.instance;
    }

    private void Update()
    {
        if (bait == null) return;

        if (isDead) return;
        if (isKnockback) return;

        Move();
    }

    private void OnEnable()
    {
        SpawnManager.OnBaitsSpawned += AssignRandomBait;
    }

    private void OnDisable()
    {
        SpawnManager.OnBaitsSpawned -= AssignRandomBait;
    }
    private void AssignRandomBait(Transform baitA, Transform baitB)
    {
        bait = (Random.value < 0.5f) ? baitA : baitB;
    }

    private void Move()
    {
        Vector2 currentFishPosition = fishPosition.position;
        Vector2 baitPosition = bait.position;
        Vector2 direction = baitPosition - currentFishPosition;

        float distance = Vector2.Distance(baitPosition, currentFishPosition);

        if (direction != Vector2.zero)
            Rotate(direction);

        if (distance < 0.8f)
        {
            HesitateMovement(baitPosition, direction);
        }
        else
        {
            fishPosition.position = Vector2.MoveTowards(currentFishPosition, baitPosition, moveSpeed * Time.deltaTime);
            hesitateTimer = 0;
        }

    }

    private void Rotate(Vector2 direction)
    {
        float targetAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Vector3 scale = transform.localScale;
        isFlipped = direction.x < 0;

        if (isFlipped)
        {
            scale.x = -Mathf.Abs(scale.x);
            targetAngle += 180f;
        }
        else if (!isFlipped) scale.x = Mathf.Abs(scale.x);

        transform.localScale = scale;
        transform.rotation = Quaternion.Euler(0, 0, targetAngle);
    }

    public void TakeDamage(Vector3 playerPosition)
    {
        hp--;

        Vector2 knockbackDirection = (transform.position - playerPosition).normalized;

        StopAllCoroutines();

        if (hp >= 1)
        {
            StartCoroutine(KnockbackCoroutine(knockbackDirection));
            return;
        }
        else if (hp <= 0)
        {
            isDead = true;
            knockbackPower = 25f;
            knockbackDuration = 2f;

            StartCoroutine(KnockbackCoroutine(knockbackDirection));

            return;
        }
    }

    private void Die()
    {
        if (spawnManager != null) spawnManager.OnFishDied(startPosition);

        Destroy(gameObject);
    }

    private IEnumerator KnockbackCoroutine(Vector2 direction)
    {
        float timer = 0f;

        isKnockback = true;

        while (timer < knockbackDuration)
        {
            timer += Time.deltaTime;

            transform.Translate(direction * knockbackPower * Time.deltaTime, Space.World);

            Rotate(bait.position - fishPosition.position);

            yield return null;
        }

        if (isDead)
        {
            Die();
        }
        else
        {
            yield return new WaitForSeconds(0.3f);
            isKnockback = false;
        }
    }

    private void HesitateMovement(Vector2 baitPosition, Vector2 direction)
    {
        hesitateTimer += Time.deltaTime * hesitateSpeed;

        float offset = Mathf.Sin(hesitateTimer) * hesitateDistance;

        Vector2 basePosition = baitPosition - (direction.normalized * 0.8f);
        Vector2 hesitatePosition = basePosition + (direction.normalized * offset);

        fishPosition.position = hesitatePosition;
    }
}
