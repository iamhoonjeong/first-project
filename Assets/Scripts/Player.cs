using System.Collections;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Manager")]
    private GameManager gameManager;

    [Header("Movement")]
    private Rigidbody2D rigidBody;
    [SerializeField] private float moveSpeed = 5f;
    private bool isFlipped;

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
    private float NextAttackTime;

    [Header("Character size offset")]
    private float characterPaddingX = 0.5f;
    private float characterPaddingY = 0.5f;

    private void Awake()
    {
        if (rigidBody == null) rigidBody = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        gameManager = GameManager.instance;
        SetDashValues();
    }

    private void Update()
    {
        if (isDashing) return;

        Move();
        // Rotate();


        if (gameManager.GamepadDashPressed())
            Dash();

        if (gameManager.GamepadAttackPressed())
            Attack();
    }

    private void Move()
    {
        Vector2 rawInput = gameManager.GetControllerValue();
        Vector2 movingVector = Vector2.zero;

        if (rawInput.sqrMagnitude > 0.05f)
        {
            movingVector = rawInput.normalized;
            lastMoveDirection = movingVector;

            rigidBody.linearVelocity = movingVector * moveSpeed;
        }
        else
            rigidBody.linearVelocity = Vector2.zero;

        Vector2 currentPosition = rigidBody.position;

        float clampedX = Mathf.Clamp(currentPosition.x, gameManager.minScreenBounds.x + characterPaddingX, gameManager.maxScreenBounds.x - characterPaddingX);
        float clampedY = Mathf.Clamp(currentPosition.y, gameManager.minScreenBounds.y + characterPaddingY, gameManager.maxScreenBounds.y - characterPaddingY);

        if (currentPosition.x != clampedX || currentPosition.y != clampedY)
            rigidBody.position = new Vector2(clampedX, clampedY);

        Rotate();
    }

    private void Rotate()
    {
        float targetAngle = Mathf.Atan2(lastMoveDirection.y, lastMoveDirection.x) * Mathf.Rad2Deg;
        Vector3 scale = transform.localScale;
        isFlipped = lastMoveDirection.x < 0;

        if (isFlipped)
        {
            scale.x = -Mathf.Abs(scale.x);
            targetAngle += 180f;
        }
        else if (!isFlipped) scale.x = Mathf.Abs(scale.x);

        transform.localScale = scale;
        transform.rotation = Quaternion.Euler(0, 0, targetAngle);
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

        rigidBody.linearVelocity = lastMoveDirection * dashSpeed;

        yield return dashDurationSeconds;
        rigidBody.linearVelocity = Vector2.zero;
        isDashing = false;

        yield return dashCooldownSeconds;
        canDash = true;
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
        if (Time.time < NextAttackTime) return;

        NextAttackTime = Time.time + attackCooldown;
        Vector2 attackDirection;
        float attackAngle = transform.eulerAngles.z;

        attackDirection = isFlipped ?
        (Vector2)transform.position + (-(Vector2)transform.right * hitBoxDistance) :
        (Vector2)transform.position + ((Vector2)transform.right * hitBoxDistance);

        RaycastHit2D[] hits = Physics2D.BoxCastAll(attackDirection, hitBoxSize, attackAngle, Vector2.zero, 0, targetLayer);

        foreach (var hit in hits)
            hit.collider?.GetComponent<IDamageable>()?.TakeDamage();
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
