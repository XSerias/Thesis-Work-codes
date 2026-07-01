using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class Gates : MonoBehaviour
{
    private GameObject[] gates;
    public Transform currentGate { get; private set; }
    private int currentGateIndex;
    private void Awake()
    {
        gates = GetComponentsInChildren<Transform>()
            .Where(t => t.CompareTag("Gate"))
            .Select(t => t.gameObject)
            .OrderBy(t => t.name)
            .ToArray();
        currentGateIndex = 0;
        if (gates != null && gates.Length > 0) currentGate = gates[currentGateIndex].transform;
    }
    public void ResetGates()
    {
        if (gates == null || gates.Length == 0) return;
        currentGateIndex = 0;
        currentGate = gates[currentGateIndex].transform;
        foreach (GameObject gate in gates)
        {
            gate.GetComponent<BoxCollider>().enabled = true;
        }
    }
    public bool LastGate()
    {
        return gates != null && gates.Length > 0 && currentGateIndex >= gates.Length - 1;
    }
    public void AdvanceGate()
    {
        if (gates == null || gates.Length == 0) return;
        if (LastGate()) return;
        var col = gates[currentGateIndex].GetComponent<BoxCollider>();
        if (col != null) col.enabled = false;
        currentGateIndex++;
        currentGate = gates[currentGateIndex].transform;
    }
}
