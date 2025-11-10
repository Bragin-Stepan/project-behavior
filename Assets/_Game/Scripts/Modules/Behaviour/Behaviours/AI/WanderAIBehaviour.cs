using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WanderAIBehaviour : IBehavior
{
    private readonly Character _character;
    private readonly float _timeToChangeDirection;

    private IRotator _rotator;
    private IMover _mover;

    private Vector3 _direction;
    private float _time;

    private const float _randomDistance = 0.5f;

    public WanderAIBehaviour(Character character, float timeToChangeDirection)
    {
        _character = character;
        _timeToChangeDirection = timeToChangeDirection;

        if (_character.TryGetComponent(out IMover mover))
            _mover = mover;

        if (_character.TryGetComponent(out IRotator rotator))
            _rotator = rotator;
    }

    public void OnEnter()
    { }

    public void OnExit()
    {
        _time = 0;
        _mover.Stop();

    }

    public void Update()
    {
        _time += Time.deltaTime;

        if (_time >= _timeToChangeDirection)
        {
            float randomRange = Random.Range(-_randomDistance, _randomDistance);

            _direction = new Vector3(randomRange, 0, randomRange).normalized;
            _time = 0;
        }
    }

    public void FixedUpdate()
    {
        _rotator.Rotate(_direction, _character.Config.RotateSpeed);
        _mover.Move(_direction, _character.Config.MoveSpeed);
    }
}
