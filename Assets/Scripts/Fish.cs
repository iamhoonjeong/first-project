using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Fish : MonoBehaviour, IDamageable
{
    /*
    1. 동작
        1-1. 물체와 상호작용이 오래되면 붙잡혀 수면 위로 이동
    */
    [Header("Animator")]
    private SpriteRenderer sprite;
    [SerializeField] private Sprite[] fishImages;

    [Header("Idle")]
    private int idleDirection;
    [SerializeField] private float idleSwaySpeed = 2f;
    [SerializeField] private float idleSwayBounce = 0.5f;
    private float idleSwayOffset;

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

    private void Awake()
    {
        fishPosition = transform;
        sprite = GetComponentInChildren<SpriteRenderer>();
        sprite.sprite = fishImages[Random.Range(0, fishImages.Length)];

        idleSwayOffset = Random.Range(0f, 100f);
    }

    private void Start()
    {
        idleDirection = transform.position.x < GameManager.instance.screenCenter ? 1 : -1;

        Bait[] allBaits = FindObjectsByType<Bait>(FindObjectsInactive.Exclude);

        if (allBaits.Length > 0)
            bait = allBaits[Random.Range(0, allBaits.Length)].transform;
    }

    private void Update()
    {
        if (bait == null)
        {
            Idle();
            return;
        }

        if (isDead) return;
        if (isKnockback) return;

        MovingTowardsBait();
    }

    private void OnEnable()
    {
        BaitSpawner.OnBaitsSpawned += AssignRandomBait;
    }

    private void OnDisable()
    {
        BaitSpawner.OnBaitsSpawned -= AssignRandomBait;
    }

    private void AssignRandomBait(List<Transform> baitTransforms)
    {
        int baitsCount = baitTransforms.Count;
        bait = baitTransforms[Random.Range(0, baitsCount)];
    }

    private void Idle()
    {
        float positionX = transform.position.x + idleDirection * moveSpeed * Time.deltaTime;
        float positionY = transform.position.y + Mathf.Sin((Time.time + idleSwayOffset) * idleSwaySpeed) * idleSwayBounce * Time.deltaTime;

        transform.position = new Vector3(positionX, positionY, transform.position.z);
        transform.rotation = Quaternion.Euler(transform.eulerAngles.x, transform.eulerAngles.y, 0);
        transform.localScale = new Vector3(idleDirection, transform.localScale.y, transform.localScale.z);
    }

    private void MovingTowardsBait()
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
        }
        else if (hp <= 0)
        {
            isDead = true;
            knockbackPower = 25f;
            knockbackDuration = 2f;

            StartCoroutine(KnockbackCoroutine(knockbackDirection));
        }
    }

    private void Die()
    {
        Destroy(gameObject);
    }

    private IEnumerator KnockbackCoroutine(Vector2 direction)
    {
        float timer = 0;

        isKnockback = true;

        while (timer < knockbackDuration)
        {
            timer += Time.deltaTime;

            transform.Translate(direction * knockbackPower * Time.deltaTime, Space.World);

            if (bait != null)
                Rotate(bait.position - fishPosition.position);
            else
                Rotate(direction);

            yield return null;
        }

        if (isDead)
            Die();
        else
        {
            float randomWaitSeconds = Random.Range(0.1f, 0.8f);
            timer = 0;

            while (timer < randomWaitSeconds)
            {
                timer += Time.deltaTime;
                yield return null;
            }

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
