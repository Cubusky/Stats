using Chickensoft.Sync;
using Chickensoft.Sync.Primitives;
using Cubusky.BuildingBlocks;

namespace Cubusky.Stats;

/// <inheritdoc cref="ClampedStat{TValue}" />
public interface IClampedStat<TValue> : IStat<TValue>, IOperator<ClampedStat<TValue>>, IAutoObject<ClampedStat<TValue>.Binding>, IDisposable
{
    /// <summary>Gets the inclusive lower bound.</summary>
    TValue Min { get; }

    /// <summary>Gets the inclusive upper bound.</summary>
    TValue Max { get; }

    /// <summary>Gets the comparer used to compare values and enforce bounds.</summary>
    IComparer<TValue> Comparer { get; }

    /// <inheritdoc cref="IOperator{T}.Perform{TOperation}" />
    new void Perform<TOperation>(in TOperation operation)
        where TOperation : struct, IOperation<ClampedStat<TValue>>
    {
        ((IOperator<ClampedStat<TValue>>)this).Perform(in operation);
    }

    /// <inheritdoc cref="IAutoObject{TBinding}.Bind" />
    new ClampedStat<TValue>.Binding Bind();
}

/// <summary>An observable stat clamped to a min and a max that can perform operations.</summary>
public class ClampedStat<TValue> : Stat<TValue>, IClampedStat<TValue>, IPerform<ClampedStat<TValue>.SetMinOp>, IPerform<ClampedStat<TValue>.SetMaxOp>, IPerform<ClampedStat<TValue>.SyncMinOp>, IPerform<ClampedStat<TValue>.SyncMaxOp>, IPerform<ClampedStat<TValue>.SyncIsMinOp>, IPerform<ClampedStat<TValue>.SyncIsMaxOp>, IAutoObject<ClampedStat<TValue>.Binding>, IDisposable
{
    /// <summary>Initializes a stat with an initial value and explicit bounds.</summary>
    /// <param name="value">The initial value, which must be within the bounds.</param>
    /// <param name="min">The inclusive minimum value.</param>
    /// <param name="max">The inclusive maximum value.</param>
    /// <param name="comparer">The comparer used for ordering; defaults to <see cref="Comparer{T}.Default"/>.</param>
    /// <exception cref="ArgumentOutOfRangeException">The initial value is outside the bounds, or the minimum exceeds the maximum.</exception>
    public ClampedStat(TValue value, TValue min, TValue max, IComparer<TValue>? comparer = null)
        : base(value)
    {
        Comparer = comparer ?? Comparer<TValue>.Default;

        if (Comparer.Compare(value!, min!) < 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, $"Value {value} cannot be less than min value {min} on {GetType()} initialization.");
        }

        if (Comparer.Compare(value!, max!) > 0)
        {
            throw new ArgumentOutOfRangeException(nameof(value), value, $"Value {value} cannot be greater than max value {max} on {GetType()} initialization.");
        }

        if (Comparer.Compare(min!, max!) > 0)
        {
            throw new ArgumentOutOfRangeException(nameof(min), min, $"Min value {min} cannot be greater than max value {max} on {GetType()} initialization.");
        }

        _min = min;
        _max = max;
    }

    #region Values
    /// <summary>Stores the inclusive lower bound for derived stat implementations.</summary>
    protected TValue _min;

    /// <summary>Gets or sets the inclusive lower bound. If raised above the current value, the value is raised to match.</summary>
    public TValue Min
    {
        get => _min;
        set => Subject.Perform(new SetMinOp(value));
    }

    /// <summary>Stores the inclusive upper bound for derived stat implementations.</summary>
    protected TValue _max;

    /// <summary>Gets or sets the inclusive upper bound. If lowered below the current value, the value is lowered to match.</summary>
    public TValue Max
    {
        get => _max;
        set => Subject.Perform(new SetMaxOp(value));
    }

    /// <inheritdoc />
    public IComparer<TValue> Comparer { get; }
    #endregion

    #region Operations
    /// <summary>Represents an internal request to set the minimum.</summary>
    protected readonly record struct SetMinOp(TValue Value);

    /// <summary>Represents an internal request to set the maximum.</summary>
    protected readonly record struct SetMaxOp(TValue Value);

    private readonly record struct SyncMinOp(Action<TValue> Callback, Func<TValue, bool> Condition);

    private readonly record struct SyncMaxOp(Action<TValue> Callback, Func<TValue, bool> Condition);

    private readonly record struct SyncIsMinOp(Action<TValue> Callback, Func<TValue, bool> Condition);

    private readonly record struct SyncIsMaxOp(Action<TValue> Callback, Func<TValue, bool> Condition);
    #endregion

    #region Broadcast
    private readonly record struct MinBroadcast(TValue Value);

    private readonly record struct MaxBroadcast(TValue Value);

    private readonly record struct IsMinBroadcast(TValue Value);

    private readonly record struct IsMaxBroadcast(TValue Value);
    #endregion

    #region Perform
    void IOperator<ClampedStat<TValue>>.Perform<TOperation>(in TOperation operation) => Perform(this, operation, new Broadcaster(Subject));

    /// <inheritdoc />
    /// <remarks>The assigned value is clamped to the current inclusive bounds.</remarks>
    protected override void Perform(in SetValueOp op)
    {
        var clamped = Comparer.Clamp(op.Value, Min, Max);
        if (Comparer.Equals(_value, clamped))
        {
            return;
        }

        base.Perform(new SetValueOp(_value = clamped));

        if (Comparer.Equals(_value, Min))
        {
            Subject.Broadcast(new IsMinBroadcast(_value));
        }

        if (Comparer.Equals(_value, Max))
        {
            Subject.Broadcast(new IsMaxBroadcast(_value));
        }
    }

    void IPerform<SetMinOp>.Perform(in SetMinOp op) => Perform(op);

    /// <summary>Sets and broadcasts the minimum.</summary>
    /// <remarks>Updates the minimum, limiting it to the maximum, and raises the current value if it falls below the resulting minimum.</remarks>
    protected virtual void Perform(in SetMinOp op)
    {
        var min = Comparer.Min(op.Value, Max);
        if (Comparer.Equals(_min, min))
        {
            return;
        }

        Subject.Broadcast(new MinBroadcast(_min = min));

        if (Comparer.Compare(_value, _min) < 0)
        {
            Subject.Perform(new SetValueOp(_min));
        }
    }

    void IPerform<SetMaxOp>.Perform(in SetMaxOp op) => Perform(op);

    /// <summary>Sets and broadcasts the maximum.</summary>
    /// <remarks>Updates the maximum, limiting it to the minimum, and lowers the current value if it exceeds the resulting maximum.</remarks>
    protected virtual void Perform(in SetMaxOp op)
    {
        var max = Comparer.Max(op.Value, Min);
        if (Comparer.Equals(_max, max))
        {
            return;
        }

        Subject.Broadcast(new MaxBroadcast(_max = max));

        if (Comparer.Compare(_value, _max) > 0)
        {
            Subject.Perform(new SetValueOp(_max));
        }
    }

    // ZA0504 false positive: the Sync*Op types are readonly record structs, so no defensive copy occurs.
    // The analyzer flags the delegate Invoke call on the 'in' parameter because Invoke is never marked readonly.
#pragma warning disable ZA0504
    void IPerform<SyncMinOp>.Perform(in SyncMinOp op)
    {
        if (op.Condition(_min))
        {
            op.Callback(_min);
        }
    }

    void IPerform<SyncMaxOp>.Perform(in SyncMaxOp op)
    {
        if (op.Condition(_max))
        {
            op.Callback(_max);
        }
    }

    void IPerform<SyncIsMinOp>.Perform(in SyncIsMinOp op)
    {
        if (op.Condition(_min))
        {
            op.Callback(_min);
        }
    }

    void IPerform<SyncIsMaxOp>.Perform(in SyncIsMaxOp op)
    {
        if (op.Condition(_max))
        {
            op.Callback(_max);
        }
    }
#pragma warning restore ZA0504

    #endregion

    #region Broadcaster
    /// <inheritdoc />
    public new class Broadcaster : Stat<TValue>.Broadcaster
    {
        /// <inheritdoc />
        protected internal Broadcaster(SyncSubject subject)
            : base(subject) { }

        /// <inheritdoc cref="Stat{TValue}.Broadcaster.Broadcast{TOperation}(in TOperation)" />
        public new void Broadcast<TOperation>(in TOperation operation)
            where TOperation : struct, IOperation<ClampedStat<TValue>>
        {
            Subject.Broadcast(in operation);
        }
    }
    #endregion

    #region Binding
    /// <inheritdoc />
    public new Binding Bind() => new(Subject);

    /// <inheritdoc />
    public new class Binding : Stat<TValue>.Binding
    {
        /// <inheritdoc />
        protected internal Binding(ISyncSubject subject)
            : base(subject) { }

        /// <summary>Invokes a callback immediately with the current minimum and again when the minimum changes.</summary>
        /// <param name="callback">The callback receiving the current or updated minimum.</param>
        /// <param name="condition">An optional predicate that must return <see langword="true"/> for the callback to run.</param>
        /// <returns>This binding, for chaining additional registrations.</returns>
        public Binding OnMin(Action<TValue?> callback, Func<TValue?, bool>? condition = null)
        {
            AddCallback(
                delegate(in MinBroadcast broadcast)
                {
                    callback(broadcast.Value);
                },
                delegate(in MinBroadcast broadcast)
                {
                    return predicate(broadcast.Value);
                }
            );

            _subject!.Perform(new SyncMinOp(callback, predicate));
            return this;

            bool predicate(TValue? value) => condition?.Invoke(value) ?? true;
        }

        /// <summary>Invokes a callback immediately with the current maximum and again when the maximum changes.</summary>
        /// <param name="callback">The callback receiving the current or updated maximum.</param>
        /// <param name="condition">An optional predicate that must return <see langword="true"/> for the callback to run.</param>
        /// <returns>This binding, for chaining additional registrations.</returns>
        public Binding OnMax(Action<TValue?> callback, Func<TValue?, bool>? condition = null)
        {
            AddCallback(
                delegate(in MaxBroadcast broadcast)
                {
                    callback(broadcast.Value);
                },
                delegate(in MaxBroadcast broadcast)
                {
                    return predicate(broadcast.Value);
                }
            );

            _subject!.Perform(new SyncMaxOp(callback, predicate));
            return this;

            bool predicate(TValue? value) => condition?.Invoke(value) ?? true;
        }

        /// <summary>Invokes a callback immediately with the minimum and again when a value change reaches the minimum.</summary>
        /// <param name="callback">The callback receiving the minimum value.</param>
        /// <param name="condition">An optional predicate that must return <see langword="true"/> for the callback to run.</param>
        /// <returns>This binding, for chaining additional registrations.</returns>
        public Binding OnIsMin(Action<TValue?> callback, Func<TValue?, bool>? condition = null)
        {
            AddCallback(
                delegate(in IsMinBroadcast broadcast)
                {
                    callback(broadcast.Value);
                },
                delegate(in IsMinBroadcast broadcast)
                {
                    return predicate(broadcast.Value);
                }
            );

            _subject!.Perform(new SyncIsMinOp(callback, predicate));
            return this;

            bool predicate(TValue? value) => condition?.Invoke(value) ?? true;
        }

        /// <summary>Invokes a callback immediately with the maximum and again when a value change reaches the maximum.</summary>
        /// <param name="callback">The callback receiving the maximum value.</param>
        /// <param name="condition">An optional predicate that must return <see langword="true"/> for the callback to run.</param>
        /// <returns>This binding, for chaining additional registrations.</returns>
        public Binding OnIsMax(Action<TValue?> callback, Func<TValue?, bool>? condition = null)
        {
            AddCallback(
                delegate(in IsMaxBroadcast broadcast)
                {
                    callback(broadcast.Value);
                },
                delegate(in IsMaxBroadcast broadcast)
                {
                    return predicate(broadcast.Value);
                }
            );

            _subject!.Perform(new SyncIsMaxOp(callback, predicate));
            return this;

            bool predicate(TValue? value) => condition?.Invoke(value) ?? true;
        }

        /// <inheritdoc cref="Stat{TValue}.Binding.On{TOperation}(Callback{TOperation}, Condition{TOperation}?)" />
        public new Binding On<TOperation>(Callback<TOperation> callback, Condition<TOperation>? condition = null)
            where TOperation : struct, IOperation<ClampedStat<TValue>>
        {
            AddCallback(callback, condition);
            return this;
        }
    }
    #endregion
}

internal static class ComparerExtensions
{
    public static bool Equals<TValue>(this IComparer<TValue> comparer, TValue a, TValue b) => comparer.Compare(a, b) == 0;

    public static TValue Min<TValue>(this IComparer<TValue> comparer, TValue a, TValue b) => comparer.Compare(a, b) < 0 ? a : b;

    public static TValue Max<TValue>(this IComparer<TValue> comparer, TValue a, TValue b) => comparer.Compare(a, b) > 0 ? a : b;

    public static TValue Clamp<TValue>(this IComparer<TValue> comparer, TValue value, TValue min, TValue max) => comparer.Min(comparer.Max(value, min), max);
}

/// <summary>Provides convenience members stats.</summary>
public static class StatExtensions
{
    extension<TValue>(IClampedStat<TValue> stat)
    {
        /// <summary>Gets whether the current value is equal to the minimum.</summary>
        public bool IsMin => stat.Comparer.Equals(stat.Value, stat.Min);

        /// <summary>Gets whether the current value is equal to the maximum.</summary>
        public bool IsMax => stat.Comparer.Equals(stat.Value, stat.Max);
    }

    extension<TValue>(ClampedStat<TValue> stat)
    {
        /// <summary>Sets the value, clamps it, and returns <see langword="true"/> if it has changed.</summary>
        /// <param name="value">The value to try to set.</param>
        /// <param name="oldValue">The old value.</param>
        /// <returns><see langword="true"/> if the value has changed.</returns>
        public bool TrySet(TValue value, out TValue oldValue)
        {
            oldValue = stat.Value;
            stat.Value = value;
            return !stat.Comparer.Equals(oldValue, stat.Value);
        }

        /// <summary>Sets the minimum, clamps it, and returns <see langword="true"/> if it has changed.</summary>
        /// <param name="min">The minimum to try to set.</param>
        /// <param name="oldMin">The old minimum.</param>
        /// <returns><see langword="true"/> if the minimum has changed.</returns>
        public bool TrySetMin(TValue min, out TValue oldMin)
        {
            oldMin = stat.Min;
            stat.Min = min;
            return !stat.Comparer.Equals(oldMin, stat.Min);
        }

        /// <summary>Sets the maximum, clamps it, and returns <see langword="true"/> if it has changed.</summary>
        /// <param name="max">The maximum to try to set.</param>
        /// <param name="oldMax">The old maximum.</param>
        /// <returns><see langword="true"/> if the maximum has changed.</returns>
        public bool TrySetMax(TValue max, out TValue oldMax)
        {
            oldMax = stat.Max;
            stat.Max = max;
            return !stat.Comparer.Equals(oldMax, stat.Max);
        }
    }
}
