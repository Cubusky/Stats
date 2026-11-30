using System.Numerics;
using Cubusky.BuildingBlocks;
using Cubusky.BuildingBlocks.Collections;

namespace Cubusky.Stats.Rpg.ManaPoints;

/// <summary>Adds mana points up to the stat's maximum.</summary>
/// <param name="Value">The positive amount of mana points to recover.</param>
/// <param name="FromDepletion">Whether recovery can restore mana from a depleted state.</param>
public readonly record struct Recover<TNumber>(TNumber Value, bool FromDepletion = false) : IOperation<ManaPoints<TNumber>>
    where TNumber : INumberBase<TNumber>
{
    static Recover()
    {
        OperationMap.Shared.Add<ManaPoints<TNumber>, Recover<TNumber>, ManaPoints<TNumber>.Broadcaster>(Callback);
    }

    /// <summary>Applies this recovery and broadcasts the operation.</summary>
    /// <param name="manaPoints">The mana points to update.</param>
    /// <param name="recover">The requested recovery.</param>
    /// <param name="broadcaster">The broadcaster used to publish the operation.</param>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="Value"/> is negative.</exception>
    public static void Callback(ManaPoints<TNumber> manaPoints, in Recover<TNumber> recover, ManaPoints<TNumber>.Broadcaster broadcaster)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(recover.Value, nameof(recover.Value));
        if (recover.Value == TNumber.Zero)
        {
            return;
        }

        var wasDepleted = manaPoints.IsDepleted;
        if (wasDepleted && !recover.FromDepletion)
        {
            return;
        }

        if (manaPoints.TrySet(manaPoints.Value + recover.Value, out var oldValue))
        {
            broadcaster.Broadcast(new Recover<TNumber>(manaPoints.Value - oldValue, wasDepleted));
        }
    }
}
