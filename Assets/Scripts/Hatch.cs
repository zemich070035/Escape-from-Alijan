using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hatch : Door
{
    private void Start()
    {
        locked = true;
        opened = false;
    }

    public override void Interact()
    {
        if (locked)
        {
            if (PlayerControl.CurrentItemType == ItemTypes.Handle)
            {
                var handle = PlayerControl.CurrentItem;

                PlayerControl.CurrentItem = null;
                PlayerControl.CurrentItemType = ItemTypes.None;

                handle.pickable = false;
                handle.GetComponent<Rigidbody>().isKinematic = true;

                handle.transform.parent = transform;

                handle.transform.localPosition = handle.specialPosition;
                handle.transform.localRotation = Quaternion.Euler(handle.specialRotation);

                locked = false;
            }
        }
        else opened = true;
    }
}
