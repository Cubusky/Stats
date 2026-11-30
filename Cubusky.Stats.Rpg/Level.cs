using System.Numerics;

namespace Cubusky.Stats.Rpg;

public partial interface ILevel<TInteger>
    where TInteger : IBinaryInteger<TInteger>;

/// <summary>An observable level stat clamped to a min and max that can perform operations.</summary>
/// <param name="value">The initial value, which must be within the bounds.</param>
/// <param name="min">The inclusive minimum value.</param>
/// <param name="max">The inclusive maximum value.</param>
/// <param name="comparer">The comparer used for ordering; defaults to <see cref="Comparer{T}.Default"/>.</param>
[Stat]
public partial class Level<TInteger>(TInteger value, TInteger min, TInteger max, Comparer<TInteger>? comparer = null) : ClampedStat<TInteger>(value, min, max, comparer)
    where TInteger : IBinaryInteger<TInteger>
{
    /// <summary>An observable level stat clamped between 0 and max that can perform operations.</summary>
    /// <inheritdoc cref="Level{TInteger}(TInteger, TInteger, TInteger, Comparer{TInteger}?)"/>
    public Level(TInteger value, TInteger max, Comparer<TInteger>? comparer = null)
        : this(value, TInteger.Zero, max, comparer) { }

    /// <summary>An observable level stat set to max that can perform operations.</summary>
    /// <inheritdoc cref="Level{TInteger}(TInteger, TInteger, Comparer{TInteger}?)"/>
    public Level(TInteger value, Comparer<TInteger>? comparer = null)
        : this(value, value, comparer) { }

    /// <summary>An observable level stat set to max that can perform operations.</summary>
    /// <inheritdoc cref="Level{TInteger}(TInteger, Comparer{TInteger}?)"/>
    public static implicit operator Level<TInteger>(TInteger value) => new(value);
}
