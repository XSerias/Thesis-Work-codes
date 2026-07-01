using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CarController : MonoBehaviour
{
    [Header("Required information")]
    //Car wheel colliders
    public WheelCollider wheelFL; //front left
    public WheelCollider wheelFR; //front right
    public WheelCollider wheelRL; //rear left
    public WheelCollider wheelRR; //rear right

    //Car wheel transforms
    public Transform wheelFLTransform;
    public Transform wheelFRTransform;
    public Transform wheelRLTransform;
    public Transform wheelRRTransform;
    
    //Car rigidbody
    private Rigidbody rb;

    [Header("Movement Setting")]
    //Car settings
    public float maxSteerAngle = 50f;      // degrees
    public float maxSteerSpeed = 720f;     // deg/sec (how fast the wheel can turn)
    public float maxMotorTorque = 2000f;   // Nm per driven wheel
    public float maxBrakeTorque = 8000f;   // Nm
    public float downforce = 50f;          // extra grip at speed
    public float maxSpeed = 50f;           // m/s (~180 km/h)

    //Hidden states
    private float currentSteerAngle = 0f;
    private float targetSteerInput = 0f;   
    private float throttleInput = 0f;

    [Header("Options")]
    //Optional features
    [SerializeField] private bool autoBrake = false;
    [SerializeField] private bool frontWheelDrive = true;
    [SerializeField] private bool rearWheelDrive = false;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
        if (rb == null)
        {
            Debug.LogError("Rigidbody component missing from the car.");
        }
        rb.centerOfMass = new Vector3(0, -0.5f, 0);

        if (!frontWheelDrive && !rearWheelDrive)
        {
            frontWheelDrive = true; // fallback
        }
    }

    // Update is called once per frame
    void Update()
    {
        //Update wheel visuals 
        UpdateWheelPose(wheelFL, wheelFLTransform);
        UpdateWheelPose(wheelFR, wheelFRTransform);
        UpdateWheelPose(wheelRL, wheelRLTransform);
        UpdateWheelPose(wheelRR, wheelRRTransform);
        
    }
    void FixedUpdate()
    {

        // Limit max speed
        float speed = rb.velocity.magnitude;
        float speedFactor = Mathf.Clamp01(1f - speed / maxSpeed);

        // Motor & brake
        float motor = 0;
        float brakeTorque = 0;

        if (autoBrake)
        {
            float forwardSpeed = Vector3.Dot(rb.velocity, transform.forward); // +forward, -reverse
            // If trying to reverse while moving forward (or vice versa), apply brakes instead of motor torque
            if (Mathf.Abs(throttleInput) > 0.05f && Mathf.Abs(forwardSpeed) > 1f && Mathf.Sign(throttleInput) != Mathf.Sign(forwardSpeed))
            {
                brakeTorque = maxBrakeTorque;
            }
            else
            {
                motor = throttleInput * maxMotorTorque * speedFactor;
            }
        }
        else 
        {
            motor = throttleInput * maxMotorTorque * speedFactor;
        }

        // Smooth steering
        float targetSteerAngle = targetSteerInput * maxSteerAngle;
        float maxDelta = maxSteerSpeed * Time.fixedDeltaTime;
        currentSteerAngle = Mathf.MoveTowards(currentSteerAngle, targetSteerAngle, maxDelta);
        wheelFL.steerAngle = currentSteerAngle;
        wheelFR.steerAngle = currentSteerAngle;

        // Reduce motor torque when steering
        float steerFactor = 1f - Mathf.Abs(targetSteerInput);
        motor *= Mathf.Lerp(0.6f, 1f, steerFactor);

        // Drive wheels
        if (frontWheelDrive && rearWheelDrive)
        {
            motor = motor * 0.5f;
            wheelFL.motorTorque = motor;
            wheelFR.motorTorque = motor;
            wheelRL.motorTorque = motor;
            wheelRR.motorTorque = motor;
        }
        else if (frontWheelDrive)
        {
            wheelFL.motorTorque = motor;
            wheelFR.motorTorque = motor;
        }
        else if (rearWheelDrive)
        {
            wheelRL.motorTorque = motor;
            wheelRR.motorTorque = motor;
        }
        // Brakes
        wheelFL.brakeTorque = brakeTorque;
        wheelFR.brakeTorque = brakeTorque;
        wheelRL.brakeTorque = brakeTorque;
        wheelRR.brakeTorque = brakeTorque;
        // Downforce for better grip
        rb.AddForce(-transform.up * downforce * rb.velocity.magnitude);

    }
    

    public void SetInputs(float steer, float throttle)
    {
        targetSteerInput = Mathf.Clamp(steer, -1f, 1f);
        throttleInput = Mathf.Clamp(throttle, -1f, 1f);
    }

    
    public void ResetInputs()
    {
        SetInputs(0f, 0f);
        rb.velocity = Vector3.zero;
        rb.angularVelocity = Vector3.zero;
        ResetWheelColliders(); 
    }

    public void ResetWheelColliders()
    {
        WheelCollider[] wheels = { wheelFL, wheelFR, wheelRL, wheelRR };

        foreach (WheelCollider wc in wheels)
            wc.enabled = false;

        foreach (WheelCollider wc in wheels)
            wc.enabled = true;
    }
    private void UpdateWheelPose(WheelCollider collider, Transform wheelTransform)
    {
        Vector3 pos;
        Quaternion quat;
        collider.GetWorldPose(out pos, out quat);
        wheelTransform.position = pos;
        wheelTransform.rotation = quat;
        if (wheelTransform == wheelFRTransform || wheelTransform == wheelRRTransform)
            wheelTransform.rotation *= Quaternion.Euler(0f, 180f, 0f);
    }
    
}
