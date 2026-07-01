using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class ElevatorTrigger : MonoBehaviour
{
    private Elevator elevator;
    private void Start()
    {
        elevator = GetComponentInParent<Elevator>();
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            //Debug.Log("Player stepped on elevator");
            StartCoroutine(elevator.MoveUpAfterDelay());
        }
    }
}
