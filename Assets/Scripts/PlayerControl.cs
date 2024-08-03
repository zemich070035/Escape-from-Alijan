using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

public class PlayerControl : MonoBehaviour
{
    private CharacterController controller;

    [SerializeField] public float Speed;
    
    private float horizontalInput;
    private float verticalInput;

    private void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    private void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        verticalInput = Input.GetAxis("Vertical");

        Vector3 moveDirection = transform.forward * verticalInput + transform.right * horizontalInput;

        controller.Move(new Vector3(moveDirection.x * Speed * Time.deltaTime, Physics.gravity.y * Time.deltaTime, moveDirection.z * Speed * Time.deltaTime));
    }
}
