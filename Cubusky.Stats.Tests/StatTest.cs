using Cubusky.BuildingBlocks;
using Cubusky.Stats.Stat;
using Microsoft.CodeAnalysis;

namespace Cubusky.Stats.Tests;

[Collection(OperationCollection.Name)]
public sealed class StatTest
{
    [Fact]
    public void ImplicitConversionFromValueCompiles()
    {
        var diagnostics = CompilationHelpers
            .GetDiagnostics(
                """
                using Cubusky.Stats;

                Stat<int> stat = 5;
                """,
                typeof(Stat<>)
            )
            .Where(static diagnostic => diagnostic.Severity is DiagnosticSeverity.Warning or DiagnosticSeverity.Error);

        diagnostics.ShouldBeEmpty();
    }

    [Fact]
    public void AssigningIStatPropertyReportsReadOnlyDiagnostic()
    {
        var diagnostics = CompilationHelpers
            .GetDiagnostics(
                """
                using Cubusky.Stats;
                Stat<int> stat = 5;
                IStat<int> istat = stat;
                istat.Value = 10;
                """,
                typeof(Stat<>),
                typeof(IStat<>),
                typeof(BuildingBlocks.IOperator<>),
                typeof(Chickensoft.Sync.Primitives.IAutoObject<>),
                typeof(Chickensoft.Sync.IPerform<>)
            )
            .Where(static diagnostic => diagnostic.Severity is DiagnosticSeverity.Warning or DiagnosticSeverity.Error);

        diagnostics.Select(static diagnostic => diagnostic.Id).ShouldBe(["CS0200"]);
        diagnostics.Single().GetMessage().ShouldContain("IStat<int>.Value");
    }

    [Fact]
    public void AssigningIClampedStatPropertyReportsReadOnlyDiagnostic()
    {
        var diagnostics = CompilationHelpers
            .GetDiagnostics(
                $"""
                using Cubusky.Stats;

                ClampedStat<int> stat = new ClampedStat<int>(0, -10, 10);
                IClampedStat<int> istat = stat;
                istat.Min = -20;
                istat.Max = 20;
                """,
                typeof(Stat<>),
                typeof(IStat<>),
                typeof(ClampedStat<>),
                typeof(IClampedStat<>),
                typeof(BuildingBlocks.IOperator<>),
                typeof(Chickensoft.Sync.Primitives.IAutoObject<>),
                typeof(Chickensoft.Sync.IPerform<>)
            )
            .Where(static diagnostic => diagnostic.Severity is DiagnosticSeverity.Warning or DiagnosticSeverity.Error);

        diagnostics.Select(static diagnostic => diagnostic.Id).ShouldBe(["CS0200", "CS0200"]);
        diagnostics.ElementAt(0).GetMessage().ShouldContain($"IClampedStat<int>.Min");
        diagnostics.ElementAt(1).GetMessage().ShouldContain($"IClampedStat<int>.Max");
    }

    [Theory]
    [InlineData(5, 5)]
    [InlineData(20, 10)]
    [InlineData(-20, -10)]
    public void SettingValueClampsToConfiguredBounds(int value, int expectedValue)
    {
        var stat = new ClampedStat<int>(0, -10, 10) { Value = value };
        stat.Value.ShouldBe(expectedValue);
    }

    [Theory]
    [InlineData(-20, -20, 0)]
    [InlineData(20, 10, 10)]
    public void SettingMinClampsToMaxAndKeepsValueInRange(int min, int expectedMin, int expectedValue)
    {
        var stat = new ClampedStat<int>(0, -10, 10) { Min = min };
        stat.Min.ShouldBe(expectedMin);
        stat.Value.ShouldBe(expectedValue);
    }

    [Theory]
    [InlineData(20, 20, 0)]
    [InlineData(-20, -10, -10)]
    public void SettingMaxClampsToMinAndKeepsValueInRange(int max, int expectedMax, int expectedValue)
    {
        var stat = new ClampedStat<int>(0, -10, 10) { Max = max };
        stat.Max.ShouldBe(expectedMax);
        stat.Value.ShouldBe(expectedValue);
    }

    [Fact]
    public void RegisteredOperationHandlerIsInvokedWhenOperationIsPerformed()
    {
        bool increaseMaxCallbackCalled = false;

        var stat = new ClampedStat<int>(0, -10, 10);
        stat.Perform(new IncreaseMax<int>(5));
        increaseMaxCallbackCalled.ShouldBeFalse();

        stat.OperationMap.Set<ClampedStat<int>, IncreaseMax<int>, ClampedStat<int>.Broadcaster>(
            (stat, in operation, broadcaster) =>
            {
                increaseMaxCallbackCalled = true;
            }
        );
        stat.Perform(new IncreaseMax<int>(5));
        increaseMaxCallbackCalled.ShouldBeTrue();
    }
}
