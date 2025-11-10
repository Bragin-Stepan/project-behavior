using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public struct BehaviourStateDictionary
{
    public BehaviourStateDictionary(IBehavior idle, IBehavior move, IBehavior alert)
    {
        Dictionary = new Dictionary<CharacterStateType, IBehavior>();

        Dictionary[CharacterStateType.Idle] = idle;
        Dictionary[CharacterStateType.Move] = move;
        Dictionary[CharacterStateType.Alert] = alert;
    }

    public Dictionary<CharacterStateType, IBehavior> Dictionary;
}
