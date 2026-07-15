using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Manager")]
    private GameManager gameManager;

    [Header("Controllers")]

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

        HandleMovement();
        UpdateCharacterRotation();


        if (Input.GetKeyDown(KeyCode.Space) || CheckGamepadDash())
        {
            HandleDash();
        }

        if (CheckGamepadAttack())
        {
            Attack();
        }
    }

    private void HandleMovement()
    {
        Vector2 rawInput = gameManager.GetInputValue();
        Vector2 desiredMoveVector = Vector2.zero;

        if (rawInput.sqrMagnitude > 0.05f)
        {
            desiredMoveVector = rawInput.normalized;
            lastMoveDirection = desiredMoveVector;
        }
        else
        {
            rigidBody.linearVelocity = Vector2.zero;
        }

        Vector2 targetPosition = (Vector2)transform.position + desiredMoveVector * moveSpeed * Time.deltaTime;

        targetPosition.x = Mathf.Clamp(targetPosition.x, gameManager.minScreenBounds.x + characterPaddingX, gameManager.maxScreenBounds.x - characterPaddingX);
        targetPosition.y = Mathf.Clamp(targetPosition.y, gameManager.minScreenBounds.y + characterPaddingY, gameManager.maxScreenBounds.y - characterPaddingY);

        rigidBody.linearVelocity = Vector2.zero;
        transform.position = targetPosition;
    }

    private void UpdateCharacterRotation()
    {
        float targetAngle = Mathf.Atan2(lastMoveDirection.y, lastMoveDirection.x) * Mathf.Rad2Deg;

        Vector3 scale = transform.localScale;

        isFlipped = lastMoveDirection.x < 0 ? true : false;


        if (isFlipped)
        {
            scale.x = -Mathf.Abs(scale.x);
            targetAngle += 180f;
        }
        else if (!isFlipped)
        {
            scale.x = Mathf.Abs(scale.x);
        }

        transform.localScale = scale;

        transform.rotation = Quaternion.Euler(0, 0, targetAngle);
    }

    public void HandleDash()
    {
        if (!canDash || isDashing) return;
        StartCoroutine(DashRoutine());
    }

    private IEnumerator DashRoutine()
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

    private bool CheckGamepadDash()
    {
        if (gameManager.gamePad == null) return false;

        return gameManager.gamePad.buttonSouth.wasPressedThisFrame;
    }

    private bool CheckGamepadAttack()
    {

        if (gameManager.gamePad == null) return false;

        return gameManager.gamePad.buttonWest.wasPressedThisFrame;
    }

    public void Attack()
    {
        if (Time.time < NextAttackTime) return;
        if (hitBoxPosition == null) return;

        NextAttackTime = Time.time + attackCooldown;

        Vector2 attackPosition;
        if (isFlipped)
            attackPosition = (Vector2)transform.position + (-(Vector2)transform.right * hitBoxDistance);
        else
            attackPosition = (Vector2)transform.position + ((Vector2)transform.right * hitBoxDistance);

        float currentAngle = transform.eulerAngles.z;

        RaycastHit2D[] hits = Physics2D.BoxCastAll(attackPosition, hitBoxSize, currentAngle, Vector2.zero, 0, targetLayer);


        foreach (RaycastHit2D hit in hits)
        {

            if (hit.collider != null)
            {
                IDamageable damageable = hit.collider.GetComponent<IDamageable>();

                if (damageable != null)
                {
                    damageable.TakeDamage();
                }
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (hitBoxPosition == null) return;

        Gizmos.color = Color.red;
        Matrix4x4 rotationMatrix = Matrix4x4.TRS(hitBoxPosition.position, hitBoxPosition.rotation, Vector3.one);
        Vector3 relativePosition = isFlipped ? -Vector3.right * hitBoxDistance : Vector3.right * hitBoxDistance;
        Gizmos.matrix = rotationMatrix;

        Gizmos.DrawWireCube(relativePosition, new Vector3(hitBoxSize.x, hitBoxSize.y, 0.1f));
        Gizmos.matrix = Matrix4x4.identity;
    }

    [ContextMenu("Set dash values")]
    private void SetDashValues()
    {
        dashDurationSeconds = new WaitForSeconds(dashDuration);
        dashCooldownSeconds = new WaitForSeconds(dashCooldown);
    }
}
