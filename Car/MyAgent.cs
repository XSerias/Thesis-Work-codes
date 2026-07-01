using System;
using System.Collections;
using System.Collections.Generic;
using Unity.MLAgents;
using Unity.MLAgents.Actuators;
using Unity.MLAgents.Sensors;
using Unity.VisualScripting;
using UnityEngine;

public class MyAgent : Agent
{

    private CarController carController;
    private Gates gates;
    private EnvironmentArea environment;
    private Rigidbody rb;
    private float lastDistanceToClosestGate;
    private float distanceReward = 0.05f;
    private HashSet<int> collidedObjects = new HashSet<int>();
    private bool touchingWall;
    private float maxSpeed;
    private int succeeded = 0;
    float bestDistanceToGate;
    int stepsSinceProgress;

    [SerializeField] int stuckStepLimit = 500;
    [SerializeField] float progressEpsilon = 0.2f; // meters

    private Vector3 initialPosition;
    private Quaternion initialRotation;

    void Start()
    {
        carController = GetComponent<CarController>();
        rb = GetComponent<Rigidbody>();
        environment = GetComponentInParent<EnvironmentArea>();
        gates = environment.GetComponentInChildren<Gates>();
        maxSpeed = carController.maxSpeed;
        initialPosition = transform.localPosition;
        initialRotation = transform.localRotation;
    }

    public override void OnEpisodeBegin()
    {
        // -- Reset agent state and environment--
        transform.localPosition = initialPosition;
        transform.localRotation = initialRotation;
        carController.ResetInputs();
        environment.ResetArea();

        // -- Reset tracking variables --
        touchingWall = false;
        collidedObjects.Clear();

        // -- Set current gate and distance tracking --
        lastDistanceToClosestGate = Vector3.Distance(transform.position, gates.currentGate.position);

        // -- Reset stuck detection --
        bestDistanceToGate = Vector3.Distance(transform.position, gates.currentGate.position);
        stepsSinceProgress = 0;
        //Debug.Log($"CurrentGate: {gates.currentGate.name}");
    }


    public override void CollectObservations(VectorSensor sensor)
    {
        // 1) Local Velocity
        Vector3 localVel = transform.InverseTransformDirection(rb.velocity);
        sensor.AddObservation(Mathf.Clamp(localVel.x / maxSpeed, -1f, 1f));
        sensor.AddObservation(Mathf.Clamp(localVel.z / maxSpeed, -1f, 1f));
        sensor.AddObservation(Mathf.Clamp(localVel.y / maxSpeed, -1f, 1f));

        // 2) Local Yaw rate
        const float maxYawRate = 3f; // rad/s
        float yawRate = transform.InverseTransformDirection(rb.angularVelocity).y;
        sensor.AddObservation(Mathf.Clamp(yawRate / maxYawRate, -1f, 1f));

        //Getting the direction and distance to current gate (local)
        Vector3 toGate = gates.currentGate.position - transform.position;
        float dist = toGate.magnitude;

        // 3) Direction to gate
        Vector3 localDir = transform.InverseTransformDirection(toGate.normalized);
        sensor.AddObservation(localDir.x);
        sensor.AddObservation(localDir.y);
        sensor.AddObservation(localDir.z);

        // 4) Distance to gate
        const float maxGateDist = 100f;
        sensor.AddObservation(Mathf.Clamp01(dist / maxGateDist));

        // 5) Alignment to the gate
        sensor.AddObservation(Vector3.Dot(transform.forward, toGate.normalized));
    }
    public override void Heuristic(in ActionBuffers actionsOut)
    {
        var actions = actionsOut.ContinuousActions;
        var throttle = Input.GetAxisRaw("Vertical");
        var steer = Input.GetAxisRaw("Horizontal");

        actions[0] = throttle;
        actions[1] = steer;
    }
    public override void OnActionReceived(ActionBuffers actions)
    {
        // Movement actions
        var actionTaken = actions.ContinuousActions;
        float actionSpeed = Mathf.Clamp(actionTaken[0], -1f, 1f);
        float actionSteering = Mathf.Clamp(actionTaken[1], -1f, 1f);

        carController.SetInputs(actionSteering, actionSpeed);


        // --- Time penalty ---
        AddReward(-0.0005f);

        // --- Distance reward ---
        float distance = Vector3.Distance(transform.position, gates.currentGate.position);
        float distanceDiff = lastDistanceToClosestGate - distance;
        AddReward(distanceDiff * distanceReward);
        lastDistanceToClosestGate = distance;

        // --- Stuck detection ---
        if (distance < bestDistanceToGate - progressEpsilon)
        {
            bestDistanceToGate = distance;
            stepsSinceProgress = 0;
        }
        else
        {
            stepsSinceProgress++;
        }
        if (stepsSinceProgress > stuckStepLimit)
        {
            AddReward(-1f);
            EndEpisode();
        }

        // --- Wall penalty ---
        if (touchingWall)
        {
            AddReward(-0.05f);
        }
    }

    void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("PushableObstacle"))
        {
            int id = collision.collider.GetInstanceID();
            if (collidedObjects.Contains(id)) return;
            //Debug.Log($"Hit a PushableObstacle");
            collidedObjects.Add(id);
            AddReward(-0.1f);

        }
        if (collision.gameObject.CompareTag("Obstacle") || collision.gameObject.CompareTag("MovingObstacle"))
        {
            //Debug.Log($"Hit a Obstacle or MovingObstacle");
            AddReward(-1.0f);

        }
        if (collision.gameObject.CompareTag("DeadlyTrap") || collision.gameObject.CompareTag("MovingDeadlyTrap"))
        {
            //Debug.Log($"Hit a DeadlyTrap or MovingDeadlyTrap");
            AddReward(-10.0f);
            EndEpisode();

        }
        
        if (collision.gameObject.CompareTag("Wall"))
        {
            //Debug.Log($"Hit a Wall");
            AddReward(-1.0f);
            touchingWall = true;
        }
    }
    void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Wall"))
        {
            touchingWall = false;
            
        }
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Reward"))
        {
            AddReward(1.0f);
            Destroy(other.gameObject);
            //Debug.Log($"Hit a star");
        }
        else if (other.gameObject.CompareTag("Gate"))
        {
            //Debug.Log($"CurrentGate: {gates.currentGate.name}");
            if (other.transform != gates.currentGate) return; // only trigger if it's the current gate
            if (gates.LastGate())
            {
                AddReward(20.0f);
                succeeded++;
                
                EndEpisode();
            }
            else
            {
                AddReward(5.0f);
                gates.AdvanceGate();
                lastDistanceToClosestGate = Vector3.Distance(transform.position, gates.currentGate.position);
                // Reset stuck detection
                bestDistanceToGate = Vector3.Distance(transform.position, gates.currentGate.position);
                stepsSinceProgress = 0;
            }
        }
    }
}
