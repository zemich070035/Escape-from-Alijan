using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    [SerializeField] private FixedTouchField _fixedTouchField;
    [SerializeField] private CameraControl _cameraControl;

    private void Update()
    {
        _cameraControl.LockAxis = _fixedTouchField.TouchDist;
    }
}
