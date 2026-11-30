namespace Cubusky.Stats.Tests;

public sealed class InitializerTest
{
    private static bool _initialized = false;

    private readonly record struct TestStruct
    {
        static TestStruct()
        {
            _initialized = true;
        }
    }

    [Fact]
    public void Ensure_TriggersStaticConstructor()
    {
        _ = new TestStruct();
        _initialized.ShouldBeFalse();
        Initializer<TestStruct>.Ensure();
        _initialized.ShouldBeTrue();
    }
}
