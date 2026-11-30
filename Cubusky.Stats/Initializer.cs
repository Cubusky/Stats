using System.Runtime.CompilerServices;

namespace Cubusky.Stats;

/// <summary>Ensures a value type's static constructor has run.</summary>
/// <typeparam name="TValueType">The value type to initialize.</typeparam>
public static class Initializer<TValueType>
    where TValueType : struct
{
    static Initializer() => RuntimeHelpers.RunClassConstructor(typeof(TValueType).TypeHandle);

    /// <summary>Triggers initialization of this type before returning.</summary>
    public static void Ensure() { }
}
