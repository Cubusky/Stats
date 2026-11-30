using System.Numerics;

namespace Cubusky.Stats.Rpg;

public partial interface IExperiencePoints<TNumber>
    where TNumber : INumberBase<TNumber>;

/// <summary>An observable experience-points stat clamped to a min and max that can perform operations.</summary>
/// <param name="value">The initial value, which must be within the bounds.</param>
/// <param name="min">The inclusive minimum value.</param>
/// <param name="max">The inclusive maximum value.</param>
/// <param name="comparer">The comparer used for ordering; defaults to <see cref="Comparer{T}.Default"/>.</param>
[Stat]
public partial class ExperiencePoints<TNumber>(TNumber value, TNumber min, TNumber max, Comparer<TNumber>? comparer = null) : ClampedStat<TNumber>(value, min, max, comparer)
    where TNumber : INumberBase<TNumber>
{
    /// <summary>An observable experience-points stat clamped between 0 and max that can perform operations.</summary>
    /// <inheritdoc cref="ExperiencePoints{TNumber}(TNumber, TNumber, TNumber, Comparer{TNumber}?)"/>
    public ExperiencePoints(TNumber value, TNumber max, Comparer<TNumber>? comparer = null)
        : this(value, TNumber.Zero, max, comparer) { }

    /// <summary>An observable experience-points stat set to max that can perform operations.</summary>
    /// <inheritdoc cref="ExperiencePoints{TNumber}(TNumber, TNumber, Comparer{TNumber}?)"/>
    public ExperiencePoints(TNumber value, Comparer<TNumber>? comparer = null)
        : this(value, value, comparer) { }

    /// <summary>An observable experience-points stat set to max that can perform operations.</summary>
    /// <inheritdoc cref="ExperiencePoints{TNumber}(TNumber, Comparer{TNumber}?)"/>
    public static implicit operator ExperiencePoints<TNumber>(TNumber value) => new(value);
}
