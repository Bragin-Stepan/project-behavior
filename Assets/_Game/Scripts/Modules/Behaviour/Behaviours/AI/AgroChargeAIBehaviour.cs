using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AgroChargeAIBehaviour : IBehavior, IAimable
{
    private readonly Character _character;
    private readonly IRotator _rotator;
    private readonly IMover _mover;

    private bool _isCharging;
    private Vector3 _targetPosition;
    private Vector3 _directionTo;

    public AgroChargeAIBehaviour(Character character)
    {
        _character = character;

        if (_character.TryGetComponent(out IMover mover))
            _mover = mover;

        if (_character.TryGetComponent(out IRotator rotator))
            _rotator = rotator;
    }

    public void OnEnter()
    {
        _character.VFX.AgroAreaEffect(true);
    }

    public void OnExit()
    {
        _character.VFX.AgroAreaEffect(false);
    }

    public void Update()
    {
        _isCharging = _targetPosition != null;
    }

    public void FixedUpdate()
    {
        if (_isCharging)
            ChargeProcess();
    }

    public void AimTo(Vector3 targetPosition) => _targetPosition = targetPosition;

    private void ChargeProcess()
    {
        Vector3 direction = _targetPosition - _character.transform.position;
        Vector3 normalizedDirection = direction.normalized;

        _rotator.Rotate(normalizedDirection, _character.Config.RotateSpeed);
        _mover.Move(normalizedDirection, _character.Config.MoveSpeed);
    }
}
