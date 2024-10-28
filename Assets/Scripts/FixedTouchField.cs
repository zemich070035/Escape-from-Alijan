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
    //[SerializeField]
    //public TextMeshProUGUI FingerIdText;
    //[SerializeField]
    //public TextMeshProUGUI FingerOldText;
    //[SerializeField]
    //public TextMeshProUGUI ActiveFingersText;
    //[SerializeField]
    //public TextMeshProUGUI ActiveTouchesText;
    [HideInInspector]
    public Finger CurrentFinger;
    private EnhancedTouch.Touch[] activeTouches;

    private void Awake()
    {
        EnhancedTouch.EnhancedTouchSupport.Enable();
    }

    void Update()
    {
        if (Pressed)
        {
            TouchDist = EnhancedTouch.Touch.activeTouches[FingerId].screenPosition - FingerOld;
            FingerOld = EnhancedTouch.Touch.activeTouches[FingerId].screenPosition;

            Debug.Log(EnhancedTouch.Touch.activeTouches.Count);
            Debug.Log(FingerId);

            //Debug.Log(FingerId);
        }
        else
        {
            TouchDist = new Vector2();
        }
    }

    private void OnEnable()
    {
        TouchSimulation.Enable();

        EnhancedTouch.Touch.onFingerMove += OnFingerMove;
        EnhancedTouch.Touch.onFingerDown += OnFingerDown;
        EnhancedTouch.Touch.onFingerUp += OnFingerUp;
    }

    private void OnDisable()
    {
        TouchSimulation.Disable();

        EnhancedTouch.Touch.onFingerMove -= OnFingerMove;
        EnhancedTouch.Touch.onFingerDown -= OnFingerDown;
        EnhancedTouch.Touch.onFingerUp -= OnFingerUp;
    }

    //public void OnPointerDown(PointerEventData eventData)
    //{
    //    Pressed = true;

    //    FingerIsOnScreen = true;
    //}

    //public void OnPointerUp(PointerEventData eventData)
    //{
    //    Pressed = false;
    //}

    public void OnFingerDown(Finger finger)
    {
        if (EnhancedTouch.Touch.activeTouches[finger.index].screenPosition.x > Screen.currentResolution.width / 2 && Pressed == false)
        {
            CurrentFinger = finger;

            Pressed = true;

            FingerId = finger.index;
            FingerOld = finger.screenPosition;
        }
        //else if (finger.index == FingerId && Pressed == true)

        Debug.Log("Downing finger: " + finger.index);
        Debug.Log("Active touches: " + EnhancedTouch.Touch.activeTouches.Count);
    }

    public void OnFingerUp(Finger finger)
    {
        //Debug.Log(EnhancedTouch.Touch.activeTouches.Count);

        if (finger.index == FingerId)
            Pressed = false;
        else if (finger.index < FingerId)
        {
            FingerId--;
        }
        
        Debug.Log("Upping finger: " + finger.index);
        Debug.Log("FingerId: " + FingerId);
        Debug.Log("Active Touches: " + EnhancedTouch.Touch.activeTouches.Count);
    }

    public void OnFingerMove(Finger finger)
    {
        //if (CurrentFinger == finger)
            //Debug.Log("Moving!");
    }
}