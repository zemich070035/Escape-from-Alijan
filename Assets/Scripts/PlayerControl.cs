using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class PlayerControl : MonoBehaviour
{
    public static ItemTypes CurrentItemType;
    private static Item _currentItem;
    public static Item CurrentItem
    {
        get
        {
            return _currentItem;
        }

        set
        {
            if (value == null)
            {
                var tempColor = dropButton.color;
                tempColor.a = 0f;
                dropButton.color = tempColor;

                dropButton.GetComponentInChildren<TextMeshProUGUI>().color = tempColor;
            }
            else
            {
                var tempColor = dropButton.color;
                tempColor.a = 1f;
                dropButton.color = tempColor;

                dropButton.GetComponentInChildren<TextMeshProUGUI>().color = Color.black;
            }
            
            _currentItem = value;
        }
    }
    public static string CurrentItemName()
    {
        if (CurrentItem != null)
            return CurrentItem.guiName;
        else
            return "Пустые Руки";
    }

    public static bool blocked = false;
    
    private CharacterController controller;
    [SerializeField] private Joystick joystick;
    [SerializeField] private bool _keyboardControls;
    public static bool keyboardControls;

    private float currentSpeed;
    private float crouchSpeed;
    [SerializeField] private float normalSpeed;
    [SerializeField] private float toCrouchSpeed;
    [SerializeField] private float crouchSpeedMultiplier;

    [SerializeField] private float normalHeight;
    [SerializeField] private float crouchHeight;
    [SerializeField] private UnityEngine.UI.Image dropButtonInInspector;
    [SerializeField] private static UnityEngine.UI.Image dropButton;
    
    private float horizontalInput;
    private float verticalInput;

    [HideInInspector] public bool crouching = false;

    private void Awake()
    {
        keyboardControls = _keyboardControls;
    }

    private void Start()
    {
        //if (keyboardControls)
        //    Cursor.lockState = CursorLockMode.Locked;
        
        dropButton = dropButtonInInspector;
        
        var tempColor = dropButton.color;
        tempColor.a = 0f;
        dropButton.color = tempColor;

        dropButton.GetComponentInChildren<TextMeshProUGUI>().color = tempColor;

        CurrentItemType = ItemTypes.None;
        
        controller = GetComponent<CharacterController>();

        crouchSpeed = normalSpeed * crouchSpeedMultiplier;
    }

    private void Update()
    {
        if (!blocked && !GameManager.GamePaused)
        {
            if (keyboardControls)
            {
                if (Input.GetKeyDown(KeyCode.C))
                    Crouch();

                if (Input.GetKeyDown(KeyCode.G))
                    CurrentItem?.Drop();
            }

            if (crouching)
            {
                controller.height = controller.height - toCrouchSpeed * Time.deltaTime;
                if (controller.height <= crouchHeight)
                    controller.height = crouchHeight;

                currentSpeed = crouchSpeed;
            }
            else
            {
                if (controller.height < normalHeight)
                    controller.height = controller.height + toCrouchSpeed * Time.deltaTime;

                if (controller.height >= normalHeight)
                    controller.height = normalHeight;

                currentSpeed = normalSpeed;
            }

            if (keyboardControls)
            {
                horizontalInput = Input.GetAxis("Horizontal");
                verticalInput = Input.GetAxis("Vertical");

                Vector3 moveDirection = transform.forward * verticalInput + transform.right * horizontalInput;

                controller.Move(new Vector3(moveDirection.x * currentSpeed * Time.deltaTime, Physics.gravity.y * Time.deltaTime, moveDirection.z * currentSpeed * Time.deltaTime));
            }
            else
            {
                Vector3 moveDirection = transform.forward * joystick.Direction.y + transform.right * joystick.Direction.x;
                
                controller.Move(new Vector3(moveDirection.x * currentSpeed * Time.deltaTime, Physics.gravity.y * Time.deltaTime, moveDirection.z * currentSpeed * Time.deltaTime));
            }
        }
    }

    public void Crouch()
    {
        if (!crouching) crouching = true;
        else if (crouching && !Physics.Raycast(transform.position + new Vector3(0f, controller.height / 2, 0f), Vector3.up, 1f, 1 << 6))
            crouching = false;
    }

    public static void DropItem()
    {
        CurrentItem?.Drop();
    }
}
