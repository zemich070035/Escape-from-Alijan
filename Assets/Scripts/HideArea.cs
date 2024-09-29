using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class HideArea : MonoBehaviour
{
    private Enemy enemy;
    [SerializeField] private GameObject checkingPos;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.layer == 3 && enemy.CurrentMode == EnemyMode.Chasing)
        {
            Enemy.isPlayerHiding = true;
            Enemy.currentHidingCheckingPosition = checkingPos;
            enemy.CurrentMode = EnemyMode.CheckingHidingPos;
        }
        else if (enemy.CurrentMode != EnemyMode.Chasing)
        {
            Enemy.isPlayerHiding = true;
            Enemy.currentHidingCheckingPosition = checkingPos;
            enemy.CurrentMode = EnemyMode.CheckingHidingPos;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.gameObject.layer == 3)
            Enemy.isPlayerHiding = false;
    }

    private void Start()
    {
        enemy = GameObject.FindGameObjectWithTag("Enemy").GetComponent<Enemy>();
    }
}
