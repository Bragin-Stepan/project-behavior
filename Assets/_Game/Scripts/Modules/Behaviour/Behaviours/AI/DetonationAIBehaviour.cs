using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DetonationAIBehaviour : IBehavior, IAimable
{
    private readonly Character _character;
    private readonly float _timeToDetonation;
    private readonly IRotator _rotator;
    private readonly IMover _mover;

    private Vector3 _targetPosition;
    private float _time;

    public DetonationAIBehaviour(Character character, float timeToDetonation = 2f)
    {
        _timeToDetonation = timeToDetonation;
        _character = character;

        if (_character.TryGetComponent(out IMover mover))
            _mover = mover;

        if (_character.TryGetComponent(out IRotator rotator))
            _rotator = rotator;
    }
    public void OnEnter()
    {
        _mover.Stop();
        _rotator.Stop();
        _character.VFX.AlertAreaEffect(true);
    }

    public void OnExit()
    {
        _time = 0;
        _character.VFX.AlertAreaEffect(false);
    }

    public void Update()
    {
        if (_targetPosition != null)
            DetonationProcess();
    }

    public void FixedUpdate()
    { }

    public void AimTo(Vector3 targetPosition) => _targetPosition = targetPosition;

    private void DetonationProcess()
    {
        _time += Time.deltaTime;

        if (_time >= _timeToDetonation)
            _character.Kill();
    }
}
