using System.Collections;
using UnityEngine;
using UnityEngine.Events;

public class SpawnKeyCollision : MonoBehaviour
{
    [SerializeField] public UnityEvent SpawnKeyEvent;

    private IEnumerator SpawnKeyTimer()
    {
        yield return new WaitForSeconds(Bowl.SpawnKeyTimer);

        SpawnKeyEvent?.Invoke();
    }

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("Enter");

        StopCoroutine("SpawnKeyTimer");
    }

    private void OnTriggerExit(Collider other)
    {
        Debug.Log("Exit");

        if (Bowl.itemsInBowlCount == 3 && Bowl.KeySpawned == false)
        {
            StartCoroutine("SpawnKeyTimer");

            Debug.Log("check passed");
        }
            
    }
}
