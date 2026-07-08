using System;
using Mono.Cecil;
using UnityEditor.Callbacks;
using UnityEngine;

public class Player : MonoBehaviour
{
    [Header("Joystick")]
    private FixedJoystick joystick;

    [Header("Movement")]
    private Rigidbody2D rigidbody;
    [SerializeField] private float moveSpeed = 5f;
    [SerializeField] private Vector2 moveVelocity;

    [Header("Movement Area")]
    private float characterPaddingX = 0.5f;
    private float characterPaddingY = 0.5f;
    private Vector2 minScreenBounds;
    private Vector2 maxScreenBounds;

    private void Awake()
    {
        if (joystick == null)
            joystick = FindAnyObjectByType<FixedJoystick>();

        rigidbody = GetComponent<Rigidbody2D>();

        CalculateScreenBounds();
    }

    private void Update()
    {
        Vector2 input = new Vector2(joystick.Horizontal, joystick.Vertical);

        moveVelocity = input * moveSpeed;

        ClampPosition();
    }

    private void FixedUpdate()
    {
        rigidbody.linearVelocity = moveVelocity;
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
}
