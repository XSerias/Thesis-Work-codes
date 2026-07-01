using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Elevator : MonoBehaviour
{  
    private Rigidbody rb;
    public float moveSpeed = 2f;     // units per second
    public float delay = 0.5f;
    public float liftDistance = 10f;
    private Vector3 startPos;
    private Quaternion startRot;
    private Vector3 targetPos;
    private bool moving = false;
    private void Start()
    {
        startRot = transform.rotation;
        startPos = transform.position;
        targetPos = startPos + Vector3.up * liftDistance; // Move up 3 units
        rb = GetComponent<Rigidbody>();
    }

    public IEnumerator MoveUpAfterDelay()
    {
        yield return new WaitForSeconds(delay);
        moving = true;

        while (moving)
        {
            Vector3 next = Vector3.MoveTowards(rb.position, targetPos, moveSpeed * Time.fixedDeltaTime);
            rb.MovePosition(next);

            if ((targetPos - next).sqrMagnitude < 0.0001f)
                moving = false;

            yield return new WaitForFixedUpdate();
        }
    }
    public void ResetElevator()
    {
        StopAllCoroutines();
        moving = false;
        rb.position = startPos;
        rb.rotation = startRot;
    }
}
