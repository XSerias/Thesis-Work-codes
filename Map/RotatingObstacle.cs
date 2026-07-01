using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotatingObstacle : MonoBehaviour
{
    private Vector3 startPos;
    private Quaternion startRot;
    public float rotationSpeed; // degrees per second
    private Rigidbody rb;
    public bool XAxisRotation = false; // rotate around X axis instead of Y
    public bool YAxisRotation = false;
    public bool ZAxisRotation = false;
    public Vector3 rotationAxis = Vector3.up;
    private void Awake()
    {
        if (rotationSpeed == 0f)
        {
            rotationSpeed = 10f; // default rotation speed
        }
        rb = GetComponent<Rigidbody>();
        startPos = rb.position;
        startRot = rb.rotation;
    }
    private void FixedUpdate()
    {  
        if (XAxisRotation)
            rb.MoveRotation(rb.rotation * Quaternion.Euler(rotationSpeed * Time.fixedDeltaTime, 0f, 0f));
        else if (YAxisRotation)
            rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, rotationSpeed * Time.fixedDeltaTime, 0f));
        else if (ZAxisRotation)
            rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, 0f, rotationSpeed * Time.fixedDeltaTime));
        else
            rb.MoveRotation(rb.rotation * Quaternion.Euler(0f, rotationSpeed * Time.fixedDeltaTime, 0f));
       
       
    }
    public void ResetRotationObstacle()
    {
        rb.position = startPos;
        rb.rotation = startRot;
    }
}
