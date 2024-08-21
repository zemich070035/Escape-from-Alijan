using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;

public class Bowl : MonoBehaviour, IInteractable
{
    private readonly ItemTypes[] bowlItems = new ItemTypes[] { ItemTypes.Brandy, ItemTypes.Strawberry, ItemTypes.Kebab };

    [SerializeField] private Item testItem;
    
    public void Interact()
    {
        if (bowlItems.Contains(PlayerControl.CurrentItemType))
        {
            var item = PlayerControl.CurrentItem;
            
            PlayerControl.CurrentItem = null;
            PlayerControl.CurrentItemType = ItemTypes.None;

            item.pickable = false;
            item.GetComponent<Rigidbody>().isKinematic = true;

            item.transform.parent = transform;

            item.transform.localPosition = item.specialPosition;
            item.transform.localRotation = Quaternion.Euler(item.specialRotation);
        }
    }

    private void Update()
    {
        if (testItem.pickable == false)
        {
            testItem.transform.localPosition = testItem.specialPosition;
            testItem.transform.localRotation = Quaternion.Euler(testItem.specialRotation);
        }
    }
}
