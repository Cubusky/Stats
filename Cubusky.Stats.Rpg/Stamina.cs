using System.Numerics;
using Chickensoft.Sync;

namespace Cubusky.Stats.Rpg;

public partial interface IStamina<TNumber>
    where TNumber : INumberBase<TNumber>;

/// <summary>An observable stamina stat clamped to a min and max that can perform operations.</summary>
/// <param name="value">The initial value, which must be within the bounds.</param>
/// <param name="min">The inclusive minimum value.</param>
/// <param name="max">The inclusive maximum value.</param>
/// <param name="comparer">The comparer used for ordering; defaults to <see cref="Comparer{T}.Default"/>.</param>
[Stat]
public partial class Stamina<TNumber>(TNumber value, TNumber min, TNumber max, Comparer<TNumber>? comparer = null) : ClampedStat<TNumber>(value, min, max, comparer), IPerform<Stamina<TNumber>.SyncIsExhaustedOp>
    where TNumber : INumberBase<TNumber>
{
    /// <summary>An observable stamina stat clamped between 0 and max that can perform operations.</summary>
    /// <inheritdoc cref="Stamina{TNumber}(TNumber, TNumber, TNumber, Comparer{TNumber}?)"/>
    public Stamina(TNumber value, TNumber max, Comparer<TNumber>? comparer = null)
        : this(value, TNumber.Zero, max, comparer) { }

    /// <summary>An observable stamina stat set to max that can perform operations.</summary>
    /// <inheritdoc cref="Stamina{TNumber}(TNumber, TNumber, Comparer{TNumber}?)"/>
    public Stamina(TNumber value, Comparer<TNumber>? comparer = null)
        : this(value, value, comparer) { }

    /// <summary>An observable stamina stat set to max that can perform operations.</summary>
    /// <inheritdoc cref="Stamina{TNumber}(TNumber, Comparer{TNumber}?)"/>
    public static implicit operator Stamina<TNumber>(TNumber value) => new(value);

    /// <summary>Gets whether the stamina value is zero or negative.</summary>
    public bool IsExhausted => TNumber.IsZero(_value) || TNumber.IsNegative(_value);

    /// <summary>Represents a notification that the stamina stat is zero or negative.</summary>
    protected readonly record struct IsExhaustedBroadcast(TNumber Value);

    private readonly record struct SyncIsExhaustedOp(Action<TNumber> Callback, Func<TNumber, bool> Condition);

    /// <inheritdoc />
    protected override void Perform(in SetValueOp op)
    {
        base.Perform(op);

        if (IsExhausted)
        {
            Subject.Broadcast(new IsExhaustedBroadcast(_value));
        }
    }

    void IPerform<SyncIsExhaustedOp>.Perform(in SyncIsExhaustedOp op)
    {
        if (op.Condition(_value))
        {
            op.Callback(_value);
        }
    }

    public partial class Binding
    {
        /// <summary>Invokes a callback immediately with the is exhausted state and again when the exhausted state changes.</summary>
        /// <param name="callback">The callback receiving the current value.</param>
        /// <param name="condition">An optional predicate that must return <see langword="true"/> for the callback to run.</param>
        /// <returns>This binding, for chaining additional registrations.</returns>
        public Binding OnIsExhausted(Action<TNumber> callback, Func<TNumber, bool>? condition = null)
        {
            AddCallback(
                delegate(in IsExhaustedBroadcast broadcast)
                {
                    callback(broadcast.Value);
                },
                delegate(in IsExhaustedBroadcast broadcast)
                {
                    return predicate(broadcast.Value);
                }
            );

            _subject!.Perform(new SyncIsExhaustedOp(callback, predicate));
            return this;

            bool predicate(TNumber value) => condition?.Invoke(value) ?? true;
        }
    }
}
