using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.EventSystems;

public class VariableJoystick : Joystick
{
    public float MoveThreshold { get { return moveThreshold; } set { moveThreshold = Mathf.Abs(value); } }

    [SerializeField] private float moveThreshold = 1;
    [SerializeField] private JoystickType joystickType = JoystickType.Fixed;

    [Header("Customs")]
    private Canvas rootCanvas;
    private RectTransform canvasTransform; // custom
    private RectTransform rectTransform; // custom
    private JoystickBackground joystickBackground; // custom
    private Vector2 initialPosition; // custom

    private Vector2 fixedPosition = Vector2.zero;

    public void SetMode(JoystickType joystickType)
    {
        this.joystickType = joystickType;
        if (joystickType == JoystickType.Fixed)
        {
            background.anchoredPosition = fixedPosition;
            background.gameObject.SetActive(true);
        }
        else
            background.gameObject.SetActive(true); // custom
    }

    private void Awake() // custom
    { // custom
        if (rootCanvas == null) // custom
        {
            rootCanvas = GetComponentInParent<Canvas>(); // custom
            canvasTransform = rootCanvas.GetComponent<RectTransform>(); // custom
        }

        if (rectTransform == null) // custom
            rectTransform = GetComponent<RectTransform>(); // custom

        if (joystickBackground == null) // custom
            joystickBackground = GetComponentInChildren<JoystickBackground>(); // custom
    } // custom

    protected override void Start()
    {
        base.Start();
        fixedPosition = background.anchoredPosition;

        rectTransform.sizeDelta = new Vector2(canvasTransform.sizeDelta.x, canvasTransform.sizeDelta.y); // custom
        rectTransform.sizeDelta = new Vector2(rectTransform.sizeDelta.x / 2, rectTransform.sizeDelta.y / 2); // custom
        initialPosition = joystickBackground.transform.position; // custom

        SetMode(joystickType);
    }

    public override void OnPointerDown(PointerEventData eventData)
    {
        if (joystickType != JoystickType.Fixed)
        {
            background.anchoredPosition = ScreenPointToAnchoredPosition(eventData.position);
            background.gameObject.SetActive(true);
        }
        base.OnPointerDown(eventData);
    }

    public override void OnPointerUp(PointerEventData eventData)
    {
        if (joystickType != JoystickType.Fixed)
        {
            background.gameObject.SetActive(true); // custom
            background.anchoredPosition = ScreenPointToAnchoredPosition(initialPosition); // custom
        }
        base.OnPointerUp(eventData);
    }

    protected override void HandleInput(float magnitude, Vector2 normalised, Vector2 radius, Camera cam)
    {
        if (joystickType == JoystickType.Dynamic && magnitude > moveThreshold)
        {
            Vector2 difference = normalised * (magnitude - moveThreshold) * radius;
            background.anchoredPosition += difference;
        }
        base.HandleInput(magnitude, normalised, radius, cam);
    }
}

public enum JoystickType { Fixed, Floating, Dynamic }