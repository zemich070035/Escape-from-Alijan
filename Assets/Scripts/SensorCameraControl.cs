using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem.EnhancedTouch;
using EnhancedTouch = UnityEngine.InputSystem.EnhancedTouch;

public class SensorCameraControl : MonoBehaviour
{
    [HideInInspector] public Vector2 TouchDist;

    private bool isPressed;

    private Finger currentFinger;

    private Vector2 fingerOldPosition;

    private void Update()
    {
        if (!PlayerControl.keyboardControls)
            if (isPressed)
            {
                TouchDist = currentFinger.screenPosition - fingerOldPosition;
                fingerOldPosition = currentFinger.screenPosition;
            }
            else
            {
                TouchDist = new Vector2();
            }

        Debug.Log(isPressed);
    }

    private void OnFingerDown(Finger finger)
    {
        if (finger.screenPosition.x > Screen.width / 2 && isPressed == false)
        {
            isPressed = true;

            fingerOldPosition = finger.screenPosition;

            currentFinger = finger;
        }

        Debug.Log("New finger index: " + finger.index);
    }

    private void OnFingerUp(Finger finger)
    {
        if (finger == currentFinger)
        {
            isPressed = false;
        }
    }
    
    private void OnEnable()
    {
        TouchSimulation.Enable();

        EnhancedTouchSupport.Enable();

        EnhancedTouch.Touch.onFingerDown += OnFingerDown;
        EnhancedTouch.Touch.onFingerUp += OnFingerUp;
    }

    private void OnDisable()
    {
        TouchSimulation.Disable();

        EnhancedTouchSupport.Disable();

        EnhancedTouch.Touch.onFingerDown -= OnFingerDown;
        EnhancedTouch.Touch.onFingerUp -= OnFingerUp;
    }
}
