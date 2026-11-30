using System.Numerics;
using Cubusky.BuildingBlocks;
using Cubusky.BuildingBlocks.Collections;

namespace Cubusky.Stats.Rpg.HitPoints;

/// <summary>Sets dead hit points to a positive value.</summary>
/// <param name="Value">The positive hit points value to set when reviving.</param>
public readonly record struct Revive<TNumber>(TNumber Value) : IOperation<HitPoints<TNumber>>
    where TNumber : INumberBase<TNumber>
{
    static Revive()
    {
        OperationMap.Shared.Add<HitPoints<TNumber>, Revive<TNumber>, HitPoints<TNumber>.Broadcaster>(Callback);
    }

    /// <summary>Applies this revival and broadcasts the operation.</summary>
    /// <param name="hitPoints">The hit points to update.</param>
    /// <param name="revive">The requested revival.</param>
    /// <param name="broadcaster">The broadcaster used to publish the operation.</param>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="Value"/> is negative.</exception>
    public static void Callback(HitPoints<TNumber> hitPoints, in Revive<TNumber> revive, HitPoints<TNumber>.Broadcaster broadcaster)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(revive.Value, nameof(revive.Value));
        if (revive.Value == TNumber.Zero)
        {
            return;
        }

        if (!hitPoints.IsDead)
        {
            return;
        }

        if (hitPoints.TrySet(revive.Value, out var oldValue))
        {
            broadcaster.Broadcast(new Revive<TNumber>(hitPoints.Value - oldValue));
        }
    }
}
