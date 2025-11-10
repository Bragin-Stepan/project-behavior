using UnityEngine;

[SelectionBase]
public class Character : MonoBehaviour
{
    [field: SerializeField] public CharacterStatConfig Config { get; private set; }

    public CharacterVFX VFX { get; private set; }
    public CharacterBehaviour Behaviour { get; private set; }

    private void Awake()
    {
        VFX = GetComponentInChildren<CharacterVFX>();
    }

    private void Update()
    {
        Behaviour.Update();
    }

    private void FixedUpdate()
    {
        Behaviour.FixedUpdate();
    }

    public void Initialize(BehaviourStateDictionary behaviourDictionary)
    {
        Behaviour = new CharacterBehaviour(behaviourDictionary);
    }

    public void Kill()
    {
        VFX.DestroyEffect();
        Destroy(gameObject);
    }
}