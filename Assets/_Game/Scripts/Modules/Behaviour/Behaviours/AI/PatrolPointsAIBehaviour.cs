using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PatrolPointsAIBehaviour : IBehavior
{
    private readonly Character _character;
    private readonly List<Transform> _patrolPoints;
    private readonly Queue<Vector3> _pointsPositions = new Queue<Vector3>();

    private readonly IRotator _rotator;
    private readonly IMover _mover;

    private Vector3 _currentTarget;
    private Vector3 _direction;

    private const float MinDistanceToTarget = 0.5f;

    public PatrolPointsAIBehaviour(Character character, List<Transform> patrolPoints)
    {
        _character = character;
        _patrolPoints = patrolPoints;

        if (_character.TryGetComponent(out IMover mover))
            _mover = mover;

        if (_character.TryGetComponent(out IRotator rotator))
            _rotator = rotator;

        foreach (Transform patrol in _patrolPoints)
            _pointsPositions.Enqueue(patrol.position);

        SwitchTarget();
    }

    public void OnEnter()
    { }

    public void OnExit()
    { }

    public void Update()
    {
        _direction = _currentTarget - _character.transform.position;

        if (_direction.magnitude <= MinDistanceToTarget)
            SwitchTarget();
    }

    public void FixedUpdate()
    {
        Vector3 normalizedDirection = _direction.normalized;

        _rotator.Rotate(_direction, _character.Config.RotateSpeed);
        _mover.Move(_direction, _character.Config.MoveSpeed);
    }

    private void SwitchTarget()
    {
        _currentTarget = _pointsPositions.Dequeue();
        _pointsPositions.Enqueue(_currentTarget);
    }
}
