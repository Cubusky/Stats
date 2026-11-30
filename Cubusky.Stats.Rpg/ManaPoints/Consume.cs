using System.Numerics;
using Cubusky.BuildingBlocks;
using Cubusky.BuildingBlocks.Collections;

namespace Cubusky.Stats.Rpg.ManaPoints;

/// <summary>Subtracts mana points down to the stat's minimum.</summary>
/// <param name="Value">The positive amount of mana points to consume.</param>
public readonly record struct Consume<TNumber>(TNumber Value) : IOperation<ManaPoints<TNumber>>
    where TNumber : INumberBase<TNumber>
{
    static Consume()
    {
        OperationMap.Shared.Add<ManaPoints<TNumber>, Consume<TNumber>, ManaPoints<TNumber>.Broadcaster>(Callback);
    }

    /// <summary>Applies this consumption and broadcasts the operation.</summary>
    /// <param name="manaPoints">The mana points to update.</param>
    /// <param name="consume">The requested amount to consume.</param>
    /// <param name="broadcaster">The broadcaster used to publish the operation.</param>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="Value"/> is negative.</exception>
    public static void Callback(ManaPoints<TNumber> manaPoints, in Consume<TNumber> consume, ManaPoints<TNumber>.Broadcaster broadcaster)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(consume.Value, nameof(consume.Value));
        if (consume.Value == TNumber.Zero)
        {
            return;
        }

        if (manaPoints.TrySet(manaPoints.Value - consume.Value, out var oldValue))
        {
            broadcaster.Broadcast(new Consume<TNumber>(oldValue - manaPoints.Value));
        }
    }
}
