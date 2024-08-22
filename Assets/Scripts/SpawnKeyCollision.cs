using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Events;

public class SpawnKeyCollision : MonoBehaviour
{
    [SerializeField] public UnityEvent SpawnKeyEvent;
    
    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Enter");
        
        StopCoroutine(SpawnKeyTimer());
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("Exit");
        
        if (Bowl.itemsInBowlCount == 3 && Bowl.KeySpawned == false)
            StartCoroutine(SpawnKeyTimer());
    }

    private IEnumerator SpawnKeyTimer()
    {
        yield return new WaitForSeconds(Bowl.SpawnKeyTimer);

        SpawnKeyEvent?.Invoke();
    }
}
