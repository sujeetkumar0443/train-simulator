using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraRotation : MonoBehaviour
{
    public Transform train;
    public Vector3 offset;
    public float smoothSpeed = 0.2f;

    void Start()
    {
        offset = transform.position - train.position;
    }

    void LateUpdate()
    {
        Vector3 targetPosition = train.position + offset;
        transform.position = Vector3.Lerp(
            transform.position,
            targetPosition,
            smoothSpeed
        );
    }

}
