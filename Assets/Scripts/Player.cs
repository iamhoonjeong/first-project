using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class Player : MonoBehaviour
{
    [Header("Joystick")]
    private FixedJoystick joystick;

    [Header("Movement")]
    private Rigidbody2D rigidbody;
    [SerializeField] private float moveSpeed = 5f;
    private Vector2 moveVelocity;

    [Header("Dash")]
    [SerializeField] private float dashSpeed = 30f;
    [SerializeField] private float dashCooldown = 0.5f;
    private Vector2 lastMoveDirection;
    private float dashDuration = 0.1f;
    private bool canDash = true;
    private bool isDashing = false;

    [Header("Movement Area")]
    private float characterPaddingX = 0.5f;
    private float characterPaddingY = 0.5f;
    private Vector2 minScreenBounds;
    private Vector2 maxScreenBounds;

    private void Awake()
    {
        SetFrameRate();
        CalculateScreenBounds();
        FindObjects();
    }

    private void Update()
    {
        if (isDashing) return;

        HandleMovement();
        ClampPosition();

        if (Input.GetKeyDown(KeyCode.Space) || CheckGamepadDash())
        {
            HandleDash();
        }
    }

    private void FixedUpdate()
    {
        if (isDashing) return;

        rigidbody.linearVelocity = moveVelocity;
    }

    private void FindObjects()
    {
        if (joystick == null) joystick = FindAnyObjectByType<FixedJoystick>();
        if (rigidbody == null) rigidbody = GetComponent<Rigidbody2D>();
    }

    private void CalculateScreenBounds()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null) return;

        minScreenBounds = mainCamera.ViewportToWorldPoint(new Vector3(0, 0, transform.position.z));
        maxScreenBounds = mainCamera.ViewportToWorldPoint(new Vector3(1, 1, transform.position.z));
    }

    private void ClampPosition()
    {
        Vector3 currentPosition = transform.position;
        currentPosition.x = Mathf.Clamp(currentPosition.x, minScreenBounds.x + characterPaddingX, maxScreenBounds.x - characterPaddingX);
        currentPosition.y = Mathf.Clamp(currentPosition.y, minScreenBounds.y + characterPaddingY, maxScreenBounds.y - characterPaddingY);
        transform.position = currentPosition;
    }

    private void SetFrameRate()
    {
        int deviceRefreshRate = Mathf.RoundToInt((float)Screen.currentResolution.refreshRateRatio.value);
        Application.targetFrameRate = deviceRefreshRate > 0 ? deviceRefreshRate : 60;
        QualitySettings.vSyncCount = 0;
    }

    private void HandleMovement()
    {
        Vector2 gamepadInput = Vector2.zero;
        Vector2 joystickInput = Vector2.zero;

        if (Gamepad.current != null)
            gamepadInput = Gamepad.current.leftStick.ReadValue();

        if (joystick != null)
            joystickInput = new Vector2(joystick.Horizontal, joystick.Vertical);

        Vector2 rawInput = gamepadInput.sqrMagnitude > joystickInput.sqrMagnitude ? gamepadInput : joystickInput;

        if (rawInput.sqrMagnitude > 0.05f)
        {
            Vector2 normalizedInput = rawInput.normalized;
            moveVelocity = normalizedInput * moveSpeed;
            lastMoveDirection = normalizedInput;
        }
        else
        {
            moveVelocity = Vector2.zero;
        }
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

        rigidbody.linearVelocity = Vector2.zero;
        rigidbody.AddForce(lastMoveDirection * dashSpeed, ForceMode2D.Impulse);

        yield return new WaitForSeconds(dashDuration);
        isDashing = false;

        yield return new WaitForSeconds(dashCooldown);
        canDash = true;
    }

    private bool CheckGamepadDash()
    {
        if (Gamepad.current == null) return false;

        return Gamepad.current.buttonEast.wasPressedThisFrame;
    }
}
