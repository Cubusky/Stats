using System.Numerics;

namespace Cubusky.Stats.Rpg;

public partial interface IWeight<TNumber>
    where TNumber : INumberBase<TNumber>;

/// <summary>An observable weight stat clamped to a min and max that can perform operations.</summary>
/// <param name="value">The initial value, which must be within the bounds.</param>
/// <param name="min">The inclusive minimum value.</param>
/// <param name="max">The inclusive maximum value.</param>
/// <param name="comparer">The comparer used for ordering; defaults to <see cref="Comparer{T}.Default"/>.</param>
[Stat]
public partial class Weight<TNumber>(TNumber value, TNumber min, TNumber max, Comparer<TNumber>? comparer = null) : ClampedStat<TNumber>(value, min, max, comparer)
    where TNumber : INumberBase<TNumber>
{
    /// <summary>An observable weight stat clamped between 0 and max that can perform operations.</summary>
    /// <inheritdoc cref="Weight{TNumber}(TNumber, TNumber, TNumber, Comparer{TNumber}?)"/>
    public Weight(TNumber value, TNumber max, Comparer<TNumber>? comparer = null)
        : this(value, TNumber.Zero, max, comparer) { }

    /// <summary>An observable weight stat set to max that can perform operations.</summary>
    /// <inheritdoc cref="Weight{TNumber}(TNumber, TNumber, Comparer{TNumber}?)"/>
    public Weight(TNumber value, Comparer<TNumber>? comparer = null)
        : this(value, value, comparer) { }

    /// <summary>An observable weight stat set to max that can perform operations.</summary>
    /// <inheritdoc cref="Weight{TNumber}(TNumber, Comparer{TNumber}?)"/>
    public static implicit operator Weight<TNumber>(TNumber value) => new(value);
}
