using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestPlayer : MonoBehaviour
{
    [SerializeField] private float speed;
    
    private float horizontalInput;
    private float verticalInput;
    
    private CharacterController controller;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");

        Vector3 moveDirection = transform.forward * verticalInput + transform.right * horizontalInput;

        controller.Move(new Vector3(moveDirection.x * speed * Time.deltaTime, Physics.gravity.y * Time.deltaTime, moveDirection.z * speed * Time.deltaTime));
    }
}
