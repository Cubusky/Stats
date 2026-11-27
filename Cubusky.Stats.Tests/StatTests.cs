using Cubusky.BuildingBlocks;
using Cubusky.Stats.Stat;
using Microsoft.CodeAnalysis;

namespace Cubusky.Stats.Tests;

public class StatTests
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

    [Theory]
    [InlineData(nameof(IStat<>.Value))]
    [InlineData(nameof(IStat<>.Min))]
    [InlineData(nameof(IStat<>.Max))]
    public void AssigningInterfacePropertyReportsReadOnlyDiagnostic(string propertyName)
    {
        var diagnostics = CompilationHelpers
            .GetDiagnostics(
                $"""
                using Cubusky.Stats;

                Stat<int> stat = 5;
                IStat<int> istat = stat;
                istat.{propertyName} = 10;
                """,
                typeof(Stat<>),
                typeof(IStat<>),
                typeof(BuildingBlocks.IOperator<>),
                typeof(Chickensoft.Sync.Primitives.IAutoObject<>),
                typeof(Chickensoft.Sync.IPerform<>)
            )
            .Where(static diagnostic => diagnostic.Severity is DiagnosticSeverity.Warning or DiagnosticSeverity.Error);

        diagnostics.Select(static diagnostic => diagnostic.Id).ShouldBe(["CS0200"]);
        diagnostics.Single().GetMessage().ShouldContain($"IStat<int>.{propertyName}");
    }

    [Theory]
    [InlineData(5, 5)]
    [InlineData(20, 10)]
    [InlineData(-20, -10)]
    public void SettingValueClampsToConfiguredBounds(int value, int expectedValue)
    {
        var stat = new Stat<int>(0, -10, 10) { Value = value };
        stat.Value.ShouldBe(expectedValue);
    }

    [Theory]
    [InlineData(-20, -20, 0)]
    [InlineData(20, 10, 10)]
    public void SettingMinClampsToMaxAndKeepsValueInRange(int min, int expectedMin, int expectedValue)
    {
        var stat = new Stat<int>(0, -10, 10) { Min = min };
        stat.Min.ShouldBe(expectedMin);
        stat.Value.ShouldBe(expectedValue);
    }

    [Theory]
    [InlineData(20, 20, 0)]
    [InlineData(-20, -10, -10)]
    public void SettingMaxClampsToMinAndKeepsValueInRange(int max, int expectedMax, int expectedValue)
    {
        var stat = new Stat<int>(0, -10, 10) { Max = max };
        stat.Max.ShouldBe(expectedMax);
        stat.Value.ShouldBe(expectedValue);
    }

    [Fact]
    public void RegisteredOperationHandlerIsInvokedWhenOperationIsPerformed()
    {
        bool increaseMaxCallbackCalled = false;

        var stat = new Stat<int>(0, -10, 10);
        stat.Perform(new IncreaseMax<int>(5));
        increaseMaxCallbackCalled.ShouldBeFalse();

        stat.OperationMap.Set<Stat<int>, IncreaseMax<int>, Stat<int>.Broadcaster>(
            (stat, in operation, broadcaster) =>
            {
                increaseMaxCallbackCalled = true;
            }
        );
        stat.Perform(new IncreaseMax<int>(5));
        increaseMaxCallbackCalled.ShouldBeTrue();
    }
}
