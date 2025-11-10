using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Game : MonoBehaviour
{
    [SerializeField] private Character _startCharacterPrefab;
    [SerializeField] private Transform _playerSpawnPoint;
    [SerializeField] private List<CharacterAISpawner> _enemySpawner;

    private Level _level;

    private void Start()
    {
        SpawnEnemy();

        Character player = InitPlayer();

        _level = GetComponent<Level>();
        _level.Initialize(player);
    }

    private Character InitPlayer()
    {
        Character player = Instantiate(_startCharacterPrefab, _playerSpawnPoint.position, Quaternion.identity);

        BehaviourStateDictionary playerBehaviourConfig = new BehaviourStateDictionary
        (
            idle: new MovePlayerBehaviour(player),
            move: new MovePlayerBehaviour(player),
            alert: new MovePlayerBehaviour(player)
        );

        BehaviourStateDictionary aiBehaviourConfig = new BehaviourStateDictionary
        (
            idle: new WanderAIBehaviour(player, 2f),
            move: new WanderAIBehaviour(player, 2f),
            alert: new FleeAIBehaviour(player)
        );

        player.Initialize(aiBehaviourConfig);
        player.Behaviour.TakeControl(playerBehaviourConfig);

        return player;
    }

    private void SpawnEnemy()
    {
        foreach (CharacterAISpawner spawner in _enemySpawner)
            spawner.Spawn();
    }
}

// Такая матрешка прям очень не нравиться, нормально ли подобное при инициализации?
// Предполагаю что они долны идти от каких то общих конфигов