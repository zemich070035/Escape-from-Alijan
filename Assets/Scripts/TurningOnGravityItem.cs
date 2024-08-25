using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurningOnGravityItem : Item
{
    [SerializeField] private ItemTypes neededItem;

    protected override void Start()
    {
        base.Start();

        rb.isKinematic = true;
        pickable = false;
    }

    public override void Interact()
    {
        if (pickable)
            PickUp();
        else if (PlayerControl.CurrentItemType == neededItem)
        {
            pickable = true;
            rb.isKinematic = false;
        }
    }
}
