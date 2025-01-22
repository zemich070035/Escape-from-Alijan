using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NewBehaviourScript : MonoBehaviour
{
    [SerializeField] private SensorCameraControl fixedTouchField;
    [SerializeField] private CameraControl cameraControl;

    private void Update()
    {
        cameraControl.LockAxis = fixedTouchField.TouchDist;
    }
}
