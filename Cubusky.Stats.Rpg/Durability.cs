using System.Numerics;

namespace Cubusky.Stats.Rpg;

public partial interface IDurability<TNumber>
    where TNumber : INumberBase<TNumber>;

/// <summary>An observable durability stat clamped to a min and max that can perform operations.</summary>
/// <param name="value">The initial value, which must be within the bounds.</param>
/// <param name="min">The inclusive minimum value.</param>
/// <param name="max">The inclusive maximum value.</param>
/// <param name="comparer">The comparer used for ordering; defaults to <see cref="Comparer{T}.Default"/>.</param>
[Stat]
public partial class Durability<TNumber>(TNumber value, TNumber min, TNumber max, Comparer<TNumber>? comparer = null) : ClampedStat<TNumber>(value, min, max, comparer)
    where TNumber : INumberBase<TNumber>
{
    /// <summary>An observable durability stat clamped between a 0 and max that can perform operations.</summary>
    /// <inheritdoc cref="Durability{TNumber}(TNumber, TNumber, TNumber, Comparer{TNumber}?)" />
    public Durability(TNumber value, TNumber max, Comparer<TNumber>? comparer = null)
        : this(value, TNumber.Zero, max, comparer) { }

    /// <summary>An observable durability stat set to max that can perform operations.</summary>
    /// <inheritdoc cref="Durability{TNumber}(TNumber, TNumber, Comparer{TNumber}?)" />
    public Durability(TNumber value, Comparer<TNumber>? comparer = null)
        : this(value, value, comparer) { }

    /// <summary>An observable durability stat set to max that can perform operations.</summary>
    /// <inheritdoc cref="Durability{TNumber}(TNumber, Comparer{TNumber}?)" />
    public static implicit operator Durability<TNumber>(TNumber value) => new(value);
}
