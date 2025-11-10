using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MoverDirection : MonoBehaviour, IMover
{
    private float _speed;
    private Vector3 _currentDirection;
    private Rigidbody _rigidbody;

    private const float DeadZone = 0.1f;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody>();
    }

    public void Update()
    {
        if (_currentDirection.sqrMagnitude < DeadZone)
        {
            _rigidbody.velocity = new Vector3(0f, _rigidbody.velocity.y, 0f);
            return;
        }

        Vector3 xzDirection = new Vector3(_currentDirection.x, 0f, _currentDirection.z);
        Vector3 velocity = xzDirection * _speed;

        _rigidbody.velocity = new Vector3(velocity.x, _rigidbody.velocity.y, velocity.z);
    }

    public void Stop() => _currentDirection = Vector3.zero;

    public void Move(Vector3 direction, float speed)
    {
        _currentDirection = direction.normalized;
        _speed = speed;
    }
}

// ps
// Сначало был через transform, но потом начались проблемы с интерполяцией и заменил на rigidbody