using UnityEngine;

public class CharacterControlSwitcher
{
    public bool TrySwitch(ref Character player, ref Character target)
    {
        if (target == null || player == null)
            return false;

        Character oldPlayer = player;
        player = target;

        player.Behaviour.TakeControl
        (
            new BehaviourStateDictionary(
                new MovePlayerBehaviour(player),
                new MovePlayerBehaviour(player),
                new MovePlayerBehaviour(player)
            )
        );

        oldPlayer.Behaviour.ResetControl();

        return true;
    }
}
