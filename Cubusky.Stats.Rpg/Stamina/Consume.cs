using System.Numerics;
using Cubusky.BuildingBlocks;
using Cubusky.BuildingBlocks.Collections;

namespace Cubusky.Stats.Rpg.Stamina;

/// <summary>Subtracts stamina down to the stat's minimum.</summary>
/// <param name="Value">The positive amount of stamina to consume.</param>
public readonly record struct Consume<TNumber>(TNumber Value) : IOperation<Stamina<TNumber>>
    where TNumber : INumberBase<TNumber>
{
    static Consume()
    {
        OperationMap.Shared.Add<Stamina<TNumber>, Consume<TNumber>, Stamina<TNumber>.Broadcaster>(Callback);
    }

    /// <summary>Applies this consumption and broadcasts the operation.</summary>
    /// <param name="stamina">The stamina to update.</param>
    /// <param name="consume">The requested amount to consume.</param>
    /// <param name="broadcaster">The broadcaster used to publish the operation.</param>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="Value"/> is negative.</exception>
    public static void Callback(Stamina<TNumber> stamina, in Consume<TNumber> consume, Stamina<TNumber>.Broadcaster broadcaster)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(consume.Value, nameof(consume.Value));
        if (consume.Value == TNumber.Zero)
        {
            return;
        }

        if (stamina.TrySet(stamina.Value - consume.Value, out var oldValue))
        {
            broadcaster.Broadcast(new Consume<TNumber>(oldValue - stamina.Value));
        }
    }
}
