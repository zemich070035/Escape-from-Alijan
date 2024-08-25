using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurningOnGravityOnItem : MonoBehaviour, IInteractable
{
    [SerializeField] private Item item;

    private void Start()
    {
        item.GetComponent<Rigidbody>().isKinematic = true;
        item.pickable = false;
    }

    public void Interact()
    {
        if (!item.pickable && PlayerControl.CurrentItemType == ItemTypes.MetalSaw)
        {
            item.pickable = true;
            item.GetComponent<Rigidbody>().isKinematic = false;

            Destroy(gameObject);
        }
    }
}
