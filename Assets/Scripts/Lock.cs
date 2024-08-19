using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lock : MonoBehaviour, IInteractable
{
    private const float dropForce = 50;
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
                rb.AddForce(transform.forward * dropForce);
            }
        }
    }
}
