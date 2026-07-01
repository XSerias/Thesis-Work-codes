using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BoostPad : MonoBehaviour
{
    public float addSpeed = 10f;           // m/s added to forward component
    public float maxForwardSpeed = 50f;   // clamp forward component
    private readonly HashSet<int> usedBy = new HashSet<int>();

    void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Player")) return;

        Rigidbody rb = other.GetComponentInParent<Rigidbody>();
        if (rb == null) return;

        int agentId = rb.gameObject.GetInstanceID();
        if (usedBy.Contains(agentId)) return; // already used by this agent

        usedBy.Add(agentId);

        Vector3 fwd = rb.transform.forward;
        float forwardSpeed = Vector3.Dot(rb.velocity, fwd);

        float newForward = Mathf.Min(forwardSpeed + addSpeed, maxForwardSpeed);
        rb.velocity += fwd * (newForward - forwardSpeed);
    }

    // Call this at episode reset to make pad reusable next episode
    public void ResetPad()
    {
        usedBy.Clear();
    }
}
