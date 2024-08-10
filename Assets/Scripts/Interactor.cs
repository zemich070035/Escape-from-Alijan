using System.Collections;
using System.Collections.Generic;
using UnityEngine;

interface IInteractable
{
    public void Interact();
}

public class Interactor : MonoBehaviour
{
    [SerializeField] private Transform interactSource;
    [SerializeField] private float interactRange;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryToInteract();
        }
    }

    private void TryToInteract()
    {
        Ray r = new Ray(interactSource.position, interactSource.forward);

        if (Physics.Raycast(r, out RaycastHit hitInfo, interactRange, 1 << 7))
        {
            if (Physics.Raycast(r, out RaycastHit enviroment, Vector2.Distance(interactSource.position, hitInfo.transform.position), 1 << 6))
            {
                if (enviroment.collider.gameObject.tag == "InteractableEnviroment")
                {
                    if (hitInfo.collider.gameObject.TryGetComponent(out IInteractable interactObject))
                        interactObject.Interact();
                }
            }
            else
            {
                if (hitInfo.collider.gameObject.TryGetComponent(out IInteractable interactObject))
                    interactObject.Interact();
            }
        }
    }
}
