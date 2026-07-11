using UnityEngine;

public class Fish : MonoBehaviour, IDamageable
{
    [Header("Components")]
    private RespawnManager respawnManager;

    [Header("Movement")]
    private Transform myTransform;
    [SerializeField] public Transform bait;
    [SerializeField] private float moveSpeed = 3f;

    private int hp = 2;

    private Vector2 startPosition; // temp

    private void Awake()
    {
        myTransform = transform;
    }

    private void Start()
    {
        respawnManager = RespawnManager.instance;
        startPosition = (Vector2)transform.position; // temp
    }

    private void Update()
    {
        if (bait == null) return;
        Movement();
    }

    private void Movement()
    {
        Vector3 currentPosition = myTransform.position;
        Vector3 targetPosition = bait.position;

        myTransform.position = Vector2.MoveTowards(currentPosition, targetPosition, moveSpeed * Time.deltaTime);

        Vector2 direction = targetPosition - currentPosition;

        if (direction != Vector2.zero)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            myTransform.rotation = Quaternion.Euler(0, 0, angle - 90);
        }
    }

    public void TakeDamage()
    {
        hp--;

        if (hp <= 0)
            Die();
    }

    private void Die()
    {
        if (respawnManager != null)
            respawnManager.OnFishDied(startPosition);

        Destroy(gameObject);
    }
}
