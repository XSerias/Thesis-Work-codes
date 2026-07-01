using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class NPCwalking : MonoBehaviour
{
    public Transform pointA;
    public Transform pointB;

    public float walkSpeed = 2f;
    public float turnSpeed = 360f;
    public float arriveDistance = 0.2f;
    public float idleAtPointSeconds = 1.5f;

    public Animator animator;
    public string isWalkingParam = "IsWalking";

    void Awake()
    {
        if (animator == null) animator = GetComponentInChildren<Animator>();
    }

    void Start() => StartCoroutine(Loop());

    IEnumerator Loop()
    {
        while (true)
        {
            yield return GoTo(pointB.position, faceTargetOnArrive: pointA.position);
            yield return new WaitForSeconds(idleAtPointSeconds);

            yield return GoTo(pointA.position, faceTargetOnArrive: pointB.position);
            yield return new WaitForSeconds(idleAtPointSeconds);
        }
    }

    IEnumerator GoTo(Vector3 targetPos, Vector3 faceTargetOnArrive)
    {
        SetWalking(true);

        while ((FlatPos(transform.position) - FlatPos(targetPos)).sqrMagnitude > arriveDistance * arriveDistance)
        {
            Vector3 dir = (FlatPos(targetPos) - FlatPos(transform.position)).normalized;

            // rotate + move
            transform.rotation = Quaternion.RotateTowards(
                transform.rotation,
                Quaternion.LookRotation(dir, Vector3.up),
                turnSpeed * Time.deltaTime
            );

            transform.position = Vector3.MoveTowards(transform.position, targetPos, walkSpeed * Time.deltaTime);
            yield return null;
        }

        SetWalking(false);

        Vector3 faceDir = FlatPos(faceTargetOnArrive) - FlatPos(transform.position);
        if (faceDir.sqrMagnitude > 0.001f)
            yield return RotateToDirection(faceDir.normalized);
    }

    void SetWalking(bool walking)
    {
        if (animator != null)
            animator.SetBool(isWalkingParam, walking);
    }

    IEnumerator RotateToDirection(Vector3 dir)
    {
        Quaternion targetRot = Quaternion.LookRotation(dir, Vector3.up);
        while (Quaternion.Angle(transform.rotation, targetRot) > 1f)
        {
            transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRot, turnSpeed * Time.deltaTime);
            yield return null;
        }
    }

    static Vector3 FlatPos(Vector3 v) => new Vector3(v.x, 0f, v.z);

    public void ResetNPC()
    {
        StopAllCoroutines();
        transform.position = pointA.position;
        transform.rotation = Quaternion.LookRotation(pointB.position - pointA.position, Vector3.up);
        SetWalking(false);

        StartCoroutine(Loop());
    }
}
