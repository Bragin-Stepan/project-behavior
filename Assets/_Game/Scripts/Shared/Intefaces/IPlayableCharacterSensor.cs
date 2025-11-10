using System.Collections.Generic;

public interface IPlayableCharacterSensor : ISensor
{
    Character Character { get; }
}