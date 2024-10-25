using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraControl : MonoBehaviour
{
    private MouseInputs inputs;
    
    public float sensivity;
    private const float maxYAngle = 90f;
    public static bool blocked = false;

    private float rotationX = 0f;
    private float rotationY = 0f;

    public Vector2 LockAxis;

    [SerializeField] private CharacterController owner;

    private void Awake()
    {
        inputs = new MouseInputs();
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

                var mouseX = inputs.Inputs.MouseDelta.ReadValue<Vector2>().x;
                var mouseY = inputs.Inputs.MouseDelta.ReadValue<Vector2>().y;

                transform.parent.Rotate(Vector3.up * mouseX * sensivity);

                rotationX += mouseX * sensivity;
                rotationY -= mouseY * sensivity;
                rotationY = Mathf.Clamp(rotationY, -maxYAngle, maxYAngle);

                transform.rotation = Quaternion.Euler(rotationY, rotationX, 0f);
            }
            else
            {
                transform.localPosition = new Vector3(0f, owner.height / 3f, 0f);

                var mouseX = LockAxis.x;
                var mouseY = LockAxis.y;

                transform.parent.Rotate(Vector3.up * mouseX * sensivity * Time.deltaTime);

                rotationX += mouseX * sensivity * Time.deltaTime;
                rotationY -= mouseY * sensivity * Time.deltaTime;
                rotationY = Mathf.Clamp(rotationY, -maxYAngle, maxYAngle);

                transform.rotation = Quaternion.Euler(rotationY, rotationX, 0f);
            }
        }
    }

    //private void OnEnable()
    //{
    //    inputs.Enable();
    //}

    //private void OnDisable()
    //{
    //    inputs.Disable();
    //}
}
