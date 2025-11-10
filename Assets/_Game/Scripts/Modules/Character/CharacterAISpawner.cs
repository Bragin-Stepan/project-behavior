using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[SelectionBase]
public class CharacterAISpawner : MonoBehaviour
{
    [SerializeField] private Character _characterPrefab;
    [SerializeField] private Transform _spawnPoint;

    [SerializeField] private CharacterBehaviourType _idleBehaviourType;
    [SerializeField] private CharacterBehaviourType _moveBehaviourType;
    [SerializeField] private CharacterBehaviourType _alertBehaviourType;

    [SerializeField] private List<Transform> _patrolPoints;

    private bool _isAlert = false;
    private Character _character;
    private BehaviourAIFactory _behaviourFactory;

    private void Awake()
    {
        _behaviourFactory = new BehaviourAIFactory(_patrolPoints);
    }

    private void Update()
    {
        if (_character == null)
            return;

        SwitchStateProcess();
    }

    public Character Spawn()
    {
        _character = Instantiate(_characterPrefab, _spawnPoint.position, Quaternion.identity);

        IBehavior idleBehaviour = _behaviourFactory.CreateByState(_idleBehaviourType, _character);
        IBehavior moveBehaviour = _behaviourFactory.CreateByState(_moveBehaviourType, _character);
        IBehavior alertBehaviour = _behaviourFactory.CreateByState(_alertBehaviourType, _character);

        _character.Initialize(new BehaviourStateDictionary(idleBehaviour, moveBehaviour, alertBehaviour));
        _character.Behaviour.SwitchByState(CharacterStateType.Move);

        return _character;
    }

    private void SwitchStateProcess()
    {
        Transform targetTransform = TryGetTargetTransform();

        if (targetTransform != null)
        {
            if (!_isAlert)
            {
                _character.Behaviour.SwitchByState(CharacterStateType.Alert);
                _isAlert = true;
            }

            OnAim(targetTransform);
        }
        else if (targetTransform == null && _isAlert)
        {
            _character.Behaviour.SwitchByState(CharacterStateType.Move);
            _isAlert = false;
        }
    }

    private Transform TryGetTargetTransform()
    {
        ICharacterSensor sensor = _character.GetComponentInChildren<ICharacterSensor>();

        if (sensor?.Character?.Behaviour?.CurrentBehaviour is IPlaylable)
            return sensor.Character.transform;

        return null;
    }

    private void OnAim(Transform targetTransform)
    {
        if (_character.Behaviour.CurrentBehaviour is IAimable aimable)
            aimable.AimTo(targetTransform.position);
    }
}

// Чет я так и не понял как нормально и универасально сделать тут
// возможно это будет возможно через события и дженерики

// Поиск сделал через цепочку IPlaylable в CurrentBehaviour
// я пробывал другие варианты, но там были проблемы и по этому на данный момент привязал к CurrentBehaviour

// В общем играл с интерфейсами и проиграл :D