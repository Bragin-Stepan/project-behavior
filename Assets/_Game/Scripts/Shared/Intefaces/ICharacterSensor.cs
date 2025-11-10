using System.Collections.Generic;

public interface ICharacterSensor : ISensor
{
    Character Character { get; }
}