using UnityEngine;

public class Fish : MonoBehaviour, IDamageable
{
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
        if (bait == null) bait = FindAnyObjectByType<Bait>().transform;

        respawnManager = RespawnManager.instance;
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

        if (direction != Vector2.zero) Rotate(direction);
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
