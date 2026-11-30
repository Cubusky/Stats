using Chickensoft.Sync;
using Chickensoft.Sync.Primitives;
using Cubusky.BuildingBlocks;
using Cubusky.BuildingBlocks.Collections;

namespace Cubusky.Stats;

/// <summary>An observable stat that can perform operations.</summary>
public interface IStat<TValue> : IOperator<Stat<TValue>>, IAutoObject<Stat<TValue>.Binding>, IDisposable
{
    /// <summary>Gets the current value.</summary>
    TValue Value { get; }

    /// <summary>Gets the operation map used to resolve operations for this stat.</summary>
    OperationMap OperationMap { get; }
}

/// <inheritdoc cref="IStat{TValue}"/>
public class Stat<TValue> : IStat<TValue>, IPerform<Stat<TValue>.SetValueOp>, IPerform<Stat<TValue>.SyncValueOp>, IAutoObject<Stat<TValue>.Binding>, IDisposable
{
    /// <summary>Creates a stat initialized with <paramref name="value"/>.</summary>
    /// <param name="value">The initial value.</param>
    /// <returns>A stat initialized with the supplied value.</returns>
    public static implicit operator Stat<TValue>(TValue value) => new(value);

    /// <summary>Initializes a stat with an initial value.</summary>
    /// <param name="value">The initial value.</param>
    public Stat(TValue value)
    {
        Subject = new(this);
        _value = value;
    }

    #region Values
    private bool _isDisposed;

    /// <summary>Gets the synchronization subject that receives broadcasts.</summary>
    protected internal SyncSubject Subject { get; }

    /// <inheritdoc cref="Value" />
    protected TValue _value;

    /// <inheritdoc />
    public TValue Value
    {
        get => _value;
        set => Subject.Perform(new SetValueOp(value));
    }

    /// <inheritdoc />
    public OperationMap OperationMap { get; } = new();
    #endregion

    #region Operations
    /// <summary>Represents an internal request to set the current value.</summary>
    protected readonly record struct SetValueOp(TValue Value);

    private readonly record struct SyncValueOp(Action<TValue> Callback, Func<TValue, bool> Condition);
    #endregion

    #region Broadcast
    private readonly record struct ValueBroadcast(TValue Value);
    #endregion

    #region Perform
    /// <summary>Resolves and invokes the callback registered for an operation.</summary>
    /// <typeparam name="TConformance">The type the operation targets.</typeparam>
    /// <typeparam name="TOperation">The operation type.</typeparam>
    /// <typeparam name="TBroadcaster">The broadcaster type supplied to the callback.</typeparam>
    /// <param name="owner">The object targeted by the operation.</param>
    /// <param name="operation">The operation to execute.</param>
    /// <param name="broadcaster">The broadcaster used to publish the operation.</param>
    internal protected void Perform<TConformance, TOperation, TBroadcaster>(in TConformance owner, in TOperation operation, in TBroadcaster broadcaster)
        where TConformance : class
        where TOperation : struct, IOperation<TConformance>
        where TBroadcaster : Broadcaster
    {
        Initializer<TOperation>.Ensure();
        var operationCallback = OperationMap.GetValueOrDefault<TConformance, TOperation, TBroadcaster>() ?? OperationMap.Shared.Get<TConformance, TOperation, TBroadcaster>();
        operationCallback(owner, operation, broadcaster);
    }

    void IOperator<Stat<TValue>>.Perform<TOperation>(in TOperation operation) => Perform(this, operation, new Broadcaster(Subject));

    void IPerform<SetValueOp>.Perform(in SetValueOp op) => Perform(op);

    /// <summary>Sets and broadcasts the value.</summary>
    protected virtual void Perform(in SetValueOp op)
    {
        Subject.Broadcast(new ValueBroadcast(_value = op.Value));
    }

    // ZA0504 false positive: the Sync*Op types are readonly record structs, so no defensive copy occurs.
    // The analyzer flags the delegate Invoke call on the 'in' parameter because Invoke is never marked readonly.
#pragma warning disable ZA0504
    void IPerform<SyncValueOp>.Perform(in SyncValueOp op)
    {
        if (op.Condition(_value))
        {
            op.Callback(_value);
        }
    }
#pragma warning restore ZA0504

    #endregion

    #region Broadcaster
    /// <summary>Broadcasts operations performed on this stat.</summary>
    public class Broadcaster
    {
        /// <summary>Gets the synchronization subject that sends broadcasts.</summary>
        protected internal SyncSubject Subject { get; }

        /// <summary>Initializes a broadcaster for a synchronization subject.</summary>
        /// <param name="subject">The subject that sends broadcasts.</param>
        protected internal Broadcaster(SyncSubject subject) => Subject = subject;

        /// <summary>Broadcasts an operation to bindings listening to this stat.</summary>
        /// <typeparam name="TOperation">An operation targeting this stat type.</typeparam>
        /// <param name="operation">The operation to broadcast.</param>
        public void Broadcast<TOperation>(in TOperation operation)
            where TOperation : struct, IOperation<Stat<TValue>> => Subject.Broadcast(in operation);
    }
    #endregion

    #region Binding
    /// <inheritdoc />
    public Binding Bind() => new(Subject);

    /// <inheritdoc />
    public void ClearBindings() => Subject.ClearBindings();

    /// <inheritdoc />
    public void Dispose()
    {
        Dispose(true);
        GC.SuppressFinalize(this);
    }

    /// <inheritdoc cref="Dispose()" />
    protected virtual void Dispose(bool disposing)
    {
        if (!_isDisposed)
        {
            _isDisposed = true;

            if (disposing)
            {
                Subject.Dispose();
            }
        }
    }

    /// <summary>Registers callbacks for stat changes and operations.</summary>
    public class Binding : SyncBinding
    {
        /// <summary>Initializes a binding for a synchronization subject.</summary>
        /// <param name="subject">The subject to observe.</param>
        protected internal Binding(ISyncSubject subject)
            : base(subject) { }

        /// <summary>Invokes a callback immediately with the current value and again when the value changes.</summary>
        /// <param name="callback">The callback receiving the current or updated value.</param>
        /// <param name="condition">An optional predicate that must return <see langword="true"/> for the callback to run.</param>
        /// <returns>This binding, for chaining additional registrations.</returns>
        public Binding OnValue(Action<TValue?> callback, Func<TValue?, bool>? condition = null)
        {
            AddCallback(
                delegate(in ValueBroadcast broadcast)
                {
                    callback(broadcast.Value);
                },
                delegate(in ValueBroadcast broadcast)
                {
                    return predicate(broadcast.Value);
                }
            );

            _subject!.Perform(new SyncValueOp(callback, predicate));
            return this;

            bool predicate(TValue? value) => condition?.Invoke(value) ?? true;
        }

        /// <summary>Registers a callback for operations targeting this stat.</summary>
        /// <typeparam name="TOperation">The operation type to observe.</typeparam>
        /// <param name="callback">The callback invoked when a matching operation is broadcast.</param>
        /// <param name="condition">An optional predicate that determines whether the callback runs.</param>
        /// <returns>This binding, for chaining additional registrations.</returns>
        public Binding On<TOperation>(Callback<TOperation> callback, Condition<TOperation>? condition = null)
            where TOperation : struct, IOperation<Stat<TValue>>
        {
            AddCallback(callback, condition);
            return this;
        }
    }
    #endregion
}
