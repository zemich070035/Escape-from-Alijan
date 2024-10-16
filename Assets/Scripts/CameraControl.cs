using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraControl : MonoBehaviour
{
    private PlayerInputActions inputActions;
    
    public float sensivity;
    private const float maxYAngle = 90f;
    public static bool blocked = false;

    private float rotationX = 0f;
    private float rotationY = 0f;

    public Vector2 LockAxis;

    [SerializeField] private CharacterController owner;

    private void Awake()
    {
        inputActions = new PlayerInputActions();
    }

    private void Start()
    {
        sensivity = OptionsValuesManager.instance.CameraSensivity;
    }

    private void Update()
    {
        if (!blocked)
        {
            if (PlayerControl.keyboardControls)
            {
                transform.localPosition = new Vector3(0f, owner.height / 3f, 0f);

                var mouseX = Input.GetAxis("Mouse X");
                var mouseY = Input.GetAxis("Mouse Y");

                transform.parent.Rotate(Vector3.up * mouseX * sensivity);

                rotationX += mouseX * sensivity;
                rotationY -= mouseY * sensivity;
                rotationY = Mathf.Clamp(rotationY, -maxYAngle, maxYAngle);

                transform.rotation = Quaternion.Euler(rotationY, rotationX, 0f);
            }
            else
            {
                transform.localPosition = new Vector3(0f, owner.height / 3f, 0f);

                //var inputLook = inputActions.CameraSensorControl.Swipe.ReadValue<Vector2>();
                
                rotationX = LockAxis.x;
                rotationY = LockAxis.y;

                transform.parent.Rotate(Vector3.up * rotationX * sensivity);

                rotationX += rotationX * sensivity;
                rotationY -= rotationY * sensivity;
                rotationY = Mathf.Clamp(this.rotationY, -maxYAngle, maxYAngle);

                transform.rotation = Quaternion.Euler(this.rotationY, this.rotationX, 0f);
            }
        }
    }

    private void OnEnable()
    {
        inputActions.Enable();
    }

    private void OnDisable()
    {
        inputActions.Disable();
    }
}
