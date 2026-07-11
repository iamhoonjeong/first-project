using System.Collections;
using UnityEngine;

public class Fish : MonoBehaviour, IDamageable
{
    [SerializeField] public Transform bait;
    [SerializeField] private float moveSpeed = 3f;
    private Vector2 startPosition;
    public int hp = 2;
    private RespawnManager respawnManager;

    private void Start()
    {
        respawnManager = RespawnManager.instance;
        print(bait.position);
        startPosition = new Vector2(transform.position.x, transform.position.y);
    }

    private void FixedUpdate()
    {
        if (bait == null) return;

        transform.position = Vector3.MoveTowards(transform.position, bait.position, moveSpeed * Time.fixedDeltaTime);

        Vector3 direction = bait.position - transform.position;

        if (direction != Vector3.zero)
        {
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0, 0, angle - 90);
        }
    }

    public void TakeDamage()
    {
        print($"hit remain:{hp}hp");
        hp--;

        if (hp <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        if (respawnManager != null)
        {
            print("????");
            respawnManager.OnFishDied(startPosition);
        }

        Destroy(gameObject);
    }
}
