using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotatorDirection : MonoBehaviour, IRotator
{
    private float _speed;
    private Rigidbody _rigidbody;
    private Vector3 _currentDirection;

    private const float DeadZone = 0.1f;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void Update()
    {
        if (_currentDirection.sqrMagnitude < DeadZone)
            return;

        Vector3 xzDirection = new Vector3(_currentDirection.x, 0f, _currentDirection.z).normalized;

        Quaternion targetRotation = Quaternion.LookRotation(xzDirection);
        Quaternion newRotation = Quaternion.RotateTowards(_rigidbody.rotation, targetRotation, _speed * Time.deltaTime);

        _rigidbody.MoveRotation(newRotation);
    }

    public void Stop() => _rigidbody.velocity = Vector3.zero;

    public void Rotate(Vector3 direction, float speed)
    {
        _speed = speed;
        _currentDirection = direction;
    }
}
