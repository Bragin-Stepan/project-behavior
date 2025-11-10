using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovePlayerBehaviour : IBehavior, IPlaylable
{
    private Character _character;
    private IMover _mover;
    private IRotator _rotator;
    private Vector3 _input;
    private bool _isRunning;

    private const string XNameInput = "Horizontal";
    private const string ZNameInput = "Vertical";

    public MovePlayerBehaviour(Character player)
    {
        _character = player;

        if (player.TryGetComponent(out IMover mover))
            _mover = mover;

        if (player.TryGetComponent(out IRotator rotator))
            _rotator = rotator;
    }

    public void Update()
    {
        _input = new Vector3(Input.GetAxisRaw(XNameInput), 0, Input.GetAxisRaw(ZNameInput));

        _isRunning = Input.GetKey(KeyCode.LeftShift);
    }

    public void FixedUpdate()
    {
        float speed = _character.Config.MoveSpeed * (_isRunning ? 2f : 1f);

        _mover.Move(_input, speed);
        _rotator.Rotate(_input, _character.Config.RotateSpeed);
    }

    public void OnEnter()
    {
        _character.VFX.PlayerIndicator(true);
    }

    public void OnExit()
    {
        _character.VFX.PlayerIndicator(false);
    }
}

// Ускорения для теста добавил