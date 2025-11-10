using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerCharacterSensor : MonoBehaviour, ICharacterSensor
{
    public Character Character { get; private set; }
    public bool IsDetect => Character;

    private Character _originalCharacter;

    private void Awake()
    {
        _originalCharacter = GetComponentInParent<Character>();
    }

    private void OnTriggerStay(Collider other)
    {
        if (other.TryGetComponent(out Character character) && _originalCharacter != character)
            Character = character;
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.TryGetComponent(out Character character) && _originalCharacter != character)
            Clear();
    }

    public void Clear() => Character = null;
}
