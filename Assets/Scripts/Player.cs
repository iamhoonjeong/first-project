using System.Collections;
using Unity.Cinemachine;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Manager")]
    private GameManager gameManager;

    [Header("Camera")]
    private CinemachineImpulseSource impulseSource;

    [Header("Movement")]
    private Rigidbody2D rigidbody;
    [SerializeField] private float moveSpeed = 5f;
    private bool isFlipped;
    private Vector2 moveInput;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 30f;
    [SerializeField] private float dashDuration = 0.1f;
    [SerializeField] private float dashCooldown = 0.3f;
    private WaitForSeconds dashDurationSeconds;
    private WaitForSeconds dashCooldownSeconds;
    private bool canDash = true;
    private bool isDashing = false;
    private Vector2 lastMoveDirection = Vector2.right;

    [Header("Attack")]
    [SerializeField] private Transform hitBoxPosition;
    [SerializeField] private float hitBoxDistance = 1f;
    [SerializeField] private Vector2 hitBoxSize = new Vector2(1f, 1f);
    [SerializeField] private LayerMask targetLayer;
    private float attackCooldown = 0.05f;
    private float nextAttackTime;

    [Header("Character size offset")]
    [SerializeField] private float characterPaddingX = 0.5f;
    [SerializeField] private float characterPaddingY = 0.5f;

    [Header("Particle System")]
    [SerializeField] private ParticleSystem bubbleParticle;
    [SerializeField] private float idleEmissionRateMinimum = 5f;
    [SerializeField] private float idleEmissionRateMaximum = 8f;
    [SerializeField] private float dashEmissionRateMinimum = 100f;
    [SerializeField] private float dashEmissionRateMaximum = 200f;

    private void Awake()
    {
        if (rigidbody == null) rigidbody = GetComponent<Rigidbody2D>();
        if (impulseSource == null) impulseSource = GetComponent<CinemachineImpulseSource>();

        SetBubbleEmission(idleEmissionRateMinimum, idleEmissionRateMaximum);
    }

    private void Start()
    {
        gameManager = GameManager.instance;
        SetDashValues();
    }

    private void Update()
    {
        if (isDashing) return;

        HandleInput();

        if (gameManager.GamepadDashButtonPressed())
            Dash();

        if (gameManager.GamepadAttackButtonPressed())
            Attack();
    }

    private void FixedUpdate()
    {
        if (isDashing) return;

        Move();
    }

    private void HandleInput()
    {
        Vector2 rawInput = gameManager.GetControllerValue();

        if (rawInput.sqrMagnitude > 0.05f)
        {
            moveInput = rawInput.normalized;

            if (Vector2.Distance(lastMoveDirection, moveInput) > 0.02f)
            {
                lastMoveDirection = moveInput;
                Rotate();
            }
        }
        else
            moveInput = Vector2.zero;
    }

    private void Move()
    {
        rigidbody.linearVelocity = moveInput * moveSpeed;

        Vector2 nextPosition = rigidbody.position + rigidbody.linearVelocity * Time.fixedDeltaTime;

        float clampedXPosition = Mathf.Clamp(nextPosition.x, gameManager.minScreenBounds.x + characterPaddingX, gameManager.maxScreenBounds.x - characterPaddingX);
        float clampedYPosition = Mathf.Clamp(nextPosition.y, gameManager.minScreenBounds.y + characterPaddingY, gameManager.maxScreenBounds.y - characterPaddingY);

        if (nextPosition.x != clampedXPosition || nextPosition.y != clampedYPosition)
        {
            rigidbody.linearVelocity = Vector2.zero;
            rigidbody.position = new Vector2(clampedXPosition, clampedYPosition);
        }
    }

    private void Rotate()
    {
        Vector3 scale = transform.localScale;

        bool shouldFlip = lastMoveDirection.x < -0.01f;

        if (shouldFlip && !isFlipped)
        {
            isFlipped = true;
            scale.x = -Mathf.Abs(scale.x);
            transform.localScale = scale;
        }
        else if (!shouldFlip && isFlipped)
        {
            isFlipped = false;
            scale.x = Mathf.Abs(scale.x);
            transform.localScale = scale;
        }


        float targetAngle = Mathf.Atan2(lastMoveDirection.y, lastMoveDirection.x) * Mathf.Rad2Deg;

        if (isFlipped)
            targetAngle += 180f;

        transform.rotation = Quaternion.Euler(0, 0, targetAngle);

        if (bubbleParticle != null)
        {
            bubbleParticle.transform.rotation = Quaternion.identity;
            Vector3 particleScale = bubbleParticle.transform.localScale;
            particleScale.x = isFlipped ? -1f : 1f;
            bubbleParticle.transform.localScale = particleScale;
        }
    }

    public void Dash()
    {
        if (!canDash || isDashing) return;


        StartCoroutine(DashCoroutine());

    }

    private IEnumerator DashCoroutine()
    {
        canDash = false;
        isDashing = true;
        SetBubbleEmission(dashEmissionRateMinimum, dashEmissionRateMaximum);

        rigidbody.linearVelocity = lastMoveDirection * dashSpeed;

        yield return dashDurationSeconds;

        rigidbody.linearVelocity = Vector2.zero;
        isDashing = false;

        yield return dashCooldownSeconds;

        canDash = true;
        SetBubbleEmission(idleEmissionRateMinimum, idleEmissionRateMaximum);
    }

    [ContextMenu("Set dash values")]
    private void SetDashValues()
    {
        dashDurationSeconds = new WaitForSeconds(dashDuration);
        dashCooldownSeconds = new WaitForSeconds(dashCooldown);
    }

    public void Attack()
    {
        if (hitBoxPosition == null) return;
        if (Time.time < nextAttackTime) return;

        nextAttackTime = Time.time + attackCooldown;
        float attackAngle = transform.eulerAngles.z;

        Vector2 attackDirection = isFlipped ?
            (Vector2)transform.position + (-(Vector2)transform.right * hitBoxDistance) :
            (Vector2)transform.position + ((Vector2)transform.right * hitBoxDistance);

        RaycastHit2D[] hits = Physics2D.BoxCastAll(attackDirection, hitBoxSize, attackAngle, Vector2.zero, 0, targetLayer);

        foreach (var hit in hits)
            hit.collider?.GetComponent<IDamageable>()?.TakeDamage(transform.position);

        impulseSource.GenerateImpulse(); // temp
    }

    public void SetBubbleEmission(float min, float max)
    {
        if (bubbleParticle == null) return;

        ParticleSystem.EmissionModule emission = bubbleParticle.emission;
        emission.rateOverTime = new ParticleSystem.MinMaxCurve(min, max);
    }

    private void OnDrawGizmosSelected()
    {
        if (hitBoxPosition == null) return;

        Matrix4x4 rotationMatrix = Matrix4x4.TRS(hitBoxPosition.position, hitBoxPosition.rotation, Vector3.one);
        Vector3 relativePosition = isFlipped ? -Vector3.right * hitBoxDistance : Vector3.right * hitBoxDistance;
        Gizmos.matrix = rotationMatrix;
        Gizmos.DrawWireCube(relativePosition, new Vector3(hitBoxSize.x, hitBoxSize.y, 0.1f));
        Gizmos.matrix = Matrix4x4.identity;
    }
}