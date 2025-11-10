using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Level : MonoBehaviour
{
    [SerializeField] private Transform _cameraTarget;
    [SerializeField] private bool _showDebugGui = true;

    private Character _controlledCharacter;
    private CharacterControlSwitcher _characterSwitcher = new CharacterControlSwitcher();

    public void Initialize(Character controlledCharacter)
    {
        _controlledCharacter = controlledCharacter;
    }

    public void Update()
    {
        if (Input.GetKeyDown(KeyCode.Q) || Input.GetKeyDown(KeyCode.E))
            TryTakeControlCharacter();
    }

    private void LateUpdate()
    {
        _cameraTarget.position = _controlledCharacter.transform.position;
    }

    private void TryTakeControlCharacter()
    {
        Character targetCharacter = GetNewCharacter(_controlledCharacter);
        _characterSwitcher.TrySwitch(ref _controlledCharacter, ref targetCharacter);
    }

    private Character GetNewCharacter(Character player)
    {
        ICharacterSensor sensor = player.GetComponentInChildren<ICharacterSensor>();

        if (sensor != null)
            return sensor.Character;

        return null;
    }

    public void OnGUI()
    {
        if (_showDebugGui)
        {
            GUI.Label(new Rect(20, 20, 200, 20), "Сменить персонажа в радиусе доступа");
            GUI.Label(new Rect(20, 40, 200, 20), "\"Q\" или \"E\"");
            GUI.Label(new Rect(20, 60, 200, 20), "Под контролем: " + _controlledCharacter.name);
        }
    }
}

// Понимаю что тут должна еще быть проверка на ICapturable и я пробывал ее реализовать и проиграл
