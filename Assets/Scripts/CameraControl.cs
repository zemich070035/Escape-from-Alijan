using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraControl : MonoBehaviour
{
    public float sensivity;
    private const float maxYAngle = 90f;
    public bool blocked = false;

    private float rotationX = 0f;
    private float rotationY = 0f;

    private void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
    }

    private void Update()
    {
        if (!blocked)
        {
            var mouseX = Input.GetAxis("Mouse X");
            var mouseY = Input.GetAxis("Mouse Y");

            transform.parent.Rotate(Vector3.up * mouseX * sensivity);

            rotationX += mouseX * sensivity;
            rotationY -= mouseY * sensivity;
            rotationY = Mathf.Clamp(rotationY, -maxYAngle, maxYAngle);

            transform.rotation = Quaternion.Euler(rotationY, rotationX, 0f);
        }

        Debug.Log(transform.forward);
    }
}
