using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Hatch : MonoBehaviour, IInteractable
{
    private bool locked;
    private bool opened;

    [SerializeField] private Vector3 openedRotation;
    
    private void Start()
    {
        locked = true;
        opened = false;
    }

    public void Interact()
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
            else
                GameManager.instance.MessagePlayer("Нельзя использовать " + PlayerControl.CurrentItemName() + " на этом.");
        }
        else if (opened == false)
        { 
            transform.rotation = Quaternion.Euler(openedRotation);
            opened = true;
        }
    }
}
