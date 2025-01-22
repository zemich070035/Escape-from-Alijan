using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.UI;

interface IInteractable
{
    public void Interact();
}

public class Interactor : MonoBehaviour
{
    [SerializeField] private Transform interactSource;
    [SerializeField] private float interactRange;

    [SerializeField] private TextMeshProUGUI interactHint;
    [SerializeField] private TextMeshProUGUI itemName;
    [SerializeField] private UnityEngine.UI.Image interactButton;
    private Color InteractButtonEnabledColor;
    private Color interactButtonDisabledColor;

    private void Start()
    {
        InteractButtonEnabledColor = interactButton.color;

        var tempColor = InteractButtonEnabledColor;
        tempColor.a = 0.5f;

        interactButtonDisabledColor = tempColor;
    }

    private void Update()
    {
        interactHint.enabled = false;
        itemName.enabled = false;
        interactButton.color = interactButtonDisabledColor;

        if (PlayerControl.keyboardControls)
            if (Input.GetKeyDown(KeyCode.E))
            {
                try
                {
                    TryToInteract();
                }
                catch (MissingReferenceException)
                {
                    TryToInteract();
                }
            }
    }

    private void LateUpdate()
    {
        Ray r = new Ray(interactSource.position, interactSource.forward);

        if (Physics.Raycast(r, out RaycastHit hitInfo, interactRange, 1 << 7))
        {
            Debug.DrawLine(interactSource.position, hitInfo.point);
            
            if (Physics.Linecast(interactSource.position, hitInfo.point, out RaycastHit enviroment, 1 << 6))
            {
                if (enviroment.collider.gameObject.tag == "InteractableEnviroment")
                {
                    hitInfo.collider.gameObject.TryGetComponent(out Item item);
                    hitInfo.collider.gameObject.TryGetComponent(out TurningOnGravityItem gravityItem);

                    if (gravityItem != null)
                    {
                        if (!gravityItem.isItemInChest)
                        {
                            interactHint.enabled = true;

                            interactButton.color = InteractButtonEnabledColor;
                        }
                    }
                    else if (item != null)
                    {
                        if (!item.isItemInChest && item.pickable)
                        {
                            interactHint.enabled = true;

                            interactButton.color = InteractButtonEnabledColor;
                        }
                    }
                    else
                    {
                        interactHint.enabled = true;

                        interactButton.color = InteractButtonEnabledColor;
                    }
                }
            }
            else
            {
                hitInfo.collider.gameObject.TryGetComponent(out Item item);
                hitInfo.collider.gameObject.TryGetComponent(out TurningOnGravityItem gravityItem);

                if (gravityItem != null)
                {
                    if (!gravityItem.isItemInChest)
                    {
                        interactHint.enabled = true;

                        interactButton.color = InteractButtonEnabledColor;
                    }
                }
                else if (item != null)
                {
                    if (!item.isItemInChest && item.pickable)
                    {
                        interactHint.enabled = true;

                        interactButton.color = InteractButtonEnabledColor;
                    }
                }
                else
                {
                    interactHint.enabled = true;

                    interactButton.color = InteractButtonEnabledColor;
                }
            }
        }

        if (PlayerControl.CurrentItem != null)
        {
            itemName.text = PlayerControl.CurrentItem.GetComponent<Item>().guiName;

            itemName.enabled = true;
        }  
    }

    public void TryToInteract()
    {
        Ray r = new Ray(interactSource.position, interactSource.forward);

        if (Physics.Raycast(r, out RaycastHit hitInfo, interactRange, 1 << 7))
        {
            //Debug.Log("Identified interact obj == " + hitInfo.collider.gameObject.name);
            
            if (Physics.Linecast(interactSource.position, hitInfo.point, out RaycastHit enviroment, 1 << 6))
            {
                //Debug.Log("Enviroment == " + enviroment.collider.gameObject.name);
                
                if (enviroment.collider.gameObject.tag == "InteractableEnviroment")
                {
                    if (hitInfo.collider.gameObject.TryGetComponent(out IInteractable interactObject))
                        interactObject.Interact();
                }
            }
            else
            {
                //Debug.Log("Trying to get component (no enviroment) of " + hitInfo.collider.gameObject.name);

                if (hitInfo.collider.gameObject.TryGetComponent(out Item item))
                {
                    item.Interact();
                }
                else if (hitInfo.collider.gameObject.TryGetComponent(out IInteractable interactObject))
                    interactObject.Interact();
                
            }
        }
    }
}
