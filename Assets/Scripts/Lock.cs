using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Lock : MonoBehaviour, IInteractable
{
    protected const float dropForce = 50;
    [SerializeField] private Door door;
    [SerializeField] protected ItemTypes openingItem;

    private void Start()
    {
        TryGetComponent<Rigidbody>(out Rigidbody rb);
        rb.isKinematic = true;
        
        if (door != null) door.locked = true;
    }

    public virtual void Interact()
    {
        if (PlayerControl.CurrentItemType == openingItem)
        {
            door.locked = false;

            if (TryGetComponent<Rigidbody>(out Rigidbody rb))
            {
                rb.isKinematic = false;
                rb.AddForce(transform.forward * dropForce);
            }

            if (PlayerControl.CurrentItem.GetComponent<Item>().BreakAfterInteract)
            {
                var item = PlayerControl.CurrentItem;

                PlayerControl.CurrentItem = null;
                PlayerControl.CurrentItemType = ItemTypes.None;

                item.pickable = true;
                
                Destroy(item.gameObject);

                GameManager.instance.MessagePlayer("Кажется, предмет сломался.");
            }
        }
        else
            GameManager.instance.MessagePlayer("Нельзя использовать " + PlayerControl.CurrentItemName() + " на этом.");
    }
}
