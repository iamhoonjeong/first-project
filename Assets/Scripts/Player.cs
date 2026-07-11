using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Joystick")]
    private FixedJoystick joystick;
    private Gamepad currentGamepad;

    [Header("Movement")]
    private Rigidbody2D rb;
    [SerializeField] private float moveSpeed = 5f;
    private Vector2 moveVelocity;
    private bool isFlipped;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 30f;
    [SerializeField] private float dashCooldown = 0.5f;
    private Vector2 lastMoveDirection = Vector2.right;
    private float dashDuration = 0.1f;
    private bool canDash = true;
    private bool isDashing = false;
    private WaitForSeconds dashDurationWait;
    private WaitForSeconds dashCooldownWait;

    [Header("Movement Area")]
    private float characterPaddingX = 0.5f;
    private float characterPaddingY = 0.5f;
    private Vector2 minScreenBounds;
    private Vector2 maxScreenBounds;

    [Header("Attack")]
    [SerializeField] private Transform hitBoxPosition;
    [SerializeField] private float hitBoxDistance = 1f;
    [SerializeField] private Vector2 attackSize = new Vector2(1f, 1f);
    [SerializeField] private LayerMask targetLayer;
    private float NextAttackTime;
    private float attackCooldown = 0.05f;

    private void Awake()
    {
        SetFrameRate();
        CalculateScreenBounds();
        FindObjects();

        dashDurationWait = new WaitForSeconds(dashDuration);
        dashCooldownWait = new WaitForSeconds(dashCooldown);

        InputSystem.onDeviceChange += OnDeviceChange;
        currentGamepad = Gamepad.current;
    }

    private void Update()
    {

        if (isDashing) return;

        HandleMovement();
        UpdateCharacterRotation();


        ClampPosition();


        if (Input.GetKeyDown(KeyCode.Space) || CheckGamepadDash())
        {
            HandleDash();
        }

        if (CheckGamepadAttack())
        {
            Attack();
        }
    }

    private void FindObjects()
    {
        if (joystick == null) joystick = FindAnyObjectByType<FixedJoystick>();
        if (rb == null) rb = GetComponent<Rigidbody2D>();
    }

    private void CalculateScreenBounds()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null) return;

        minScreenBounds = mainCamera.ViewportToWorldPoint(new Vector3(0, 0, transform.position.z));
        maxScreenBounds = mainCamera.ViewportToWorldPoint(new Vector3(1, 1, transform.position.z));
    }
    private void OnDestroy()
    {
        // 메모리 누수 방지를 위해 오브젝트가 파괴될 때 이벤트 해제
        InputSystem.onDeviceChange -= OnDeviceChange;
    }

    private void OnDeviceChange(InputDevice device, InputDeviceChange change)
    {
        if (device is Gamepad)
        {
            currentGamepad = Gamepad.current;
        }
    }

    private void ClampPosition()
    {
    }

    private void SetFrameRate()
    {
#if !UNITY_EDITOR && (UNITY_ANDROID || UNITY_IOS)
        QualitySettings.vSyncCount = 0; 
        int mobileRefreshRate = Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value);
        Application.targetFrameRate = mobileRefreshRate > 0 ? mobileRefreshRate : 60;
#else
        // [핵심 수정] 에디터 환경에서는 수직동기화를 켜고 프레임 제한을 풀어 
        // 엔진 내부 타이밍 루프와의 충돌로 인한 시간 경과성 프레임 드랍을 막습니다.
        QualitySettings.vSyncCount = 1;
        Application.targetFrameRate = -1;
#endif
    }

    private void HandleMovement()
    {
        Vector2 gamepadInput = Vector2.zero;
        Vector2 joystickInput = Vector2.zero;

        if (currentGamepad != null)
            gamepadInput = currentGamepad.leftStick.ReadValue();

        if (joystick != null)
            joystickInput = new Vector2(joystick.Horizontal, joystick.Vertical);

        Vector2 rawInput = gamepadInput.sqrMagnitude > joystickInput.sqrMagnitude ? gamepadInput : joystickInput;
        Vector2 desiredMoveVector = Vector2.zero;

        if (rawInput.sqrMagnitude > 0.05f)
        {
            desiredMoveVector = rawInput.normalized;
            lastMoveDirection = desiredMoveVector;
        }
        else
        {
            moveVelocity = Vector2.zero;
        }

        Vector2 targetPosition = (Vector2)transform.position + desiredMoveVector * moveSpeed * Time.deltaTime;

        targetPosition.x = Mathf.Clamp(targetPosition.x, minScreenBounds.x + characterPaddingX, maxScreenBounds.x - characterPaddingX);
        targetPosition.y = Mathf.Clamp(targetPosition.y, minScreenBounds.y + characterPaddingY, maxScreenBounds.y - characterPaddingY);

        rb.linearVelocity = Vector2.zero;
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

        // 관성이 끊기는 느낌을 없애기 위해 물리 속도로 직접 제어
        rb.linearVelocity = lastMoveDirection * dashSpeed;

        yield return dashDurationWait;
        rb.linearVelocity = Vector2.zero;
        isDashing = false;

        yield return dashCooldownWait;
        canDash = true;
    }

    private bool CheckGamepadDash()
    {
        if (currentGamepad == null) return false;

        return currentGamepad.buttonSouth.wasPressedThisFrame;
    }

    private bool CheckGamepadAttack()
    {

        if (currentGamepad == null) return false;

        return currentGamepad.buttonWest.wasPressedThisFrame;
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

        RaycastHit2D[] hits = Physics2D.BoxCastAll(attackPosition, attackSize, currentAngle, Vector2.zero, 0, targetLayer);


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

        Gizmos.DrawWireCube(relativePosition, new Vector3(attackSize.x, attackSize.y, 0.1f));
        Gizmos.matrix = Matrix4x4.identity;
    }
}
