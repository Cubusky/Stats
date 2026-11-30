namespace Cubusky.Stats.Tests;

// OperationMap.Shared is populated by operation type initializers and does not support concurrent registration.
[CollectionDefinition(Name)]
public sealed class OperationCollection
{
    public const string Name = "Stat operations";
}
