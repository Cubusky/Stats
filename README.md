# ⚔️ Stats

Stats are fully reactive, fully extendable types that provide a unified solution for handling the most important data in your game: stats. That can mean hit points, stamina, hunger, score, affinity, happiness, or whatever crazy metric you can come up with!

<p align="center">
<img alt="Cubusky.Stats" src="Cubusky.Stats/icon.png" width="200">
</p>

Stats are built for reactivity on top of [Chickensoft.Sync][sync] and extendability on top of [Cubusky.BuildingBlocks][buildingblocks]. The focus is on providing a stable architecture and a foundation that allows for quick iteration.

While stats is boxless and aims to be as performant as possible within its limitations, it is not intended to be used for performance-critical situations with thousands of stat-changes at a time. Most use-cases will never even come close to this number.

If you have any questions about use cases, feel free to join the [Cubusky Discord server][discord] and ask in the `#stats` channel.

## 🐕 Installation

To start rolling out your own stats, you need to install [Cubusky.Stats][nuget] and [Cubusky.Stats.Generators][generators-nuget] in your project for which you can find the latest version on nuget.

```sh
dotnet add package Cubusky.Stats
dotnet add package Cubusky.Stats.Generators
```

## 🪾 Extensions

If you want to get started quick, you can use our following extensions as a jumping-off point:

| | Extension | Code Docs |
| --- | --- | --- |
| `dotnet add package` | [Cubusky.Stats.Rpg][rpg-nuget] | [A set of RPG-related stats][rpg-docs] |

## 🔢 Stats philosophy and the problem with numbers

Stats are simply numbers. HitPoints are nothing more than a value that you increase or decrease based on events within your game.

```csharp
var hitPoints = 10;

// heal
hitPoints += 5;
```

This might suffice when you're just starting out. But on a bigger project, numbers quickly become a liability. As your needs grow, what's preventing you from making simple mistakes? And how do you handle animations, particles and sounds?

```csharp
hitPoints -= 1000; // Should be clamped to 0
hitPoints += 1000; // Should be clamped to 100
hitPoints += 5;    // - Should play a heal animation if we're healed, 
                   // - a revive animation if we're revived, 
                   // - and nothing if we're already at max health.
```

## 👑 Reactive Extendable Stats

Stats aims to remove the guesswork of what's going on with your stats! We clamp (most of) our stats to a min and a max. And instead of changing values directly, you can build your own operations for handling edge cases and reactivity:

```csharp
var hitPoints = new HitPoints<int>(value: 0, max: 100);        // our hitpoints are 0: our character is dead
hitPoints.Perform(new Heal<int>(Value: 5, FromDeath: false));  // stays 0, because this heal is ignored if the character is dead
hitPoints.Perform(new Heal<int>(Value: 999, FromDeath: true)); // becomes 100, because hitpoints is clamped to 100
hitPoints.Perform(new Heal<int>(Value: -10));                  // throws an exception, because heal expects a positive number
```

These can then be easily reacted to by binding to the operation being performed:

```csharp
// Only called if character wasn't already at max health
using var binding = hitPoints.Bind()
  .On((in Heal<int> heal) =>
  {
    if (heal.FromDeath)
      // play revive animation
    else
      // play heal animation
  });
```

You can even inject your own operation implementation! Stats are built on top of BuildingBlocks, a unique implementation of the command pattern where [operations are decoupled from their execution][buildingblocks-override].

## :bulb: Ideas

We've put immense effort into making the foundation of Stats a good one - but we're far from done! Here is a list of things we would like to add in the future:

- Modifiers (e.g. 10% more health)
- Status Effects (e.g. poison buildup and cooldown)
- Buffs & Debuffs (e.g. 50% more damage for 3 minutes)
- Elementals (e.g. Water, Earth, Fire, Air)
- Base package for Survival (e.g. Hunger, Thirst)
- Base package for Emotions (based on the Hourglass of Emotions)
- Base package for Platforming (e.g. Jump, Speed)

<!--We'd like to build better tools faster as much as we can, but Cubusky is currently fully operated within our limited spare time. Please consider donating and turning open-source tool development into our fulltime gig!-->

<!--
> [!NOTE]
> We'd like to build better tools faster as much as we can, but our costs are currently paid for out of pocket. Please consider donating and giving us the space to expand our open-source efforts.

<iframe src="https://github.com/sponsors/Cubusky/card" title="Sponsor Cubusky" height="225" width="600" style="border: 0;"></iframe>
-->

<br/>
<br/>
<br/>
<br/>
<br/>

# 📝 Documentation

This is the documentation for Stats. It will help you to create your own stats, operations, and best practices for using them in your game.

## :hammer_and_wrench: Creating Stats

[Stats need a lot of base implementation][generator-docs]. Luckily, this implementation is always the same, and we can utilize source generation to do the work for us!

To create your own stat, it requires the following:

- the `[Stat]` attribute
- to be a `partial class`
- to be assignable to `Stat<T>`

```csharp
// Stat with a single value
[Stat]
public partial class Score(int Value) : Stat<int>(Value);
```

```csharp
// Stat clamped between a min and a max
[Stat]
public partial class Score(int Value, int Min, int Max) : ClampedStat<int>(Value, Min, Max);
```

If you make a stat generic and want to specify constraints on your type parameters, you will also need to specify those type constraints on the generated interface.

```csharp
// Generic stat
public partial interface IScore<T>
  where T : INumberBase<T>;

[Stat]
public partial class Score<T>(T Value, T Min, T Max) : ClampedStat<T>(Value, Min, Max)
  where T : INumberBase<T>;
```

## :heavy_plus_sign: Adding Operations

The idea behind stats is to stop directly modifying their underlying values, and instead perform operations on them that are traceable, testable and exchangeable. Instead of doing `score.Value += 10`, we recommend making an operation for it.

Out of convention, most operations are structured like this:

- validation (throw exceptions)
- set new value
- broadcast change

```csharp
// Put the operation under a specific namespace
// Convention is to use the same name as the Stat
namespace Score;

public readonly record struct Increase<T>(T Value) : IOperation<Score<T>>
  where T : INumberBase<T>
{
  // Register the operation
  static Increase()
  {
    OperationMap.Shared.Add<Score<T>, Increase<T>, Score<T>.Broadcaster>(Callback);
  }

  // Callback invoked when the operation is performed
  public static void Callback(Score<T> score, in Increase<T> increase, Score<T>.Broadcaster broadcaster)
  {
    // Check the input is valid
    ArgumentOutOfRangeException.ThrowIfNegative(increase.Value);
    if (increase.Value == T.Zero)
      return;
    
    // If the score can be increased, set the new value and broadcast the change
    if (score.TrySet(score.Value + increase.Value, out var oldValue))
      broadcaster.Broadcast(new Increase<T>(score.Value - oldValue));
  }
}
```

> [!NOTE]
> Stats implements some magic to ensure that an operation's static constructor has run before being invoked.

> [!TIP]
> `TrySet` is used to check that the new value actually changes, and the `oldValue` can be used to calculate by how much.
>
> For example, for a stat with `Value` and `Max`:
> | Value | Max | Increase | TrySet | newValue - oldValue |
| ----- | --- | -------- | ------ | ------------------- |
| 0     | 100 | 10       | true   | 10                  |
| 10    | 100 | 100      | true   | 90                  |
| 100   | 100 | 10       | false  | 0                   |
>
> Similar methods exist for min & max, called `TrySetMin` and `TrySetMax` respectively.

## :gear: Performing & Reacting to Operations

Once your stat and its operations are set up, using them is incredibly easy.

In this example, we listen and log `Increase<int>` operations, and then perform some of them. You can see that we only need to set up our stats once before enjoying the simplicity of working with them forever.

```csharp
Score<int> score = new(Value: 0, Min: 0, Max: 100);

// Listen for Increase<int> operations on the score stat
using var binding = score.Bind()
  .On((in Increase<int> increase) =>
  {
    Console.WriteLine($"Score increased by {increase.Value} to {score.Value}");
  });

// Perform some operations on the score stat
score.Perform(new Increase<int>(10));  // Output: Score increased by 10 to 10
score.Perform(new Increase<int>(100)); // Output: Score increased by 90 to 100
score.Perform(new Increase<int>(10));  // No output, score is already at max
score.Perform(new Increase<int>(-10)); // Throws ArgumentOutOfRangeException
```

> [!Note]
> "Reaction outputs" may have differing values from "operation inputs". "Inputs" are what you are _trying_ to do, "outputs" are what was _actually_ done.
>
> For example, if you're trying to overheal a character from death, the reaction reflects how much was _actually_ healed for, and if they have _actually_ healed from death.
> ```csharp
> Console.WriteLine($"Initializing 10 hitpoints clamped to 100");
> var hitPoints = new HitPoints<int>(value: 10, max: 100);
>
> using var binding = hitPoints.Bind()
>   .On((in Heal<int> heal) =>
>   {
>     Console.WriteLine($"Healed for {heal.Value} from death: {heal.FromDeath}");
>   });
>
> Console.WriteLine($"Healing for 999 from death: true");
> hitPoints.Perform(new Heal<int>(Value: 999, FromDeath: true));
>
> // Output:
> // Initializing 10 hitpoints clamped to 100
> // Healing for 999 from death: true
> // Healed for 90 from death: false
> ```

## :triangular_ruler: Architecture & Best Practices

A lot of our stats are generic, constrained to the `INumberBase<TSelf>`. This means that you can create `HitPoints<int>`, `HitPoints<double>`, `HitPoints<decimal>`, etc.

However, whichever one you decide on, it is likely you will only ever need one of these. That is why we recommend creating a `StatDefinitions.cs` file to simplify and homogenize your code across your codebase.

```csharp
// StatDefinitions.cs
global using HP   = Cubusky.Stats.Rpg.HitPoints<int>;
global using IHP  = Cubusky.Stats.Rpg.IHitPoints<int>;
global using Heal = Cubusky.Stats.Rpg.Heal<int>;
```

Furthermore, you can redefine language based on the design of your game. For example, maybe instead of an HP bar you have an Anxiety meter and you want to represent this alias within your code.

```csharp
global using Anxiety  = Cubusky.Stats.Rpg.HitPoints<int>;
global using IAnxiety = Cubusky.Stats.Rpg.IHitPoints<int>;
global using Calm     = Cubusky.Stats.Rpg.Heal<int>;
global using Fear     = Cubusky.Stats.Rpg.Damage<int>;
```

---

Stats provides interfaces for safely passing your stats around. It is recommended to keep your stat instances private, and only publicly expose the stat interfaces.

This methodology is based on Joanna May's excellent blog [Enjoyable Game Architecture][gamearchitecture]. It is well worth the read if you're interested in learning more.

```csharp
// Knight.cs
public interface IKnight
{
  IHP HP { get; }
}

public class Knight : IKnight
{
  private HP _hp = 100;

  public IHP HP => _hp;

  // ... other knight-related stats
}
```

---

We now pass the `IKnight` interface around, which exposes the `IHP` stat. This prevents calls like `Knight.HP.Value += 5`, and ensure that the only way to interact with stats is by performing their stat operations.

In this example we're using Godot and dependency injection based on [AutoInject].

```csharp
// AppNode.cs
[Meta(typeof(IAutoNode))]
public class AppNode : Node, IProvide<IKnight>
{
  private Knight _knight = new();

  public override void _Notification(int what) => this.Notify(what);

  IKnight IProvide<IKnight>.Value() => _knight;

  public void OnReady() => this.Provide();
}

// KnightNode.cs
[Meta(typeof(IAutoNode))]
public class KnightNode : Node
{
  [Dependency]
  public IKnight Data => this.DependOn<IKnight>();

  private HP.Binding? _hpBinding;

  public void Setup()
  {
    _hpBinding = Data.HP.Bind()
      .On((in Heal heal) =>
      {
        // play animation
      });
  }

  public void ExitTree()
  {
    _hpBinding?.Dispose();
  }
}

// PriestNode.cs
[Meta(typeof(IAutoNode))]
public class PriestNode : Node
{
  [Dependency]
  public IKnight Knight => this.DependOn<IKnight>();

  public void HealKnight() => Knight.HP.Perform(new Heal(10));
}
```

<!-- Links -->

[nuget]: https://www.nuget.org/packages/Cubusky.Stats
[generators-nuget]: https://www.nuget.org/packages/Cubusky.Stats.Generators
[rpg-nuget]: https://www.nuget.org/packages/Cubusky.Stats.Rpg
[generator-docs]: Cubusky.Stats.Generators/README.md
[rpg-docs]: Cubusky.Stats.Rpg/README.md
[buildingblocks]: https://github.com/Cubusky/BuildingBlocks
[buildingblocks-override]: https://github.com/Cubusky/BuildingBlocks#-extendable-and-overridable
[sync]: https://github.com/chickensoft-games/Sync
[discord]: https://discord.gg/c979gvkHdb
[sponsor]: https://github.com/sponsors/Cubusky
[gamearchitecture]: https://chickensoft.games/blog/game-architecture
[gamearchitecture-gamelogic]: https://chickensoft.games/blog/game-architecture#-pure-game-logic-layer
[autoinject]: https://github.com/chickensoft-games/AutoInject