using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    [Header("Components")]
    public Camera mainCamera { get; private set; }

    [Header("Controllers")]
    public VariableJoystick joystick { get; private set; }
    public Gamepad gamepad { get; private set; }

    [Header("Screen")]
    public Vector2 minScreenBounds { get; private set; }
    public Vector2 maxScreenBounds { get; private set; }
    public float screenHeight { get; private set; }
    public float screenWidth { get; private set; }
    public float screenCenter { get; private set; }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            mainCamera = Camera.main;
            screenCenter = mainCamera.ViewportToWorldPoint(new Vector3(0.5f, 0, 0)).x;
            screenHeight = mainCamera.orthographicSize * 2f;
            screenWidth = screenHeight * mainCamera.aspect;

            CalculateScreenBounds();
            // DontDestroyOnLoad(gameObject);
        }
        else
            Destroy(gameObject);
    }

    private void OnEnable()
    {
        if (instance != this) return;

        SetFrameRate();

        InputSystem.onDeviceChange += OnDeviceChange;
        SceneManager.sceneLoaded += OnSceneLoaded;

        gamepad = Gamepad.current;
    }

    private void OnDisable()
    {
        if (instance != this) return;

        InputSystem.onDeviceChange -= OnDeviceChange;
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        CalculateScreenBounds();
        GetJoystickInfo();
    }

    private void OnDeviceChange(InputDevice device, InputDeviceChange change)
    {
        if (device is Gamepad)
            gamepad = (change == InputDeviceChange.Removed || change == InputDeviceChange.Disabled) ? null : Gamepad.current;
    }

    private void SetFrameRate()
    {
#if !UNITY_EDITOR && (UNITY_ANDROID || UNITY_IOS)
        QualitySettings.vSyncCount = 0;
        float frameRate = (float)Screen.currentResolution.refreshRateRatio.value;
        Application.targetFrameRate = frameRate > 0 ? Mathf.RoundToInt(frameRate) : 60;
#endif
    }

    private void CalculateScreenBounds()
    {
        Camera mainCamera = Camera.main;

        if (mainCamera == null) return;

        minScreenBounds = mainCamera.ViewportToWorldPoint(new Vector3(0, 0, transform.position.z));
        maxScreenBounds = mainCamera.ViewportToWorldPoint(new Vector3(1, 1, transform.position.z));
    }

    private void GetJoystickInfo()
    {
        joystick = FindAnyObjectByType<VariableJoystick>();
    }

    public Vector2 GetControllerValue()
    {
        Vector2 joystickInput = joystick != null ? joystick.Direction : Vector2.zero;
        Vector2 gamepadInput = gamepad != null ? gamepad.leftStick.ReadValue() : Vector2.zero;

        return gamepadInput.sqrMagnitude > joystickInput.sqrMagnitude ? gamepadInput : joystickInput;
    }

    public bool GamepadAttackButtonPressed()
    {
        if (gamepad == null) return false;

        return gamepad.buttonWest.wasPressedThisFrame;
    }

    public bool GamepadDashButtonPressed()
    {
        if (gamepad == null) return false;

        return gamepad.buttonSouth.wasPressedThisFrame;
    }

    public void TriggerVibration(float lowFrequency, float highFrequency, float duration)
    {
        if (gamepad == null) return;

        gamepad.SetMotorSpeeds(lowFrequency, highFrequency);
        StartCoroutine(StopVibration(duration, gamepad));

        // gameManager.TriggerVibration(0.3f, 0.1f, 0.15f); Usage example
    }

    private IEnumerator StopVibration(float duration, Gamepad gamepad)
    {
        yield return new WaitForSeconds(duration);

        gamepad?.ResetHaptics();
    }
}
