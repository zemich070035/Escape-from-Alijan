using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.UIElements;
using EnhancedTouch = UnityEngine.InputSystem.EnhancedTouch;

public class FixedTouchField : MonoBehaviour/*, IPointerDownHandler, IPointerUpHandler*/
{
    [HideInInspector]
    public Vector2 TouchDist;

    [HideInInspector]
    public Vector2 FingerOld;

    [HideInInspector]
    private int _fingerId;

    protected int FingerId
    {
        get
        {
            return _fingerId;
        }

        set
        {
            if (value < 0)
                _fingerId = 0;
            else
                _fingerId = value;
        }
    }
    [HideInInspector]
    public bool Pressed;
    [SerializeField]
    public Camera PlayerCamera;

    private void Awake()
    {
        EnhancedTouch.EnhancedTouchSupport.Enable();
    }

    void Update()
    {
        if (!PlayerControl.keyboardControls)
        {
            if (Pressed)
            {
                TouchDist = EnhancedTouch.Touch.activeTouches[FingerId].screenPosition - FingerOld;
                FingerOld = EnhancedTouch.Touch.activeTouches[FingerId].screenPosition;
            }
            else
            {
                TouchDist = new Vector2();
            }
        }
    }

    private void OnEnable()
    {
        TouchSimulation.Enable();

        EnhancedTouch.Touch.onFingerDown += OnFingerDown;
        EnhancedTouch.Touch.onFingerUp += OnFingerUp;
    }

    private void OnDisable()
    {
        TouchSimulation.Disable();

        EnhancedTouch.Touch.onFingerDown -= OnFingerDown;
        EnhancedTouch.Touch.onFingerUp -= OnFingerUp;
    }

    public void OnFingerDown(Finger finger)
    {
        if (EnhancedTouch.Touch.activeTouches[finger.index].screenPosition.x > Screen.currentResolution.width / 2 && Pressed == false)
        {
            Pressed = true;

            FingerId = finger.index;
            FingerOld = finger.screenPosition;
        }
    }

    public void OnFingerUp(Finger finger)
    {
        if (finger.index == FingerId)
            Pressed = false;
        else if (finger.index < FingerId)
            FingerId--;
    }
}