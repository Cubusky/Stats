namespace Cubusky.Stats.Rpg.Tests;

// OperationMap.Shared is populated by operation type initializers and does not support concurrent registration.
[CollectionDefinition(Name)]
public sealed class RpgOperationCollection
{
    public const string Name = "RPG operations";
}
