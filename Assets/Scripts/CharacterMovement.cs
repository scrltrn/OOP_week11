using System;
using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    private Rigidbody _rb;
    [SerializeField] private float charSpeed = 5f;
    [SerializeField] private float rotationSpeed = 3f;


    void Awake()
    {
        _rb = GetComponent<Rigidbody>();
    }
    void Start()
    {
        _rb.freezeRotation = true;
    }
    public void Move(Vector3 direction)
    {
        Vector3 velocity = direction.normalized * charSpeed;
        if (direction == Vector3.zero) velocity = Vector3.zero;

        _rb.linearVelocity = new Vector3(velocity.x, _rb.linearVelocity.y, velocity.z);
    }
    public void RotateTowardsPoint(Vector3 worldPoint)
    {
        Vector3 target = worldPoint;
        target.y = transform.position.y;

        Vector3 dir = target - transform.position;
        RotateTowardsDirection(dir);
    }

    public void RotateTowardsDirection(Vector3 direction)
    {
        if (direction == Vector3.zero) return;

        Quaternion targetRotation = Quaternion.LookRotation(direction.normalized);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed);
    }

}



