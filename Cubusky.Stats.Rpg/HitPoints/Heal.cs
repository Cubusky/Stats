using System.Numerics;
using Cubusky.BuildingBlocks;
using Cubusky.BuildingBlocks.Collections;

namespace Cubusky.Stats.Rpg.HitPoints;

/// <summary>Adds hit points up to the stat's maximum.</summary>
/// <param name="Value">The positive amount of hit points to heal.</param>
/// <param name="FromDeath">Whether healing can restore hit points from a dead state.</param>
public readonly record struct Heal<TNumber>(TNumber Value, bool FromDeath = false) : IOperation<HitPoints<TNumber>>
    where TNumber : INumberBase<TNumber>
{
    static Heal()
    {
        OperationMap.Shared.Add<HitPoints<TNumber>, Heal<TNumber>, HitPoints<TNumber>.Broadcaster>(Callback);
    }

    /// <summary>Applies this healing and broadcasts the operation.</summary>
    /// <param name="hitPoints">The hit points to update.</param>
    /// <param name="heal">The requested healing.</param>
    /// <param name="broadcaster">The broadcaster used to publish the operation.</param>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="Value"/> is negative.</exception>
    public static void Callback(HitPoints<TNumber> hitPoints, in Heal<TNumber> heal, HitPoints<TNumber>.Broadcaster broadcaster)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(heal.Value, nameof(heal.Value));
        if (heal.Value == TNumber.Zero)
        {
            return;
        }

        var wasDead = hitPoints.IsDead;
        if (wasDead && !heal.FromDeath)
        {
            return;
        }

        if (hitPoints.TrySet(hitPoints.Value + heal.Value, out var oldValue))
        {
            broadcaster.Broadcast(new Heal<TNumber>(hitPoints.Value - oldValue, wasDead));
        }
    }
}
