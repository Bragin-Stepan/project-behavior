
public interface IPlaylable
{

}

public interface ICapturable
{
    bool IsCaptured { get; }
    void Capture(BehaviourStateDictionary behaviourDictionary);
    void Uncapture();
}

public interface ICharacter
{
    void Initialize(BehaviourStateDictionary behaviourDictionary);
    void Kill();
}

// ICharacter пока костыльный, так как нет других систем