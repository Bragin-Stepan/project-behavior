using System;
using UnityEngine;

[Serializable]
public struct CharacterStatConfig
{
    [field: SerializeField] public float MoveSpeed { get; private set; }
    [field: SerializeField] public float RotateSpeed { get; private set; }
}