using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Fish : MonoBehaviour, IDamageable
{
    /*
    1. 동작
        1-1. 물체와 상호작용이 오래되면 붙잡혀 수면 위로 이동
    */
    [Header("Managers")]
    private SpawnManager spawnManager;

    [Header("Animator")]
    [SerializeField] private Sprite[] fishImages;
    private SpriteRenderer sprite;

    [Header("Visual")]
    [SerializeField] private GameObject noticeIcon;

    [Header("Idle")]
    [SerializeField] private float idleSwaySpeed = 2f;
    [SerializeField] private float idleSwayBounce = 0.5f;
    private int idleDirection;
    private float idleSwayOffset;

    [Header("Movement")]
    [SerializeField] public Transform bait;
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float hesitateSpeed = 3f;
    [SerializeField] private float hesitateDistance = 0.2f;
    [SerializeField] private float turnSpeed = 5f;
    private Transform fishPosition;
    private bool isMovingTowardsToBait;
    private bool isFlipped;
    private bool isDead;
    private float hesitateTimer = 0;
    private Vector2 currentMoveDirection;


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
        spawnManager = SpawnManager.instance;
        currentMoveDirection = new Vector2(idleDirection, 0);
        idleDirection = transform.position.x < GameManager.instance.screenCenter ? 1 : -1;
        Bait[] allBaits = FindObjectsByType<Bait>(FindObjectsInactive.Exclude);

        if (allBaits.Length > 0)
            bait = allBaits[Random.Range(0, allBaits.Length)].transform;

        if (spawnManager.isBaitSpawning)
        {
            noticeIcon.SetActive(true);
            isMovingTowardsToBait = false;
        }
        else
        {
            noticeIcon.SetActive(false);
            isMovingTowardsToBait = true;
        }
    }

    private void Update()
    {
        if (isDead) return;
        if (isKnockback) return;



        if (bait == null || !isMovingTowardsToBait)
        {
            Idle();

            return;
        }
        else if (isMovingTowardsToBait)
        {
            MovingTowardsToBait();
        }
    }

    private void OnEnable()
    {
        SpawnManager.OnBaitSpawnStarted += WhenBaitSpawnStarted;
        SpawnManager.OnBaitSpawnFinished += WhenBaitSpawnFinished;
        BaitSpawner.OnBaitsSpawned += WhenBaitSpawnCompleted;
    }

    private void OnDisable()
    {
        SpawnManager.OnBaitSpawnStarted -= WhenBaitSpawnStarted;
        SpawnManager.OnBaitSpawnFinished -= WhenBaitSpawnFinished;
        BaitSpawner.OnBaitsSpawned -= WhenBaitSpawnCompleted;
    }

    private void WhenBaitSpawnStarted()
    {
        noticeIcon.SetActive(true);
        isMovingTowardsToBait = false;
    }

    private void WhenBaitSpawnFinished()
    {
        noticeIcon.SetActive(false);
        isMovingTowardsToBait = true;
    }

    private void WhenBaitSpawnCompleted(List<Transform> baitTransforms)
    {
        int baitsCount = baitTransforms.Count;
        if (baitsCount > 0)
            bait = baitTransforms[Random.Range(0, baitsCount)];
    }

    private void Idle()
    {
        Vector2 targetIdleDirection = new Vector2(idleDirection, 0);
        currentMoveDirection = Vector2.Lerp(currentMoveDirection, targetIdleDirection, turnSpeed * Time.deltaTime);

        if (currentMoveDirection != Vector2.zero)
            Rotate(currentMoveDirection);

        float positionY = transform.position.y + Mathf.Sin((Time.time + idleSwayOffset) * idleSwaySpeed) * idleSwayBounce * Time.deltaTime;
        float positionX = transform.position.x + currentMoveDirection.x * moveSpeed * Time.deltaTime;

        transform.position = new Vector3(positionX, positionY, transform.position.z);
    }

    private void MovingTowardsToBait()
    {
        Vector2 currentFishPosition = fishPosition.position;
        Vector2 baitPosition = bait.position;
        Vector2 targetDirection = (baitPosition - currentFishPosition).normalized;

        float distance = Vector2.Distance(baitPosition, currentFishPosition);

        if (distance < 0.8f)
        {
            HesitateMovement(baitPosition, targetDirection);
        }
        else
        {
            currentMoveDirection = Vector2.Lerp(currentMoveDirection, targetDirection, turnSpeed * Time.deltaTime);

            if (currentMoveDirection != Vector2.zero)
                Rotate(currentMoveDirection);

            fishPosition.position += (Vector3)currentMoveDirection * moveSpeed * Time.deltaTime;
            hesitateTimer = 0;
        }
    }

    private void SetMovingTowardsToBait()
    {
        isMovingTowardsToBait = true;
        noticeIcon.SetActive(false);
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
