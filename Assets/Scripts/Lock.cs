using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lock : MonoBehaviour, IInteractable
{
    [SerializeField] private float dropForce;
    [SerializeField] private Door door;
    [SerializeField] private ItemTypes openingItem;

    private void Start()
    {
        door.locked = true;
    }

    public void Interact()
    {
        if (PlayerControl.CurrentItemType == openingItem)
        {
            door.locked = false;

            if (TryGetComponent<Rigidbody>(out Rigidbody rb))
            {
                rb.isKinematic = false;
                rb.AddForce(-transform.forward * dropForce);
            }
        }
    }
}
