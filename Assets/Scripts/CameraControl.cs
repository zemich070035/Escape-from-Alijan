using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraControl : MonoBehaviour
{
    public float sensivity;
    private const float maxYAngle = 90f;
    public static bool blocked = false;

    private float rotationX = 0f;
    private float rotationY = 0f;

    public Vector2 LockAxis;

    private CharacterController owner;

    private void Start()
    {
        if (!PlayerControl.keyboardControls)
            sensivity = 0.5f;
        else
            sensivity = 2f;

        owner = transform.parent.gameObject.GetComponent<CharacterController>();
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

                float XMove = LockAxis.x;
                float YMove = LockAxis.y;

                transform.parent.Rotate(Vector3.up * XMove * sensivity);

                rotationX += XMove * sensivity;
                rotationY -= YMove * sensivity;
                rotationY = Mathf.Clamp(rotationY, -maxYAngle, maxYAngle);

                transform.rotation = Quaternion.Euler(rotationY, rotationX, 0f);
            }
        }
    }
}
