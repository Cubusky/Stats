using Chickensoft.Sync;
using Cubusky.BuildingBlocks;
using Shouldly;

namespace Cubusky.Stats.Testing;

/// <summary>Assertions for explicitly supplied stat operations and expected outcomes.</summary>
public static class OperationAssertions
{
    /// <summary>Performs an operation and verifies a caller-defined state snapshot and broadcasts.</summary>
    /// <remarks>Supply the stat's typed Bind().On() overload as the subscription adapter.</remarks>
    public static void VerifyBroadcasts<TStat, TOperation>(TStat stat, TOperation operation, Func<TStat, Callback<TOperation>, IDisposable> subscribe, params TOperation[] expectedBroadcasts)
        where TStat : class, IOperator<TStat>
        where TOperation : struct, IOperation<TStat>
    {
        var broadcasts = new List<TOperation>();
        using var binding = subscribe(
            stat,
            (in broadcast) =>
            {
                broadcasts.Add(broadcast);
            }
        );

        stat.Perform(operation);

        broadcasts.ShouldBe(expectedBroadcasts);
    }

    /// <summary>Verifies that an operation rejects its input with the expected state and no broadcasts.</summary>
    public static void VerifyOutOfRange<TStat, TOperation>(TStat stat, TOperation operation, string expectedParameterName)
        where TStat : class, IOperator<TStat>
        where TOperation : struct, IOperation<TStat>
    {
        Should
            .Throw<ArgumentOutOfRangeException>(() =>
            {
                stat.Perform(operation);
            })
            .ParamName.ShouldBe(expectedParameterName);
    }
}
