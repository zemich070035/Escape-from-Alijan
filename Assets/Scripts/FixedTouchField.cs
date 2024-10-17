using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.EnhancedTouch;
using UnityEngine.UIElements;
using EnhancedTouch = UnityEngine.InputSystem.EnhancedTouch;

public class FixedTouchField : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
{
    private MouseInputs inputs;
    
    [HideInInspector]
    public Vector2 TouchDist;
    [HideInInspector]
    public Vector2 PointerOld;
    [HideInInspector]
    protected int PointerId;
    [HideInInspector]
    public bool Pressed;
    [HideInInspector]
    public Finger CurrentFinger;

    private void Awake()
    {
        EnhancedTouch.EnhancedTouchSupport.Enable();
        
        inputs = new MouseInputs();
    }

    void Update()
    {
        if (Pressed)
        {
            var activeFingers = EnhancedTouch.Touch.activeFingers;
            
            if (PointerId >= 0 && PointerId < EnhancedTouch.Touch.activeFingers.Count)
            {
                TouchDist = EnhancedTouch.Touch.activeFingers[PointerId].screenPosition - PointerOld;
                PointerOld = EnhancedTouch.Touch.activeFingers[PointerId].screenPosition;
            }
            else
            {
                TouchDist = EnhancedTouch.Touch.activeFingers[PointerId].screenPosition - PointerOld;
                PointerOld = EnhancedTouch.Touch.activeFingers[PointerId].screenPosition;
            }
        }
        else
        {
            TouchDist = new Vector2();
        }

        //if (Pressed)
        //{
        //    TouchDist = inputs.Inputs.TouchDelta.ReadValue<Vector2>();
        //}
        //else
        //{
        //    TouchDist = new Vector2();
        //}

        Debug.Log(Pressed);
        Debug.Log(TouchDist);
    }

    private void OnEnable()
    {
        TouchSimulation.Enable();

        EnhancedTouch.Touch.onFingerDown += OnFingerDown;

        inputs.Enable();
    }

    private void OnDisable()
    {
        TouchSimulation.Disable();

        EnhancedTouch.Touch.onFingerDown -= OnFingerDown;

        inputs.Disable();
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        Pressed = true;
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        Pressed = false;

        CurrentFinger = null;
    }

    public void OnFingerDown(Finger finger)
    {
        if (finger != CurrentFinger)
        {
            PointerId = finger.index;
            PointerOld = finger.screenPosition;

            CurrentFinger = finger;

            Debug.Log("New finger");
        }
    }
}
