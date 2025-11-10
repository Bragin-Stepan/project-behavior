using System.Collections.Generic;
using UnityEngine;

public class CharacterBehaviour
{
    private BehaviourStateDictionary _currentDictionary;
    public readonly BehaviourStateDictionary DefaultDictionary;
    public IBehavior CurrentBehaviour { get; private set; }

    public CharacterBehaviour(BehaviourStateDictionary dictionary)
    {
        _currentDictionary = dictionary;
        DefaultDictionary = dictionary;

        SwitchByState(CharacterStateType.Idle);
    }

    public void SwitchByState(CharacterStateType stateType)
    {
        if (CurrentBehaviour != null)
            CurrentBehaviour.OnExit();

        CurrentBehaviour = _currentDictionary.Dictionary[stateType];
        CurrentBehaviour.OnEnter();
    }

    public void TakeControl(BehaviourStateDictionary behaviours)
    {
        CurrentBehaviour.OnExit();
        _currentDictionary = behaviours;
        SwitchByState(CharacterStateType.Idle);
    }

    public void ResetControl()
    {
        CurrentBehaviour.OnExit();
        _currentDictionary = DefaultDictionary;
        SwitchByState(CharacterStateType.Idle);
    }

    public void Change(CharacterStateType stateType, IBehavior behaviour)
        => _currentDictionary.Dictionary[stateType] = behaviour;

    public void Update() => CurrentBehaviour.Update();

    public void FixedUpdate() => CurrentBehaviour.FixedUpdate();
}



