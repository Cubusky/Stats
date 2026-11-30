using System.Numerics;
using Chickensoft.Sync;

namespace Cubusky.Stats.Rpg;

public partial interface IManaPoints<TNumber>
    where TNumber : INumberBase<TNumber>;

/// <summary>An observable mana-points stat clamped to a min and max that can perform operations.</summary>
/// <param name="value">The initial value, which must be within the bounds.</param>
/// <param name="min">The inclusive minimum value.</param>
/// <param name="max">The inclusive maximum value.</param>
/// <param name="comparer">The comparer used for ordering; defaults to <see cref="Comparer{T}.Default"/>.</param>
[Stat]
public partial class ManaPoints<TNumber>(TNumber value, TNumber min, TNumber max, Comparer<TNumber>? comparer = null) : ClampedStat<TNumber>(value, min, max, comparer), IPerform<ManaPoints<TNumber>.SyncIsDepletedOp>
    where TNumber : INumberBase<TNumber>
{
    /// <summary>An observable mana-points stat clamped between 0 and max that can perform operations.</summary>
    /// <inheritdoc cref="ManaPoints{TNumber}(TNumber, TNumber, TNumber, Comparer{TNumber}?)"/>
    public ManaPoints(TNumber value, TNumber max, Comparer<TNumber>? comparer = null)
        : this(value, TNumber.Zero, max, comparer) { }

    /// <summary>An observable mana-points stat set to max that can perform operations.</summary>
    /// <inheritdoc cref="ManaPoints{TNumber}(TNumber, TNumber, Comparer{TNumber}?)"/>
    public ManaPoints(TNumber value, Comparer<TNumber>? comparer = null)
        : this(value, value, comparer) { }

    /// <summary>An observable mana-points stat set to max that can perform operations.</summary>
    /// <inheritdoc cref="ManaPoints{TNumber}(TNumber, Comparer{TNumber}?)"/>
    public static implicit operator ManaPoints<TNumber>(TNumber value) => new(value);

    /// <summary>Gets whether the mana-points value is zero or negative.</summary>
    public bool IsDepleted => TNumber.IsZero(_value) || TNumber.IsNegative(_value);

    /// <summary>Represents a notification that the mana-points stat is zero or negative.</summary>
    protected readonly record struct IsDepletedBroadcast(TNumber Value);

    private readonly record struct SyncIsDepletedOp(Action<TNumber> Callback, Func<TNumber, bool> Condition);

    /// <inheritdoc />
    protected override void Perform(in SetValueOp op)
    {
        base.Perform(op);

        if (IsDepleted)
        {
            Subject.Broadcast(new IsDepletedBroadcast(_value));
        }
    }

    void IPerform<SyncIsDepletedOp>.Perform(in SyncIsDepletedOp op)
    {
        if (op.Condition(_value))
        {
            op.Callback(_value);
        }
    }

    public partial class Binding
    {
        /// <summary>Invokes a callback immediately with the is depleted state and again when the depleted state changes.</summary>
        /// <param name="callback">The callback receiving the current value.</param>
        /// <param name="condition">An optional predicate that must return <see langword="true"/> for the callback to run.</param>
        /// <returns>This binding, for chaining additional registrations.</returns>
        public Binding OnIsDepleted(Action<TNumber> callback, Func<TNumber, bool>? condition = null)
        {
            AddCallback(
                delegate(in IsDepletedBroadcast broadcast)
                {
                    callback(broadcast.Value);
                },
                delegate(in IsDepletedBroadcast broadcast)
                {
                    return predicate(broadcast.Value);
                }
            );

            _subject!.Perform(new SyncIsDepletedOp(callback, predicate));
            return this;

            bool predicate(TNumber value) => condition?.Invoke(value) ?? true;
        }
    }
}
