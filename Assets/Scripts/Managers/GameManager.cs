using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    public static GameManager instance { get; private set; }

    [Header("Controllers")]
    public FixedJoystick joystick { get; private set; }
    public Gamepad gamePad { get; private set; }

    [Header("Screen")]
    public Vector2 minScreenBounds { get; private set; }
    public Vector2 maxScreenBounds { get; private set; }

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            CalculateScreenBounds();
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void OnEnable()
    {
        if (instance != this) return;

        SetFrameRate();
        SceneManager.sceneLoaded += OnSceneLoaded;
        InputSystem.onDeviceChange += OnDeviceChange;
        gamePad = Gamepad.current;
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
        FindJoystickInScene();
    }

    private void OnDeviceChange(InputDevice device, InputDeviceChange change)
    {
        if (device is Gamepad)
            gamePad = (change == InputDeviceChange.Removed || change == InputDeviceChange.Disabled) ? null : Gamepad.current;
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

    private void FindJoystickInScene()
    {
        joystick = FindAnyObjectByType<FixedJoystick>();
    }

    public Vector2 GetInputValue()
    {
        Vector2 gamepadInput = gamePad != null ? gamePad.leftStick.ReadValue() : Vector2.zero;
        Vector2 joystickInput = joystick != null ? joystick.Direction : Vector2.zero;

        return gamepadInput.sqrMagnitude > joystickInput.sqrMagnitude ? gamepadInput : joystickInput;
    }
}
