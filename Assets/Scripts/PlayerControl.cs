using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    public static ItemTypes CurrentItemType;
    public static Item CurrentItem;

    public static bool blocked = false;
    
    private CharacterController controller;

    private float currentSpeed;
    [SerializeField] private float normalSpeed;
    private float crouchSpeed;
    [SerializeField] private float toCrouchSpeed;
    [SerializeField] private float crouchSpeedMultiplier;

    [SerializeField] private float normalHeight;
    [SerializeField] private float crouchHeight;
    
    private float horizontalInput;
    private float verticalInput;

    private bool crouching = false;

    private Ray checkSpaceUponRay;

    private void Start()
    {
        CurrentItemType = ItemTypes.None;
        
        controller = GetComponent<CharacterController>();

        crouchSpeed = normalSpeed * crouchSpeedMultiplier;

        checkSpaceUponRay = new Ray(transform.position + new Vector3(0f, controller.height / 2, 0f), Vector3.up);
    }

    private void Update()
    {
        if (!blocked)
        {
            if (Input.GetKeyDown(KeyCode.C))
                if (!crouching) crouching = true;
                else if (!Physics.Raycast(checkSpaceUponRay, 0.2f, 1 << 6))
                    crouching = false;

            if (Input.GetKeyDown(KeyCode.G))
                CurrentItem?.Drop();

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

            horizontalInput = Input.GetAxis("Horizontal");
            verticalInput = Input.GetAxis("Vertical");

            Vector3 moveDirection = transform.forward * verticalInput + transform.right * horizontalInput;

            controller.Move(new Vector3(moveDirection.x * currentSpeed * Time.deltaTime, Physics.gravity.y * Time.deltaTime, moveDirection.z * currentSpeed * Time.deltaTime));
        }

        //Debug.Log(CurrentItem?.canDrop);
    }
}
