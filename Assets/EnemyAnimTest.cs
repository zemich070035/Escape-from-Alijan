using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyAnimTest : MonoBehaviour
{
    Animator mAnimator;

    private void Start()
    {
        mAnimator = GetComponent<Animator>();
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.R))
            mAnimator.SetTrigger("WalkingTrigger");
    }
}
