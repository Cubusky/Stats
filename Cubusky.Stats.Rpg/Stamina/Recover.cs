using System.Numerics;
using Cubusky.BuildingBlocks;
using Cubusky.BuildingBlocks.Collections;

namespace Cubusky.Stats.Rpg.Stamina;

/// <summary>Adds stamina up to the stat's maximum.</summary>
/// <param name="Value">The positive amount of stamina to recover.</param>
/// <param name="FromExhaustion">Whether recovery can restore stamina from an exhausted state.</param>
public readonly record struct Recover<TNumber>(TNumber Value, bool FromExhaustion = false) : IOperation<Stamina<TNumber>>
    where TNumber : INumberBase<TNumber>
{
    static Recover()
    {
        OperationMap.Shared.Add<Stamina<TNumber>, Recover<TNumber>, Stamina<TNumber>.Broadcaster>(Callback);
    }

    /// <summary>Applies this recovery and broadcasts the operation.</summary>
    /// <param name="stamina">The stamina to update.</param>
    /// <param name="recover">The requested recovery.</param>
    /// <param name="broadcaster">The broadcaster used to publish the operation.</param>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="Value"/> is negative.</exception>
    public static void Callback(Stamina<TNumber> stamina, in Recover<TNumber> recover, Stamina<TNumber>.Broadcaster broadcaster)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(recover.Value, nameof(recover.Value));
        if (recover.Value == TNumber.Zero)
        {
            return;
        }

        var wasExhausted = stamina.IsExhausted;
        if (wasExhausted && !recover.FromExhaustion)
        {
            return;
        }

        if (stamina.TrySet(stamina.Value + recover.Value, out var oldValue))
        {
            broadcaster.Broadcast(new Recover<TNumber>(stamina.Value - oldValue, wasExhausted));
        }
    }
}
