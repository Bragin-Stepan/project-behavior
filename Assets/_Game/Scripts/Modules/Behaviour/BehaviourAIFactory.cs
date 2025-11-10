using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BehaviourAIFactory
{
    private readonly List<Transform> _patrolPoints;

    public BehaviourAIFactory(List<Transform> patrolPoints)
    {
        _patrolPoints = patrolPoints;
    }

    public IBehavior CreateByState
    (
        CharacterBehaviourType stateType,
        Character character,
        float timeTo = 3f
    )
    {
        switch (stateType)
        {
            case CharacterBehaviourType.Stay:
                return new StayAIBehaviour(character);

            case CharacterBehaviourType.PatrolPoints:
                return new PatrolPointsAIBehaviour(character, _patrolPoints);

            case CharacterBehaviourType.Wander:
                return new WanderAIBehaviour(character, timeTo);

            case CharacterBehaviourType.AgroCharge:
                return new AgroChargeAIBehaviour(character);

            case CharacterBehaviourType.Flee:
                return new FleeAIBehaviour(character);

            case CharacterBehaviourType.Detonation:
                return new DetonationAIBehaviour(character, timeTo);

            default:
                return new StayAIBehaviour(character);
        }
    }
}

// ps

// Наверное для factory рано, но прям костыльно без него было