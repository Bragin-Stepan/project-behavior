using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FleeAIBehaviour : IBehavior, IAimable
{
    private readonly Character _character;
    private readonly IRotator _rotator;
    private readonly IMover _mover;

    private Vector3 _targetPosition;
    private bool _isFleeded;

    public FleeAIBehaviour(Character character)
    {
        _character = character;

        if (_character.TryGetComponent(out IMover mover))
            _mover = mover;

        if (_character.TryGetComponent(out IRotator rotator))
            _rotator = rotator;
    }

    public void OnEnter()
    {
        _isFleeded = true;
    }

    public void OnExit()
    {
        _isFleeded = false;
        _mover.Stop();
    }

    public void Update()
    {
        _isFleeded = _targetPosition != null;
    }

    public void FixedUpdate()
    {
        if (_isFleeded)
            FleeProcess();
    }

    public void AimTo(Vector3 targetPosition) => _targetPosition = targetPosition;

    private void FleeProcess()
    {
        Vector3 directionToPlayer = _targetPosition - _character.transform.position;
        Vector3 normalizedDirection = directionToPlayer.normalized;

        _mover.Move(-normalizedDirection, _character.Config.MoveSpeed);
        _rotator.Rotate(-normalizedDirection, _character.Config.RotateSpeed);
    }
}
