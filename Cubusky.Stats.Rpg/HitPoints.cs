using System.Numerics;
using Chickensoft.Sync;

namespace Cubusky.Stats.Rpg;

public partial interface IHitPoints<TNumber>
    where TNumber : INumberBase<TNumber>;

/// <summary>An observable hit-points stat clamped to a min and max that can perform operations.</summary>
/// <param name="value">The initial value, which must be within the bounds.</param>
/// <param name="min">The inclusive minimum value.</param>
/// <param name="max">The inclusive maximum value.</param>
/// <param name="comparer">The comparer used for ordering; defaults to <see cref="Comparer{T}.Default"/>.</param>
[Stat]
public partial class HitPoints<TNumber>(TNumber value, TNumber min, TNumber max, Comparer<TNumber>? comparer = null) : ClampedStat<TNumber>(value, min, max, comparer), IPerform<HitPoints<TNumber>.SyncIsDeadOp>
    where TNumber : INumberBase<TNumber>
{
    /// <summary>An observable hit-points stat clamped between 0 and max that can perform operations.</summary>
    /// <inheritdoc cref="HitPoints{TNumber}(TNumber, TNumber, TNumber, Comparer{TNumber}?)"/>
    public HitPoints(TNumber value, TNumber max, Comparer<TNumber>? comparer = null)
        : this(value, TNumber.Zero, max, comparer) { }

    /// <summary>An observable hit-points stat set to max that can perform operations.</summary>
    /// <inheritdoc cref="HitPoints{TNumber}(TNumber, TNumber, Comparer{TNumber}?)"/>
    public HitPoints(TNumber value, Comparer<TNumber>? comparer = null)
        : this(value, value, comparer) { }

    /// <summary>An observable hit-points stat set to max that can perform operations.</summary>
    /// <inheritdoc cref="HitPoints{TNumber}(TNumber, Comparer{TNumber}?)"/>
    public static implicit operator HitPoints<TNumber>(TNumber value) => new(value);

    /// <summary>Gets whether the hit-points value is zero or negative.</summary>
    public bool IsDead => TNumber.IsZero(_value) || TNumber.IsNegative(_value);

    /// <summary>Represents a notification that the hit-points stat is zero or negative.</summary>
    protected readonly record struct IsDeadBroadcast(TNumber Value);

    private readonly record struct SyncIsDeadOp(Action<TNumber> Callback, Func<TNumber, bool> Condition);

    /// <inheritdoc />
    protected override void Perform(in SetValueOp op)
    {
        base.Perform(op);

        if (IsDead)
        {
            Subject.Broadcast(new IsDeadBroadcast(_value));
        }
    }

    void IPerform<SyncIsDeadOp>.Perform(in SyncIsDeadOp op)
    {
        if (op.Condition(_value))
        {
            op.Callback(_value);
        }
    }

    public partial class Binding
    {
        /// <summary>Invokes a callback immediately with the is dead state and again when the dead state changes.</summary>
        /// <param name="callback">The callback receiving the current value.</param>
        /// <param name="condition">An optional predicate that must return <see langword="true"/> for the callback to run.</param>
        /// <returns>This binding, for chaining additional registrations.</returns>
        public Binding OnIsDead(Action<TNumber> callback, Func<TNumber, bool>? condition = null)
        {
            AddCallback(
                delegate(in IsDeadBroadcast broadcast)
                {
                    callback(broadcast.Value);
                },
                delegate(in IsDeadBroadcast broadcast)
                {
                    return predicate(broadcast.Value);
                }
            );

            _subject!.Perform(new SyncIsDeadOp(callback, predicate));
            return this;

            bool predicate(TNumber value) => condition?.Invoke(value) ?? true;
        }
    }
}
