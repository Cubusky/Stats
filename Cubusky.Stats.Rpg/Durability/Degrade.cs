using System.Numerics;
using Cubusky.BuildingBlocks;
using Cubusky.BuildingBlocks.Collections;

namespace Cubusky.Stats.Rpg.Durability;

/// <summary>Subtracts durability up to the stat's minimum.</summary>
/// <param name="Value">The positive amount of durability to degrade.</param>
public readonly record struct Degrade<TNumber>(TNumber Value) : IOperation<Durability<TNumber>>
    where TNumber : INumberBase<TNumber>
{
    static Degrade()
    {
        OperationMap.Shared.Add<Durability<TNumber>, Degrade<TNumber>, Durability<TNumber>.Broadcaster>(Callback);
    }

    /// <summary>Applies this decrease and broadcasts the operation.</summary>
    /// <param name="durability">The durability to update.</param>
    /// <param name="degrade">The requested decrease.</param>
    /// <param name="broadcaster">The broadcaster used to publish the operation.</param>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="Value"/> is negative.</exception>
    public static void Callback(Durability<TNumber> durability, in Degrade<TNumber> degrade, Durability<TNumber>.Broadcaster broadcaster)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(degrade.Value, nameof(degrade.Value));
        if (degrade.Value == TNumber.Zero)
        {
            return;
        }

        if (durability.TrySet(durability.Value - degrade.Value, out var oldValue))
        {
            broadcaster.Broadcast(new Degrade<TNumber>(oldValue - durability.Value));
        }
    }
}
