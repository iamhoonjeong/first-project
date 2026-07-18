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
    private RespawnManager respawnManager;

    [Header("Movement")]
    private Transform fishPosition;
    [SerializeField] public Transform bait;
    [SerializeField] private float moveSpeed = 3f;
    private bool isFlipped;

    [Header("Animator")]
    private SpriteRenderer sprite;
    [SerializeField] private Sprite[] fishImages;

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

        respawnManager = RespawnManager.instance;
    }

    private void OnEnable()
    {
        RespawnManager.OnBaitsSpawned += AssignRandomBait;
    }

    private void OnDisable()
    {
        RespawnManager.OnBaitsSpawned -= AssignRandomBait;
    }
    private void AssignRandomBait(Transform baitA, Transform baitB)
    {
        bait = (Random.value < 0.5f) ? baitA : baitB;
    }

    private void Update()
    {
        if (bait == null) return;

        Move();
    }

    private void Move()
    {
        Vector2 currentFishPosition = fishPosition.position;
        Vector2 baitPosition = bait.position;
        Vector2 direction = baitPosition - currentFishPosition;
        fishPosition.position = Vector2.MoveTowards(currentFishPosition, baitPosition, moveSpeed * Time.deltaTime);

        float distance = Vector2.Distance(baitPosition, currentFishPosition);

        if (distance < 0.8f)
            fishPosition.position = currentFishPosition;

        if (direction != Vector2.zero)
            Rotate(direction);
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

    public void TakeDamage()
    {
        hp--;

        if (hp <= 0) Die();
    }

    private void Die()
    {
        if (respawnManager != null) respawnManager.OnFishDied(startPosition);

        Destroy(gameObject);
    }
}
