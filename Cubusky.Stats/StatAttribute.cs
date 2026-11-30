namespace Cubusky.Stats;

/// <summary>Marks a class as a stat and generates related boilerplate code.</summary>
[AttributeUsage(AttributeTargets.Class, Inherited = false, AllowMultiple = false)]
public sealed class StatAttribute : Attribute;
