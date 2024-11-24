using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.ProBuilder.Shapes;

public class ParrotLock : Lock
{
    private bool opened = false;
    
    public override void Interact()
    {
        if (PlayerControl.CurrentItemType == openingItem && !opened)
        {
            MainDoor.locks -= 1;

            if (TryGetComponent<Rigidbody>(out Rigidbody rb))
            {
                rb.isKinematic = false;
                rb.AddForce(transform.forward * dropForce);

                opened = true;
            }
        }
        else if (!opened)
            GameManager.instance.MessagePlayer("Нельзя использовать " + PlayerControl.CurrentItemName() + " на этом.");
    }
}
