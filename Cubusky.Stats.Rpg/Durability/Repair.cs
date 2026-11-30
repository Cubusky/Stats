using System.Numerics;
using Cubusky.BuildingBlocks;
using Cubusky.BuildingBlocks.Collections;

namespace Cubusky.Stats.Rpg.Durability;

/// <summary>Adds durability up to the stat's maximum.</summary>
/// <param name="Value">The positive amount of durability to repair.</param>
public readonly record struct Repair<TNumber>(TNumber Value) : IOperation<Durability<TNumber>>
    where TNumber : INumberBase<TNumber>
{
    static Repair()
    {
        OperationMap.Shared.Add<Durability<TNumber>, Repair<TNumber>, Durability<TNumber>.Broadcaster>(Callback);
    }

    /// <summary>Applies this increase and broadcasts the operation.</summary>
    /// <param name="durability">The durability to update.</param>
    /// <param name="repair">The requested increase.</param>
    /// <param name="broadcaster">The broadcaster used to publish the operation.</param>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="Value"/> is negative.</exception>
    public static void Callback(Durability<TNumber> durability, in Repair<TNumber> repair, Durability<TNumber>.Broadcaster broadcaster)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(repair.Value, nameof(repair.Value));
        if (repair.Value == TNumber.Zero)
        {
            return;
        }

        if (durability.TrySet(durability.Value + repair.Value, out var oldValue))
        {
            broadcaster.Broadcast(new Repair<TNumber>(durability.Value - oldValue));
        }
    }
}
