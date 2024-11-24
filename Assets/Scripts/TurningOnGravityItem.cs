using System.Collections;
using UnityEngine;

public class TurningOnGravityItem : Item
{
    [SerializeField] private ItemTypes neededItem;

    //protected override IEnumerator SoundOverlapHandlerCoroutine(AudioClip clip)
    //{
    //    return base.SoundOverlapHandlerCoroutine(clip);
    //}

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
        else if (!pickable && PlayerControl.CurrentItemType != neededItem)
            GameManager.instance.MessagePlayer("Нельзя использовать " + PlayerControl.CurrentItemName() + " на этом.");
    }
}
