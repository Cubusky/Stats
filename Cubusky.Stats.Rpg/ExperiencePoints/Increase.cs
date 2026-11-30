using System.Numerics;
using Cubusky.BuildingBlocks;
using Cubusky.BuildingBlocks.Collections;

namespace Cubusky.Stats.Rpg.ExperiencePoints;

/// <summary>Adds experience points up to the stat's maximum.</summary>
/// <param name="Value">The positive amount of experience points to add.</param>
/// <param name="Loops">The number of bound crossings to apply as level advances.</param>
public readonly record struct Increase<TNumber>(TNumber Value, int Loops = 0) : IOperation<ExperiencePoints<TNumber>>
    where TNumber : INumberBase<TNumber>
{
    static Increase()
    {
        OperationMap.Shared.Add<ExperiencePoints<TNumber>, Increase<TNumber>, ExperiencePoints<TNumber>.Broadcaster>(Callback);
    }

    /// <summary>Applies this increase and broadcasts the operation.</summary>
    /// <param name="experiencePoints">The experience points to update.</param>
    /// <param name="increase">The requested increase.</param>
    /// <param name="broadcaster">The broadcaster used to publish the operation.</param>
    /// <exception cref="ArgumentOutOfRangeException"><see cref="Value"/> is negative.</exception>
    public static void Callback(ExperiencePoints<TNumber> experiencePoints, in Increase<TNumber> increase, ExperiencePoints<TNumber>.Broadcaster broadcaster)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(increase.Value, nameof(increase.Value));
        if (increase.Value == TNumber.Zero)
        {
            return;
        }

        var (min, max) = (experiencePoints.Min, experiencePoints.Max);
        var minMaxDelta = max - min;
        var total = experiencePoints.Value + increase.Value;

        // Saturating: an enormous loop count simply exceeds increase.Loops instead of throwing.
        var loops = int.CreateSaturating((total - min) / minMaxDelta); // Account for cases where min is not zero
        if (loops > increase.Loops)
        {
            if (experiencePoints.TrySet(max, out var oldValue))
            {
                total = max - oldValue;

                var value = loops == 0 ? total : total + minMaxDelta * TNumber.CreateChecked(increase.Loops);
                broadcaster.Broadcast(new Increase<TNumber>(value, increase.Loops));
            }
        }
        else
        {
            experiencePoints.Value = loops == 0 ? total : total - minMaxDelta * TNumber.CreateChecked(loops);
            broadcaster.Broadcast(new Increase<TNumber>(increase.Value, loops));
        }
    }
}
