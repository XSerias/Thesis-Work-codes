using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PushableObjects : MonoBehaviour
{
    public GameObject[] ResetObjects;
    private List<Vector3> ObjectsStartPos = new List<Vector3>();
    private List<Quaternion> ObjectsStartRot = new List<Quaternion>();

    private void Start()
    {
        ObjectsStartPos.Clear();
        ObjectsStartRot.Clear();
        // Store initial positions and rotations of resettable objects
        if (ResetObjects != null) 
        {
            foreach (GameObject pos in ResetObjects)
            {
                ObjectsStartPos.Add(pos.transform.position);
                ObjectsStartRot.Add(pos.transform.rotation);
            }
        }   
    }
    public void ResetPushableObjects()
    {
        if (ResetObjects != null)
        {
            for (int i = 0; i < ResetObjects.Length; i++)
            {
                ResetObjects[i].transform.position = ObjectsStartPos[i];
                ResetObjects[i].transform.rotation = ObjectsStartRot[i];

                Rigidbody rb = ResetObjects[i].GetComponent<Rigidbody>();
                if (rb != null)
                {
                    rb.velocity = Vector3.zero;
                    rb.angularVelocity = Vector3.zero;
                }
            }
        }
    }
}
