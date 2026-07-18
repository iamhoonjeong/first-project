using UnityEngine;

public class Bait : MonoBehaviour
{
    [Header("Components")]
    private Rigidbody2D rigidbody;
    private LineRenderer line;
    private Camera mainCamera;

    [Header("Target Position")]
    [SerializeField] private float targetPosition;
    [SerializeField] private float dropSpeed = 8f;

    [Header("Floating")]
    [SerializeField] private float horizontalForce;
    [SerializeField] private float horizontalSpeed;
    [SerializeField] private float verticalForce;
    [SerializeField] private float verticalSpeed;
    [Range(0.01f, 1f)][SerializeField] private float twitchChance = 0.02f;
    private float twitchOffset = 0f;

    [Header("Line Settings")]
    [SerializeField] private float lineWidth = 0.05f;
    [SerializeField] private float curveStrength;
    [SerializeField] private int lineSegmentCount = 30;
    private float currentCurveOffset = 0f;

    [Header("Random X Position")]
    [Range(0f, 0.4f)][SerializeField] private float screenPaddingPercent = 0.15f;

    private Vector2 lineStartPosition;
    private Vector2 lineEndPosition;
    private float horizontalTimer;
    private float verticalTimer;
    private bool isFloating = false;

    private void Start()
    {
        rigidbody = GetComponent<Rigidbody2D>();
        line = GetComponent<LineRenderer>();
        mainCamera = Camera.main;

        InitialValuesSettings();
        InitialLineSettings();
    }

    private void Update()
    {
        UpdateTimers();
        DrawLine();
    }

    private void FixedUpdate()
    {
        BaitMovements();
    }

    private void UpdateTimers()
    {
        if (!isFloating) return;

        horizontalTimer += Time.deltaTime * horizontalSpeed;
        verticalTimer += Time.deltaTime * verticalSpeed;
    }

    private void BaitMovements()
    {
        Vector2 currentPosition = rigidbody.position;

        if (!isFloating)
            MovementWhileDropping(currentPosition);
        else
            MovementWhileFloating(currentPosition);
    }

    private void MovementWhileDropping(Vector2 currentPosition)
    {
        if (currentPosition.x != lineStartPosition.x)
            rigidbody.position = new Vector2(lineStartPosition.x, currentPosition.y);

        if (currentPosition.y > targetPosition)
            rigidbody.linearVelocity = Vector2.down * dropSpeed;

        if (currentPosition.y <= targetPosition)
        {
            isFloating = true;

            rigidbody.linearVelocity = Vector2.zero;
            rigidbody.position = new Vector2(lineStartPosition.x, targetPosition);

            lineEndPosition = rigidbody.position;

            horizontalTimer = Random.Range(0f, 100f);
            verticalTimer = Random.Range(0f, 100f);
        }
    }

    private void MovementWhileFloating(Vector2 currentPosition)
    {
        float waveX = Mathf.Sin(horizontalTimer * 0.5f) * 0.6f + (Mathf.PerlinNoise(horizontalTimer, 0f) * 2f - 1f) * 0.4f;

        if (Random.value < twitchChance)
            twitchOffset = Random.Range(-1f, 1f) * horizontalForce * 0.5f;

        twitchOffset = Mathf.Lerp(twitchOffset, 0f, Time.fixedDeltaTime * 3f);

        float distanceX = lineEndPosition.x - currentPosition.x;
        float targetVelocityX = (distanceX * 2f) + (waveX * horizontalForce) + twitchOffset;

        rigidbody.linearVelocity = new Vector2(targetVelocityX, 0f);

        float noiseY = Mathf.PerlinNoise(0f, verticalTimer) * 2f - 1f;
        float waveY = Mathf.Sin(verticalTimer) * 0.7f + noiseY * 0.3f;
        float targetYPosition = targetPosition + (waveY * verticalForce);

        if (currentPosition.y != targetYPosition)
            rigidbody.position = new Vector2(currentPosition.x, targetYPosition);

        float desiredOffset = -targetVelocityX * curveStrength * 0.2f;

        currentCurveOffset = Mathf.Lerp(currentCurveOffset, desiredOffset, Time.fixedDeltaTime * 5f);
    }

    private void DrawLine()
    {
        if (line == null) return;

        float lineStartPositionY = 2f;

        if (mainCamera != null)
            lineStartPositionY = mainCamera.ViewportToWorldPoint(new Vector3(0.5f, 1f, 0f)).y + 2f;

        Vector2 lineStartPoint = new Vector2(lineStartPosition.x, lineStartPositionY);
        Vector2 lineEndPoint = rigidbody.position;

        Vector2 middlePoint = Vector2.Lerp(lineStartPoint, lineEndPoint, 0.5f);
        Vector2 lineMiddlePoint = new Vector2(middlePoint.x + currentCurveOffset, middlePoint.y);

        if (!isFloating)
            lineMiddlePoint = middlePoint;

        for (int i = 0; i < lineSegmentCount; i++)
        {
            float progressRatio = (float)i / (lineSegmentCount - 1);

            float remainRatio = 1f - progressRatio;
            float endWeight = progressRatio * progressRatio;
            float startWeight = remainRatio * remainRatio;

            Vector2 point = (startWeight * lineStartPoint) + (2f * remainRatio * progressRatio * lineMiddlePoint) + (endWeight * lineEndPoint);
            line.SetPosition(i, point);
        }
    }

    private void InitialValuesSettings()
    {
        targetPosition = Random.Range(-3f, 3.5f);
        dropSpeed = Random.Range(9f, 17f);
        horizontalForce = Random.Range(0.5f, 1.5f);
        horizontalSpeed = Random.Range(0.8f, 2f);
        verticalForce = Random.Range(0.08f, 0.45f);
        verticalSpeed = Random.Range(0.8f, 2.5f);
        curveStrength = Random.Range(0.5f, 2f);
    }

    private void InitialLineSettings()
    {
        line.positionCount = lineSegmentCount;
        line.startWidth = line.endWidth = lineWidth;
        line.useWorldSpace = true;
    }

    public void InitBaitPosition(float spawnXPosition, float spawnYPosition)
    {
        if (rigidbody == null) rigidbody = GetComponent<Rigidbody2D>();

        transform.position = new Vector2(spawnXPosition, spawnYPosition);
        rigidbody.position = transform.position;

        lineStartPosition = rigidbody.position;
    }

    private void SetRandomXPosition()
    {
        float leftPadding = mainCamera.ViewportToWorldPoint(new Vector3(screenPaddingPercent, 0f, 0f)).x;
        float rightPadding = mainCamera.ViewportToWorldPoint(new Vector3(1f - screenPaddingPercent, 0f, 0f)).x;
        float randomXPosition = Random.Range(leftPadding, rightPadding);

        rigidbody.position = new Vector2(randomXPosition, transform.position.y);
    }
}