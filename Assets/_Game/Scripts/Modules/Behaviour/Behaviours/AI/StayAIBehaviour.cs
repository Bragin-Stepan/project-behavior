using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StayAIBehaviour : IBehavior
{
    private readonly Character _character;

    private IRotator _rotator;
    private IMover _mover;

    public StayAIBehaviour(Character character)
    {
        _character = character;

        if (_character.TryGetComponent(out IMover mover))
            _mover = mover;

        if (_character.TryGetComponent(out IRotator rotator))
            _rotator = rotator;
    }

    public void OnEnter()
    {
        _rotator.Stop();
        _mover.Stop();
    }

    public void OnExit()
    { }

    public void Update()
    { }

    public void FixedUpdate()
    { }
}
