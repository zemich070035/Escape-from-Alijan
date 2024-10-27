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
    protected int FingerId;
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
        }
        else
        {
            TouchDist = new Vector2();
        }
    }

    private void OnEnable()
    {
        TouchSimulation.Enable();

        //EnhancedTouch.Touch.onFingerMove += OnFingerMove;
        EnhancedTouch.Touch.onFingerDown += OnFingerDown;
        EnhancedTouch.Touch.onFingerUp += OnFingerUp;
    }

    private void OnDisable()
    {
        TouchSimulation.Disable();

        //EnhancedTouch.Touch.onFingerMove -= OnFingerMove;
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
        Debug.Log(finger.index);

        if (EnhancedTouch.Touch.activeTouches[finger.index].screenPosition.x > Screen.currentResolution.width / 2 && Pressed == false)
        {
            CurrentFinger = finger;

            //Pressed = true;

            //FingerId = finger.index;
            //FingerOld = finger.screenPosition;

            //Debug.Log("New finger");
        }
    }

    public void OnFingerUp(Finger finger)
    {
        //Debug.Log(finger.index);
        //Debug.Log(finger == CurrentFinger);

        //Debug.Log(EnhancedTouch.Touch.activeTouches.Count);

        if (finger == CurrentFinger)
            Pressed = false;
        else
            FingerId = CurrentFinger.index;
    }

    public void OnFingerMove(Finger finger)
    {
        if (CurrentFinger == finger)
            Debug.Log("Moving!");
    }
}