using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum ItemTypes { None, Picklock }

public class Item : MonoBehaviour, IInteractable
{
    private Rigidbody rb;
    
    private GameObject itemPos;
    [SerializeField] private Vector3 carryingPosition;
    [SerializeField] private Vector3 carryingRotation;

    [SerializeField] private float throwForce;
    [SerializeField] private const float minDistanceToDrop = 1.5f;

    private bool canDrop;

    public ItemTypes ItemType;
    
    public bool pickable = true;
    
    public void Interact()
    {
        if (pickable)
        {
            PickUp();
        }
    }

    public void PickUp()
    {
        PlayerControl.CurrentItem?.Drop();
        PlayerControl.CurrentItemType = ItemType;
        PlayerControl.CurrentItem = GetComponent<Item>();

        StartHolding();
    }
    
    public void StartHolding()
    {
        rb.isKinematic = true;
        GetComponent<Collider>().isTrigger = true;

        transform.parent = itemPos.transform;
        transform.localPosition = carryingPosition;
        transform.localRotation = Quaternion.Euler(carryingRotation);
    }
    
    public void Drop()
    {
        if (canDrop)
        {
            PlayerControl.CurrentItem = null;
            PlayerControl.CurrentItemType = ItemTypes.None;
            
            rb.isKinematic = false;
            GetComponent<Collider>().isTrigger = false;

            transform.parent = null;

            rb.AddForce(transform.forward * throwForce);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == 6)
            canDrop = false;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == 6)
            canDrop = true;
    }

    private void Start()
    {
        itemPos = GameObject.FindGameObjectWithTag("ItemPos");
        rb = GetComponent<Rigidbody>();
    }

    private void Update()
    {
        if (PlayerControl.CurrentItem == GetComponent<Item>())
        {
            transform.localPosition = carryingPosition;
            transform.localRotation = Quaternion.Euler(carryingRotation);
        }
    }
}
