using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DoorOpeningController : MonoBehaviour
{
    [SerializeField] private float openingRange;
    private bool canOpenDoor = true;

    private void Update()
    {
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit hit, openingRange, 1 << 7))
        {
            var hitDoorComponent = hit.collider.gameObject.GetComponent<Door>();

            if (hitDoorComponent != null)
            {
                if (canOpenDoor && !hitDoorComponent.isClosetDoor)
                {
                    if (!hitDoorComponent.isClosetDoor)
                    {
                        canOpenDoor = false;

                        hitDoorComponent.Interact();

                        StartCoroutine("OpeningCooldownCoroutine");
                    }
                    else if (!Enemy.isPlayerHiding)
                    {
                        canOpenDoor = false;

                        hitDoorComponent.Interact();

                        StartCoroutine("OpeningCooldownCoroutine");
                    }
                }
            }
        }

        Debug.DrawRay(transform.position, transform.forward, Color.yellow, openingRange);
    }

    private IEnumerator OpeningCooldownCoroutine()
    {
        yield return new WaitForSeconds(2f);

        canOpenDoor = true;
    }
}
