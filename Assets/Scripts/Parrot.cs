using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Parrot : MonoBehaviour, IInteractable
{
    private bool used = false;
    
    [SerializeField] public float IdleAnimationTimer;
    [SerializeField] public float EatingAnimationTimer;

    [SerializeField] private AnimationClip eatAnimation;

    [SerializeField] private Renderer seedsPile;
    [SerializeField] private AudioClip sprinkleSound;
    [SerializeField] private Item key;
    
    private Animator mAnimator;

    private void Start()
    {
        mAnimator = GetComponent<Animator>();
        
        mAnimator.SetTrigger("TriggerEat");
        
        seedsPile.enabled = false;

        key.GetComponentInChildren<Renderer>().enabled = false;
        key.pickable = false;
    }

    private void StartEating()
    {
        StartCoroutine(StartEatingCoroutine());

        //mAnimator.SetTrigger("EatTrigger");
    }

    public void InitializeEatingAnimation() { mAnimator.SetTrigger("TriggerEat"); }

    private IEnumerator StartEatingCoroutine()
    {
        var eatCount = 0;

        seedsPile.enabled = true;
        
        while (eatCount < 11)
        {
            mAnimator.SetTrigger("TriggerEat");
            
            yield return new WaitForSeconds(0.417f);
            eatCount++;
        }

        seedsPile.enabled = false;
        

        key.GetComponentInChildren<Renderer>().enabled = true;
        key.pickable = true;
        GetComponent<Collider>().enabled = false;
    }
    
    public void Interact()
    {
        if (!used)
        {
            Debug.Log("yeah");

            if (PlayerControl.CurrentItemType == ItemTypes.Seeds)
            {
                StartEating();
                AudioSource.PlayClipAtPoint(sprinkleSound, seedsPile.transform.position);

                used = true;
            }
            else
                GameManager.instance.MessagePlayer("Нельзя использовать " + PlayerControl.CurrentItemName() + " на этом.");
        }
    }
}
