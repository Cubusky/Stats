#### [Cubusky\.Stats\.Rpg](README.md 'README')

## Cubusky\.Stats\.Rpg Assembly
### Namespaces

<a name='Cubusky.Stats.Rpg'></a>

## Cubusky\.Stats\.Rpg Namespace
### Classes

<a name='Cubusky.Stats.Rpg.Currency_TNumber_'></a>

## 🪙 Currency\<TNumber\> Class

An observable stat clamped to a min and a max that can perform operations\.

```csharp
public class Currency<TNumber> : Cubusky.Stats.ClampedStat<TNumber>, Cubusky.Stats.Rpg.ICurrency<TNumber>, Cubusky.Stats.IClampedStat<TNumber>, Cubusky.Stats.IStat<TNumber>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Stat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Stat<TNumber>.Binding>, System.IDisposable, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.ClampedStat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.ClampedStat<TNumber>.Binding>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Rpg.Currency<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Rpg.Currency<TNumber>.Binding>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.TNumber'></a>

`TNumber`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → <em>Cubusky.Stats.Stat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.TNumber')<em>&gt;</em> → <em>Cubusky.Stats.ClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.TNumber')<em>&gt;</em> → Currency\<TNumber\>

Implements [Cubusky\.Stats\.Rpg\.ICurrency&lt;](README.md#Cubusky.Stats.Rpg.ICurrency_TNumber_ 'Cubusky\.Stats\.Rpg\.ICurrency\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ICurrency_TNumber_ 'Cubusky\.Stats\.Rpg\.ICurrency\<TNumber\>'), <em>Cubusky.Stats.IClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.Stats.IStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.Stat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.Stat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable'), <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.ClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.ClampedStat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;</em>[Cubusky\.Stats\.Rpg\.Currency&lt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_ 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_ 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>')<em>&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;</em>[Cubusky\.Stats\.Rpg\.Currency\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.Binding')<em>&gt;</em>

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Currency(TNumber,System.Collections.Generic.Comparer_TNumber_)'></a>

## 🪙 Currency\(TNumber, Comparer\<TNumber\>\) Constructor

An observable currency stat clamped to a min and max that can perform operations\.

```csharp
public Currency(TNumber value, System.Collections.Generic.Comparer<TNumber>? comparer=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Currency(TNumber,System.Collections.Generic.Comparer_TNumber_).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Currency(TNumber,System.Collections.Generic.Comparer_TNumber_).comparer'></a>

`comparer` [System\.Collections\.Generic\.Comparer&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')[TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.TNumber')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')

The comparer used for ordering; defaults to [System\.Collections\.Generic\.Comparer&lt;&gt;\.Default](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1.default 'System\.Collections\.Generic\.Comparer\`1\.Default')\.

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Currency(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_)'></a>

## 🪙 Currency\(TNumber, TNumber, Comparer\<TNumber\>\) Constructor

An observable currency stat clamped to a min and max that can perform operations\.

```csharp
public Currency(TNumber value, TNumber max, System.Collections.Generic.Comparer<TNumber>? comparer=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Currency(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Currency(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).max'></a>

`max` [TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.TNumber')

The inclusive maximum value\.

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Currency(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).comparer'></a>

`comparer` [System\.Collections\.Generic\.Comparer&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')[TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.TNumber')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')

The comparer used for ordering; defaults to [System\.Collections\.Generic\.Comparer&lt;&gt;\.Default](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1.default 'System\.Collections\.Generic\.Comparer\`1\.Default')\.

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Currency(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_)'></a>

## 🪙 Currency\(TNumber, TNumber, TNumber, Comparer\<TNumber\>\) Constructor

An observable currency stat clamped to a min and max that can perform operations\.

```csharp
public Currency(TNumber value, TNumber min, TNumber max, System.Collections.Generic.Comparer<TNumber>? comparer=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Currency(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Currency(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).min'></a>

`min` [TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.TNumber')

The inclusive minimum value\.

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Currency(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).max'></a>

`max` [TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.TNumber')

The inclusive maximum value\.

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Currency(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).comparer'></a>

`comparer` [System\.Collections\.Generic\.Comparer&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')[TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.TNumber')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')

The comparer used for ordering; defaults to [System\.Collections\.Generic\.Comparer&lt;&gt;\.Default](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1.default 'System\.Collections\.Generic\.Comparer\`1\.Default')\.

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Bind()'></a>

## 🪙 Currency\<TNumber\>\.Bind\(\) Method

```csharp
public Cubusky.Stats.Rpg.Currency<TNumber>.Binding Bind();
```

Implements [Bind\(\)](README.md#Cubusky.Stats.Rpg.ICurrency_TNumber_.Bind() 'Cubusky\.Stats\.Rpg\.ICurrency\<TNumber\>\.Bind\(\)'), <em>Bind()</em>, <em>Bind()</em>

#### Returns
[Cubusky\.Stats\.Rpg\.Currency\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.Binding')

</details>


<details>
<summary>Operators</summary>


<a name='Cubusky.Stats.Rpg.Currency_TNumber_.op_ImplicitCubusky.Stats.Rpg.Currency_TNumber_(TNumber)'></a>

## 🪙 Currency\<TNumber\>\.implicit operator Currency\<TNumber\>\(TNumber\) Operator

An observable currency stat clamped to a min and max that can perform operations\.

```csharp
public static Cubusky.Stats.Rpg.Currency<TNumber> implicit operator Cubusky.Stats.Rpg.Currency<TNumber>(TNumber value);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.op_ImplicitCubusky.Stats.Rpg.Currency_TNumber_(TNumber).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

#### Returns
[Cubusky\.Stats\.Rpg\.Currency&lt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_ 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_ 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>')

</details>


<details>
<summary>Explicit Interface Implementations</summary>


<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.Currency_TNumber__.Perform_TOperation_(TOperation)'></a>

## 🪙 Cubusky\.BuildingBlocks\.IOperator\<Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\>\.Perform\<TOperation\>\(TOperation\) Method

```csharp
void Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Rpg.Currency<TNumber>>.Perform<TOperation>(in TOperation operation)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Currency<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.Currency_TNumber__.Perform_TOperation_(TOperation).TOperation'></a>

`TOperation`
#### Parameters

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.Currency_TNumber__.Perform_TOperation_(TOperation).operation'></a>

`operation` [TOperation](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.Currency_TNumber__.Perform_TOperation_(TOperation).TOperation 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.Cubusky\.BuildingBlocks\.IOperator\<Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\>\.Perform\<TOperation\>\(TOperation\)\.TOperation')

Implements <em>Perform&lt;TOperation&gt;(TOperation)</em>


</details>

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Binding'></a>

## 🪙 Currency\<TNumber\>\.Binding Class

Registers callbacks for stat changes and operations\.

```csharp
public class Currency<TNumber>.Binding : Cubusky.Stats.ClampedStat<TNumber>.Binding
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Binding.TNumber'></a>

`TNumber`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → <em>Chickensoft.Sync.SyncBinding</em> → <em>Cubusky.Stats.Stat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.Binding\.TNumber')<em>&gt;</em> → <em>Cubusky.Stats.ClampedStat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.Binding\.TNumber')<em>&gt;</em> → Binding

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Binding.Binding(Chickensoft.Sync.ISyncSubject)'></a>

## 🪙 Binding\(ISyncSubject\) Constructor

Initializes a binding for a synchronization subject\.

```csharp
protected internal Binding(Chickensoft.Sync.ISyncSubject subject);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Binding.Binding(Chickensoft.Sync.ISyncSubject).subject'></a>

`subject` <em>Chickensoft.Sync.ISyncSubject</em>

The subject to observe\.

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_)'></a>

## 🪙 Currency\<TNumber\>\.Binding\.On\<TOperation\>\(Callback\<TOperation\>, Condition\<TOperation\>\) Method

Registers a callback for operations targeting this stat\.

```csharp
public Cubusky.Stats.Rpg.Currency<TNumber>.Binding On<TOperation>(Chickensoft.Sync.Callback<TOperation> callback, Chickensoft.Sync.Condition<TOperation>? condition=null)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Currency<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).TOperation'></a>

`TOperation`

The operation type to observe\.
#### Parameters

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).callback'></a>

`callback` <em>Chickensoft.Sync.Callback&lt;</em>[TOperation](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).TOperation 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.Binding\.On\<TOperation\>\(Chickensoft\.Sync\.Callback\<TOperation\>, Chickensoft\.Sync\.Condition\<TOperation\>\)\.TOperation')<em>&gt;</em>

The callback invoked when a matching operation is broadcast\.

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).condition'></a>

`condition` <em>Chickensoft.Sync.Condition&lt;</em>[TOperation](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).TOperation 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.Binding\.On\<TOperation\>\(Chickensoft\.Sync\.Callback\<TOperation\>, Chickensoft\.Sync\.Condition\<TOperation\>\)\.TOperation')<em>&gt;</em>

An optional predicate that determines whether the callback runs\.

#### Returns
[Cubusky\.Stats\.Rpg\.Currency\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.Binding\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.Binding')  
This binding, for chaining additional registrations\.


</details>

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Broadcaster'></a>

## 🪙 Currency\<TNumber\>\.Broadcaster Class

Broadcasts operations performed on this stat\.

```csharp
public class Currency<TNumber>.Broadcaster : Cubusky.Stats.ClampedStat<TNumber>.Broadcaster
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Broadcaster.TNumber'></a>

`TNumber`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → <em>Cubusky.Stats.Stat.Broadcaster&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.Broadcaster.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.Broadcaster\.TNumber')<em>&gt;</em> → <em>Cubusky.Stats.ClampedStat.Broadcaster&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.Broadcaster.TNumber 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.Broadcaster\.TNumber')<em>&gt;</em> → Broadcaster

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Broadcaster.Broadcaster(Chickensoft.Sync.SyncSubject)'></a>

## 🪙 Broadcaster\(SyncSubject\) Constructor

Initializes a broadcaster for a synchronization subject\.

```csharp
protected internal Broadcaster(Chickensoft.Sync.SyncSubject subject);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Broadcaster.Broadcaster(Chickensoft.Sync.SyncSubject).subject'></a>

`subject` <em>Chickensoft.Sync.SyncSubject</em>

The subject that sends broadcasts\.

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation)'></a>

## 🪙 Currency\<TNumber\>\.Broadcaster\.Broadcast\<TOperation\>\(TOperation\) Method

Broadcasts an operation to bindings listening to this stat\.

```csharp
public void Broadcast<TOperation>(in TOperation operation)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Currency<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation).TOperation'></a>

`TOperation`

An operation targeting this stat type\.
#### Parameters

<a name='Cubusky.Stats.Rpg.Currency_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation).operation'></a>

`operation` [TOperation](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation).TOperation 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.Broadcaster\.Broadcast\<TOperation\>\(TOperation\)\.TOperation')

The operation to broadcast\.


</details>

<a name='Cubusky.Stats.Rpg.Durability_TNumber_'></a>

## 🛡️ Durability\<TNumber\> Class

An observable stat clamped to a min and a max that can perform operations\.

```csharp
public class Durability<TNumber> : Cubusky.Stats.ClampedStat<TNumber>, Cubusky.Stats.Rpg.IDurability<TNumber>, Cubusky.Stats.IClampedStat<TNumber>, Cubusky.Stats.IStat<TNumber>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Stat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Stat<TNumber>.Binding>, System.IDisposable, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.ClampedStat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.ClampedStat<TNumber>.Binding>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Rpg.Durability<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Rpg.Durability<TNumber>.Binding>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.TNumber'></a>

`TNumber`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → <em>Cubusky.Stats.Stat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.TNumber')<em>&gt;</em> → <em>Cubusky.Stats.ClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.TNumber')<em>&gt;</em> → Durability\<TNumber\>

Implements [Cubusky\.Stats\.Rpg\.IDurability&lt;](README.md#Cubusky.Stats.Rpg.IDurability_TNumber_ 'Cubusky\.Stats\.Rpg\.IDurability\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.IDurability_TNumber_ 'Cubusky\.Stats\.Rpg\.IDurability\<TNumber\>'), <em>Cubusky.Stats.IClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.Stats.IStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.Stat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.Stat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable'), <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.ClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.ClampedStat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;</em>[Cubusky\.Stats\.Rpg\.Durability&lt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_ 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_ 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>')<em>&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;</em>[Cubusky\.Stats\.Rpg\.Durability\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.Binding')<em>&gt;</em>

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Durability(TNumber,System.Collections.Generic.Comparer_TNumber_)'></a>

## 🛡️ Durability\(TNumber, Comparer\<TNumber\>\) Constructor

An observable durability stat clamped to a min and max that can perform operations\.

```csharp
public Durability(TNumber value, System.Collections.Generic.Comparer<TNumber>? comparer=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Durability(TNumber,System.Collections.Generic.Comparer_TNumber_).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Durability(TNumber,System.Collections.Generic.Comparer_TNumber_).comparer'></a>

`comparer` [System\.Collections\.Generic\.Comparer&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')[TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.TNumber')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')

The comparer used for ordering; defaults to [System\.Collections\.Generic\.Comparer&lt;&gt;\.Default](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1.default 'System\.Collections\.Generic\.Comparer\`1\.Default')\.

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Durability(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_)'></a>

## 🛡️ Durability\(TNumber, TNumber, Comparer\<TNumber\>\) Constructor

An observable durability stat clamped to a min and max that can perform operations\.

```csharp
public Durability(TNumber value, TNumber max, System.Collections.Generic.Comparer<TNumber>? comparer=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Durability(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Durability(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).max'></a>

`max` [TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.TNumber')

The inclusive maximum value\.

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Durability(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).comparer'></a>

`comparer` [System\.Collections\.Generic\.Comparer&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')[TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.TNumber')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')

The comparer used for ordering; defaults to [System\.Collections\.Generic\.Comparer&lt;&gt;\.Default](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1.default 'System\.Collections\.Generic\.Comparer\`1\.Default')\.

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Durability(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_)'></a>

## 🛡️ Durability\(TNumber, TNumber, TNumber, Comparer\<TNumber\>\) Constructor

An observable durability stat clamped to a min and max that can perform operations\.

```csharp
public Durability(TNumber value, TNumber min, TNumber max, System.Collections.Generic.Comparer<TNumber>? comparer=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Durability(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Durability(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).min'></a>

`min` [TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.TNumber')

The inclusive minimum value\.

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Durability(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).max'></a>

`max` [TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.TNumber')

The inclusive maximum value\.

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Durability(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).comparer'></a>

`comparer` [System\.Collections\.Generic\.Comparer&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')[TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.TNumber')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')

The comparer used for ordering; defaults to [System\.Collections\.Generic\.Comparer&lt;&gt;\.Default](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1.default 'System\.Collections\.Generic\.Comparer\`1\.Default')\.

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Bind()'></a>

## 🛡️ Durability\<TNumber\>\.Bind\(\) Method

```csharp
public Cubusky.Stats.Rpg.Durability<TNumber>.Binding Bind();
```

Implements [Bind\(\)](README.md#Cubusky.Stats.Rpg.IDurability_TNumber_.Bind() 'Cubusky\.Stats\.Rpg\.IDurability\<TNumber\>\.Bind\(\)'), <em>Bind()</em>, <em>Bind()</em>

#### Returns
[Cubusky\.Stats\.Rpg\.Durability\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.Binding')

</details>


<details>
<summary>Operators</summary>


<a name='Cubusky.Stats.Rpg.Durability_TNumber_.op_ImplicitCubusky.Stats.Rpg.Durability_TNumber_(TNumber)'></a>

## 🛡️ Durability\<TNumber\>\.implicit operator Durability\<TNumber\>\(TNumber\) Operator

An observable durability stat clamped to a min and max that can perform operations\.

```csharp
public static Cubusky.Stats.Rpg.Durability<TNumber> implicit operator Cubusky.Stats.Rpg.Durability<TNumber>(TNumber value);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.op_ImplicitCubusky.Stats.Rpg.Durability_TNumber_(TNumber).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

#### Returns
[Cubusky\.Stats\.Rpg\.Durability&lt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_ 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_ 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>')

</details>


<details>
<summary>Explicit Interface Implementations</summary>


<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.Durability_TNumber__.Perform_TOperation_(TOperation)'></a>

## 🛡️ Cubusky\.BuildingBlocks\.IOperator\<Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\>\.Perform\<TOperation\>\(TOperation\) Method

```csharp
void Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Rpg.Durability<TNumber>>.Perform<TOperation>(in TOperation operation)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Durability<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.Durability_TNumber__.Perform_TOperation_(TOperation).TOperation'></a>

`TOperation`
#### Parameters

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.Durability_TNumber__.Perform_TOperation_(TOperation).operation'></a>

`operation` [TOperation](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.Durability_TNumber__.Perform_TOperation_(TOperation).TOperation 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.Cubusky\.BuildingBlocks\.IOperator\<Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\>\.Perform\<TOperation\>\(TOperation\)\.TOperation')

Implements <em>Perform&lt;TOperation&gt;(TOperation)</em>


</details>

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Binding'></a>

## 🛡️ Durability\<TNumber\>\.Binding Class

Registers callbacks for stat changes and operations\.

```csharp
public class Durability<TNumber>.Binding : Cubusky.Stats.ClampedStat<TNumber>.Binding
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Binding.TNumber'></a>

`TNumber`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → <em>Chickensoft.Sync.SyncBinding</em> → <em>Cubusky.Stats.Stat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.Binding\.TNumber')<em>&gt;</em> → <em>Cubusky.Stats.ClampedStat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.Binding\.TNumber')<em>&gt;</em> → Binding

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Binding.Binding(Chickensoft.Sync.ISyncSubject)'></a>

## 🛡️ Binding\(ISyncSubject\) Constructor

Initializes a binding for a synchronization subject\.

```csharp
protected internal Binding(Chickensoft.Sync.ISyncSubject subject);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Binding.Binding(Chickensoft.Sync.ISyncSubject).subject'></a>

`subject` <em>Chickensoft.Sync.ISyncSubject</em>

The subject to observe\.

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_)'></a>

## 🛡️ Durability\<TNumber\>\.Binding\.On\<TOperation\>\(Callback\<TOperation\>, Condition\<TOperation\>\) Method

Registers a callback for operations targeting this stat\.

```csharp
public Cubusky.Stats.Rpg.Durability<TNumber>.Binding On<TOperation>(Chickensoft.Sync.Callback<TOperation> callback, Chickensoft.Sync.Condition<TOperation>? condition=null)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Durability<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).TOperation'></a>

`TOperation`

The operation type to observe\.
#### Parameters

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).callback'></a>

`callback` <em>Chickensoft.Sync.Callback&lt;</em>[TOperation](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).TOperation 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.Binding\.On\<TOperation\>\(Chickensoft\.Sync\.Callback\<TOperation\>, Chickensoft\.Sync\.Condition\<TOperation\>\)\.TOperation')<em>&gt;</em>

The callback invoked when a matching operation is broadcast\.

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).condition'></a>

`condition` <em>Chickensoft.Sync.Condition&lt;</em>[TOperation](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).TOperation 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.Binding\.On\<TOperation\>\(Chickensoft\.Sync\.Callback\<TOperation\>, Chickensoft\.Sync\.Condition\<TOperation\>\)\.TOperation')<em>&gt;</em>

An optional predicate that determines whether the callback runs\.

#### Returns
[Cubusky\.Stats\.Rpg\.Durability\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.Binding\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.Binding')  
This binding, for chaining additional registrations\.


</details>

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Broadcaster'></a>

## 🛡️ Durability\<TNumber\>\.Broadcaster Class

Broadcasts operations performed on this stat\.

```csharp
public class Durability<TNumber>.Broadcaster : Cubusky.Stats.ClampedStat<TNumber>.Broadcaster
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Broadcaster.TNumber'></a>

`TNumber`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → <em>Cubusky.Stats.Stat.Broadcaster&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.Broadcaster.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.Broadcaster\.TNumber')<em>&gt;</em> → <em>Cubusky.Stats.ClampedStat.Broadcaster&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.Broadcaster.TNumber 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.Broadcaster\.TNumber')<em>&gt;</em> → Broadcaster

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Broadcaster.Broadcaster(Chickensoft.Sync.SyncSubject)'></a>

## 🛡️ Broadcaster\(SyncSubject\) Constructor

Initializes a broadcaster for a synchronization subject\.

```csharp
protected internal Broadcaster(Chickensoft.Sync.SyncSubject subject);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Broadcaster.Broadcaster(Chickensoft.Sync.SyncSubject).subject'></a>

`subject` <em>Chickensoft.Sync.SyncSubject</em>

The subject that sends broadcasts\.

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation)'></a>

## 🛡️ Durability\<TNumber\>\.Broadcaster\.Broadcast\<TOperation\>\(TOperation\) Method

Broadcasts an operation to bindings listening to this stat\.

```csharp
public void Broadcast<TOperation>(in TOperation operation)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Durability<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation).TOperation'></a>

`TOperation`

An operation targeting this stat type\.
#### Parameters

<a name='Cubusky.Stats.Rpg.Durability_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation).operation'></a>

`operation` [TOperation](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation).TOperation 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.Broadcaster\.Broadcast\<TOperation\>\(TOperation\)\.TOperation')

The operation to broadcast\.


</details>

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_'></a>

## ✨ ExperiencePoints\<TNumber\> Class

An observable stat clamped to a min and a max that can perform operations\.

```csharp
public class ExperiencePoints<TNumber> : Cubusky.Stats.ClampedStat<TNumber>, Cubusky.Stats.Rpg.IExperiencePoints<TNumber>, Cubusky.Stats.IClampedStat<TNumber>, Cubusky.Stats.IStat<TNumber>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Stat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Stat<TNumber>.Binding>, System.IDisposable, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.ClampedStat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.ClampedStat<TNumber>.Binding>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Rpg.ExperiencePoints<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Rpg.ExperiencePoints<TNumber>.Binding>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.TNumber'></a>

`TNumber`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → <em>Cubusky.Stats.Stat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.TNumber')<em>&gt;</em> → <em>Cubusky.Stats.ClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.TNumber')<em>&gt;</em> → ExperiencePoints\<TNumber\>

Implements [Cubusky\.Stats\.Rpg\.IExperiencePoints&lt;](README.md#Cubusky.Stats.Rpg.IExperiencePoints_TNumber_ 'Cubusky\.Stats\.Rpg\.IExperiencePoints\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.IExperiencePoints_TNumber_ 'Cubusky\.Stats\.Rpg\.IExperiencePoints\<TNumber\>'), <em>Cubusky.Stats.IClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.Stats.IStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.Stat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.Stat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable'), <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.ClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.ClampedStat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;</em>[Cubusky\.Stats\.Rpg\.ExperiencePoints&lt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>')<em>&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;</em>[Cubusky\.Stats\.Rpg\.ExperiencePoints\.Binding&lt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.Binding')<em>&gt;</em>

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.ExperiencePoints(TNumber,System.Collections.Generic.Comparer_TNumber_)'></a>

## ✨ ExperiencePoints\(TNumber, Comparer\<TNumber\>\) Constructor

An observable experience\-points stat clamped to a min and max that can perform operations\.

```csharp
public ExperiencePoints(TNumber value, System.Collections.Generic.Comparer<TNumber>? comparer=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.ExperiencePoints(TNumber,System.Collections.Generic.Comparer_TNumber_).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.ExperiencePoints(TNumber,System.Collections.Generic.Comparer_TNumber_).comparer'></a>

`comparer` [System\.Collections\.Generic\.Comparer&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.TNumber')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')

The comparer used for ordering; defaults to [System\.Collections\.Generic\.Comparer&lt;&gt;\.Default](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1.default 'System\.Collections\.Generic\.Comparer\`1\.Default')\.

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.ExperiencePoints(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_)'></a>

## ✨ ExperiencePoints\(TNumber, TNumber, Comparer\<TNumber\>\) Constructor

An observable experience\-points stat clamped to a min and max that can perform operations\.

```csharp
public ExperiencePoints(TNumber value, TNumber max, System.Collections.Generic.Comparer<TNumber>? comparer=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.ExperiencePoints(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.ExperiencePoints(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).max'></a>

`max` [TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.TNumber')

The inclusive maximum value\.

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.ExperiencePoints(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).comparer'></a>

`comparer` [System\.Collections\.Generic\.Comparer&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.TNumber')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')

The comparer used for ordering; defaults to [System\.Collections\.Generic\.Comparer&lt;&gt;\.Default](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1.default 'System\.Collections\.Generic\.Comparer\`1\.Default')\.

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.ExperiencePoints(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_)'></a>

## ✨ ExperiencePoints\(TNumber, TNumber, TNumber, Comparer\<TNumber\>\) Constructor

An observable experience\-points stat clamped to a min and max that can perform operations\.

```csharp
public ExperiencePoints(TNumber value, TNumber min, TNumber max, System.Collections.Generic.Comparer<TNumber>? comparer=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.ExperiencePoints(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.ExperiencePoints(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).min'></a>

`min` [TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.TNumber')

The inclusive minimum value\.

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.ExperiencePoints(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).max'></a>

`max` [TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.TNumber')

The inclusive maximum value\.

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.ExperiencePoints(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).comparer'></a>

`comparer` [System\.Collections\.Generic\.Comparer&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.TNumber')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')

The comparer used for ordering; defaults to [System\.Collections\.Generic\.Comparer&lt;&gt;\.Default](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1.default 'System\.Collections\.Generic\.Comparer\`1\.Default')\.

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Bind()'></a>

## ✨ ExperiencePoints\<TNumber\>\.Bind\(\) Method

```csharp
public Cubusky.Stats.Rpg.ExperiencePoints<TNumber>.Binding Bind();
```

Implements [Bind\(\)](README.md#Cubusky.Stats.Rpg.IExperiencePoints_TNumber_.Bind() 'Cubusky\.Stats\.Rpg\.IExperiencePoints\<TNumber\>\.Bind\(\)'), <em>Bind()</em>, <em>Bind()</em>

#### Returns
[Cubusky\.Stats\.Rpg\.ExperiencePoints\.Binding&lt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.Binding')

</details>


<details>
<summary>Operators</summary>


<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.op_ImplicitCubusky.Stats.Rpg.ExperiencePoints_TNumber_(TNumber)'></a>

## ✨ ExperiencePoints\<TNumber\>\.implicit operator ExperiencePoints\<TNumber\>\(TNumber\) Operator

An observable experience\-points stat clamped to a min and max that can perform operations\.

```csharp
public static Cubusky.Stats.Rpg.ExperiencePoints<TNumber> implicit operator Cubusky.Stats.Rpg.ExperiencePoints<TNumber>(TNumber value);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.op_ImplicitCubusky.Stats.Rpg.ExperiencePoints_TNumber_(TNumber).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

#### Returns
[Cubusky\.Stats\.Rpg\.ExperiencePoints&lt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>')

</details>


<details>
<summary>Explicit Interface Implementations</summary>


<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.ExperiencePoints_TNumber__.Perform_TOperation_(TOperation)'></a>

## ✨ Cubusky\.BuildingBlocks\.IOperator\<Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\>\.Perform\<TOperation\>\(TOperation\) Method

```csharp
void Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Rpg.ExperiencePoints<TNumber>>.Perform<TOperation>(in TOperation operation)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.ExperiencePoints<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.ExperiencePoints_TNumber__.Perform_TOperation_(TOperation).TOperation'></a>

`TOperation`
#### Parameters

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.ExperiencePoints_TNumber__.Perform_TOperation_(TOperation).operation'></a>

`operation` [TOperation](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.ExperiencePoints_TNumber__.Perform_TOperation_(TOperation).TOperation 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.Cubusky\.BuildingBlocks\.IOperator\<Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\>\.Perform\<TOperation\>\(TOperation\)\.TOperation')

Implements <em>Perform&lt;TOperation&gt;(TOperation)</em>


</details>

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Binding'></a>

## ✨ ExperiencePoints\<TNumber\>\.Binding Class

Registers callbacks for stat changes and operations\.

```csharp
public class ExperiencePoints<TNumber>.Binding : Cubusky.Stats.ClampedStat<TNumber>.Binding
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Binding.TNumber'></a>

`TNumber`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → <em>Chickensoft.Sync.SyncBinding</em> → <em>Cubusky.Stats.Stat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.Binding\.TNumber')<em>&gt;</em> → <em>Cubusky.Stats.ClampedStat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.Binding\.TNumber')<em>&gt;</em> → Binding

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Binding.Binding(Chickensoft.Sync.ISyncSubject)'></a>

## ✨ Binding\(ISyncSubject\) Constructor

Initializes a binding for a synchronization subject\.

```csharp
protected internal Binding(Chickensoft.Sync.ISyncSubject subject);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Binding.Binding(Chickensoft.Sync.ISyncSubject).subject'></a>

`subject` <em>Chickensoft.Sync.ISyncSubject</em>

The subject to observe\.

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_)'></a>

## ✨ ExperiencePoints\<TNumber\>\.Binding\.On\<TOperation\>\(Callback\<TOperation\>, Condition\<TOperation\>\) Method

Registers a callback for operations targeting this stat\.

```csharp
public Cubusky.Stats.Rpg.ExperiencePoints<TNumber>.Binding On<TOperation>(Chickensoft.Sync.Callback<TOperation> callback, Chickensoft.Sync.Condition<TOperation>? condition=null)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.ExperiencePoints<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).TOperation'></a>

`TOperation`

The operation type to observe\.
#### Parameters

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).callback'></a>

`callback` <em>Chickensoft.Sync.Callback&lt;</em>[TOperation](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).TOperation 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.Binding\.On\<TOperation\>\(Chickensoft\.Sync\.Callback\<TOperation\>, Chickensoft\.Sync\.Condition\<TOperation\>\)\.TOperation')<em>&gt;</em>

The callback invoked when a matching operation is broadcast\.

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).condition'></a>

`condition` <em>Chickensoft.Sync.Condition&lt;</em>[TOperation](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).TOperation 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.Binding\.On\<TOperation\>\(Chickensoft\.Sync\.Callback\<TOperation\>, Chickensoft\.Sync\.Condition\<TOperation\>\)\.TOperation')<em>&gt;</em>

An optional predicate that determines whether the callback runs\.

#### Returns
[Cubusky\.Stats\.Rpg\.ExperiencePoints\.Binding&lt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.Binding\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.Binding')  
This binding, for chaining additional registrations\.


</details>

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Broadcaster'></a>

## ✨ ExperiencePoints\<TNumber\>\.Broadcaster Class

Broadcasts operations performed on this stat\.

```csharp
public class ExperiencePoints<TNumber>.Broadcaster : Cubusky.Stats.ClampedStat<TNumber>.Broadcaster
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Broadcaster.TNumber'></a>

`TNumber`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → <em>Cubusky.Stats.Stat.Broadcaster&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Broadcaster.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.Broadcaster\.TNumber')<em>&gt;</em> → <em>Cubusky.Stats.ClampedStat.Broadcaster&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Broadcaster.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.Broadcaster\.TNumber')<em>&gt;</em> → Broadcaster

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Broadcaster.Broadcaster(Chickensoft.Sync.SyncSubject)'></a>

## ✨ Broadcaster\(SyncSubject\) Constructor

Initializes a broadcaster for a synchronization subject\.

```csharp
protected internal Broadcaster(Chickensoft.Sync.SyncSubject subject);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Broadcaster.Broadcaster(Chickensoft.Sync.SyncSubject).subject'></a>

`subject` <em>Chickensoft.Sync.SyncSubject</em>

The subject that sends broadcasts\.

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation)'></a>

## ✨ ExperiencePoints\<TNumber\>\.Broadcaster\.Broadcast\<TOperation\>\(TOperation\) Method

Broadcasts an operation to bindings listening to this stat\.

```csharp
public void Broadcast<TOperation>(in TOperation operation)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.ExperiencePoints<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation).TOperation'></a>

`TOperation`

An operation targeting this stat type\.
#### Parameters

<a name='Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation).operation'></a>

`operation` [TOperation](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation).TOperation 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.Broadcaster\.Broadcast\<TOperation\>\(TOperation\)\.TOperation')

The operation to broadcast\.


</details>

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_'></a>

## ❤️ HitPoints\<TNumber\> Class

An observable stat clamped to a min and a max that can perform operations\.

```csharp
public class HitPoints<TNumber> : Cubusky.Stats.ClampedStat<TNumber>, Chickensoft.Sync.IPerform<Cubusky.Stats.Rpg.HitPoints<TNumber>.SyncIsDeadOp>, Cubusky.Stats.Rpg.IHitPoints<TNumber>, Cubusky.Stats.IClampedStat<TNumber>, Cubusky.Stats.IStat<TNumber>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Stat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Stat<TNumber>.Binding>, System.IDisposable, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.ClampedStat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.ClampedStat<TNumber>.Binding>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Rpg.HitPoints<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Rpg.HitPoints<TNumber>.Binding>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber'></a>

`TNumber`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → <em>Cubusky.Stats.Stat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')<em>&gt;</em> → <em>Cubusky.Stats.ClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')<em>&gt;</em> → HitPoints\<TNumber\>

Implements <em>Chickensoft.Sync.IPerform&lt;Cubusky.Stats.Rpg.HitPoints.SyncIsDeadOp&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, [Cubusky\.Stats\.Rpg\.IHitPoints&lt;](README.md#Cubusky.Stats.Rpg.IHitPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.IHitPoints\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.IHitPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.IHitPoints\<TNumber\>'), <em>Cubusky.Stats.IClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.Stats.IStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.Stat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.Stat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable'), <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.ClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.ClampedStat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;</em>[Cubusky\.Stats\.Rpg\.HitPoints&lt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>')<em>&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;</em>[Cubusky\.Stats\.Rpg\.HitPoints\.Binding&lt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Binding')<em>&gt;</em>

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.HitPoints(TNumber,System.Collections.Generic.Comparer_TNumber_)'></a>

## ❤️ HitPoints\(TNumber, Comparer\<TNumber\>\) Constructor

An observable hit\-points stat clamped to a min and max that can perform operations\.

```csharp
public HitPoints(TNumber value, System.Collections.Generic.Comparer<TNumber>? comparer=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.HitPoints(TNumber,System.Collections.Generic.Comparer_TNumber_).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.HitPoints(TNumber,System.Collections.Generic.Comparer_TNumber_).comparer'></a>

`comparer` [System\.Collections\.Generic\.Comparer&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')

The comparer used for ordering; defaults to [System\.Collections\.Generic\.Comparer&lt;&gt;\.Default](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1.default 'System\.Collections\.Generic\.Comparer\`1\.Default')\.

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.HitPoints(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_)'></a>

## ❤️ HitPoints\(TNumber, TNumber, Comparer\<TNumber\>\) Constructor

An observable hit\-points stat clamped to a min and max that can perform operations\.

```csharp
public HitPoints(TNumber value, TNumber max, System.Collections.Generic.Comparer<TNumber>? comparer=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.HitPoints(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.HitPoints(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).max'></a>

`max` [TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')

The inclusive maximum value\.

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.HitPoints(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).comparer'></a>

`comparer` [System\.Collections\.Generic\.Comparer&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')

The comparer used for ordering; defaults to [System\.Collections\.Generic\.Comparer&lt;&gt;\.Default](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1.default 'System\.Collections\.Generic\.Comparer\`1\.Default')\.

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.HitPoints(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_)'></a>

## ❤️ HitPoints\(TNumber, TNumber, TNumber, Comparer\<TNumber\>\) Constructor

An observable hit\-points stat clamped to a min and max that can perform operations\.

```csharp
public HitPoints(TNumber value, TNumber min, TNumber max, System.Collections.Generic.Comparer<TNumber>? comparer=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.HitPoints(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.HitPoints(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).min'></a>

`min` [TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')

The inclusive minimum value\.

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.HitPoints(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).max'></a>

`max` [TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')

The inclusive maximum value\.

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.HitPoints(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).comparer'></a>

`comparer` [System\.Collections\.Generic\.Comparer&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')

The comparer used for ordering; defaults to [System\.Collections\.Generic\.Comparer&lt;&gt;\.Default](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1.default 'System\.Collections\.Generic\.Comparer\`1\.Default')\.

</details>


<details>
<summary>Properties</summary>


<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.IsDead'></a>

## ❤️ HitPoints\<TNumber\>\.IsDead Property

Gets whether the hit\-points value is zero or negative\.

```csharp
public bool IsDead { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Bind()'></a>

## ❤️ HitPoints\<TNumber\>\.Bind\(\) Method

```csharp
public Cubusky.Stats.Rpg.HitPoints<TNumber>.Binding Bind();
```

Implements [Bind\(\)](README.md#Cubusky.Stats.Rpg.IHitPoints_TNumber_.Bind() 'Cubusky\.Stats\.Rpg\.IHitPoints\<TNumber\>\.Bind\(\)'), <em>Bind()</em>, <em>Bind()</em>

#### Returns
[Cubusky\.Stats\.Rpg\.HitPoints\.Binding&lt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Binding')

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Perform(Cubusky.Stats.Stat_TNumber_.SetValueOp)'></a>

## ❤️ HitPoints\<TNumber\>\.Perform\(SetValueOp\) Method

Sets and broadcasts the value\.

```csharp
protected override void Perform(in Cubusky.Stats.Stat<TNumber>.SetValueOp op);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Perform(Cubusky.Stats.Stat_TNumber_.SetValueOp).op'></a>

`op` <em>Cubusky.Stats.Stat.SetValueOp&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')<em>&gt;</em>

</details>


<details>
<summary>Operators</summary>


<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.op_ImplicitCubusky.Stats.Rpg.HitPoints_TNumber_(TNumber)'></a>

## ❤️ HitPoints\<TNumber\>\.implicit operator HitPoints\<TNumber\>\(TNumber\) Operator

An observable hit\-points stat clamped to a min and max that can perform operations\.

```csharp
public static Cubusky.Stats.Rpg.HitPoints<TNumber> implicit operator Cubusky.Stats.Rpg.HitPoints<TNumber>(TNumber value);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.op_ImplicitCubusky.Stats.Rpg.HitPoints_TNumber_(TNumber).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

#### Returns
[Cubusky\.Stats\.Rpg\.HitPoints&lt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>')

</details>


<details>
<summary>Explicit Interface Implementations</summary>


<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Chickensoft.Sync.IPerform_Cubusky.Stats.Rpg.HitPoints_TNumber_.SyncIsDeadOp_.Perform(Cubusky.Stats.Rpg.HitPoints_TNumber_.SyncIsDeadOp)'></a>

## ❤️ Chickensoft\.Sync\.IPerform\<Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.SyncIsDeadOp\>\.Perform\(SyncIsDeadOp\) Method

```csharp
void Chickensoft.Sync.IPerform<Cubusky.Stats.Rpg.HitPoints<TNumber>.SyncIsDeadOp>.Perform(in Cubusky.Stats.Rpg.HitPoints<TNumber>.SyncIsDeadOp op);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Chickensoft.Sync.IPerform_Cubusky.Stats.Rpg.HitPoints_TNumber_.SyncIsDeadOp_.Perform(Cubusky.Stats.Rpg.HitPoints_TNumber_.SyncIsDeadOp).op'></a>

`op` <em>Cubusky.Stats.Rpg.HitPoints.SyncIsDeadOp&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.TNumber')<em>&gt;</em>

Implements <em>Perform(SyncIsDeadOp)</em>

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.HitPoints_TNumber__.Perform_TOperation_(TOperation)'></a>

## ❤️ Cubusky\.BuildingBlocks\.IOperator\<Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\>\.Perform\<TOperation\>\(TOperation\) Method

```csharp
void Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Rpg.HitPoints<TNumber>>.Perform<TOperation>(in TOperation operation)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.HitPoints<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.HitPoints_TNumber__.Perform_TOperation_(TOperation).TOperation'></a>

`TOperation`
#### Parameters

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.HitPoints_TNumber__.Perform_TOperation_(TOperation).operation'></a>

`operation` [TOperation](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.HitPoints_TNumber__.Perform_TOperation_(TOperation).TOperation 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Cubusky\.BuildingBlocks\.IOperator\<Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\>\.Perform\<TOperation\>\(TOperation\)\.TOperation')

Implements <em>Perform&lt;TOperation&gt;(TOperation)</em>


</details>

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding'></a>

## ❤️ HitPoints\<TNumber\>\.Binding Class

Registers callbacks for stat changes and operations\.

```csharp
public class HitPoints<TNumber>.Binding : Cubusky.Stats.ClampedStat<TNumber>.Binding
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding.TNumber'></a>

`TNumber`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → <em>Chickensoft.Sync.SyncBinding</em> → <em>Cubusky.Stats.Stat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Binding\.TNumber')<em>&gt;</em> → <em>Cubusky.Stats.ClampedStat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Binding\.TNumber')<em>&gt;</em> → Binding

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding.Binding(Chickensoft.Sync.ISyncSubject)'></a>

## ❤️ Binding\(ISyncSubject\) Constructor

Initializes a binding for a synchronization subject\.

```csharp
protected internal Binding(Chickensoft.Sync.ISyncSubject subject);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding.Binding(Chickensoft.Sync.ISyncSubject).subject'></a>

`subject` <em>Chickensoft.Sync.ISyncSubject</em>

The subject to observe\.

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_)'></a>

## ❤️ HitPoints\<TNumber\>\.Binding\.On\<TOperation\>\(Callback\<TOperation\>, Condition\<TOperation\>\) Method

Registers a callback for operations targeting this stat\.

```csharp
public Cubusky.Stats.Rpg.HitPoints<TNumber>.Binding On<TOperation>(Chickensoft.Sync.Callback<TOperation> callback, Chickensoft.Sync.Condition<TOperation>? condition=null)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.HitPoints<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).TOperation'></a>

`TOperation`

The operation type to observe\.
#### Parameters

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).callback'></a>

`callback` <em>Chickensoft.Sync.Callback&lt;</em>[TOperation](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).TOperation 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Binding\.On\<TOperation\>\(Chickensoft\.Sync\.Callback\<TOperation\>, Chickensoft\.Sync\.Condition\<TOperation\>\)\.TOperation')<em>&gt;</em>

The callback invoked when a matching operation is broadcast\.

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).condition'></a>

`condition` <em>Chickensoft.Sync.Condition&lt;</em>[TOperation](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).TOperation 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Binding\.On\<TOperation\>\(Chickensoft\.Sync\.Callback\<TOperation\>, Chickensoft\.Sync\.Condition\<TOperation\>\)\.TOperation')<em>&gt;</em>

An optional predicate that determines whether the callback runs\.

#### Returns
[Cubusky\.Stats\.Rpg\.HitPoints\.Binding&lt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Binding\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Binding')  
This binding, for chaining additional registrations\.

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding.OnIsDead(System.Action_TNumber_,System.Func_TNumber,bool_)'></a>

## ❤️ HitPoints\<TNumber\>\.Binding\.OnIsDead\(Action\<TNumber\>, Func\<TNumber,bool\>\) Method

Invokes a callback immediately with the is dead state and again when the dead state changes\.

```csharp
public Cubusky.Stats.Rpg.HitPoints<TNumber>.Binding OnIsDead(System.Action<TNumber> callback, System.Func<TNumber,bool>? condition=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding.OnIsDead(System.Action_TNumber_,System.Func_TNumber,bool_).callback'></a>

`callback` [System\.Action&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Binding\.TNumber')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')

The callback receiving the current value\.

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding.OnIsDead(System.Action_TNumber_,System.Func_TNumber,bool_).condition'></a>

`condition` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Binding\.TNumber')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

An optional predicate that must return [true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') for the callback to run\.

#### Returns
[Cubusky\.Stats\.Rpg\.HitPoints\.Binding&lt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Binding\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Binding')  
This binding, for chaining additional registrations\.


</details>

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster'></a>

## ❤️ HitPoints\<TNumber\>\.Broadcaster Class

Broadcasts operations performed on this stat\.

```csharp
public class HitPoints<TNumber>.Broadcaster : Cubusky.Stats.ClampedStat<TNumber>.Broadcaster
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster.TNumber'></a>

`TNumber`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → <em>Cubusky.Stats.Stat.Broadcaster&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Broadcaster\.TNumber')<em>&gt;</em> → <em>Cubusky.Stats.ClampedStat.Broadcaster&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Broadcaster\.TNumber')<em>&gt;</em> → Broadcaster

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster.Broadcaster(Chickensoft.Sync.SyncSubject)'></a>

## ❤️ Broadcaster\(SyncSubject\) Constructor

Initializes a broadcaster for a synchronization subject\.

```csharp
protected internal Broadcaster(Chickensoft.Sync.SyncSubject subject);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster.Broadcaster(Chickensoft.Sync.SyncSubject).subject'></a>

`subject` <em>Chickensoft.Sync.SyncSubject</em>

The subject that sends broadcasts\.

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation)'></a>

## ❤️ HitPoints\<TNumber\>\.Broadcaster\.Broadcast\<TOperation\>\(TOperation\) Method

Broadcasts an operation to bindings listening to this stat\.

```csharp
public void Broadcast<TOperation>(in TOperation operation)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.HitPoints<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation).TOperation'></a>

`TOperation`

An operation targeting this stat type\.
#### Parameters

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation).operation'></a>

`operation` [TOperation](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation).TOperation 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Broadcaster\.Broadcast\<TOperation\>\(TOperation\)\.TOperation')

The operation to broadcast\.


</details>

<a name='Cubusky.Stats.Rpg.Level_TInteger_'></a>

## 🔝 Level\<TInteger\> Class

An observable stat clamped to a min and a max that can perform operations\.

```csharp
public class Level<TInteger> : Cubusky.Stats.ClampedStat<TInteger>, Cubusky.Stats.Rpg.ILevel<TInteger>, Cubusky.Stats.IClampedStat<TInteger>, Cubusky.Stats.IStat<TInteger>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Stat<TInteger>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Stat<TInteger>.Binding>, System.IDisposable, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.ClampedStat<TInteger>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.ClampedStat<TInteger>.Binding>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Rpg.Level<TInteger>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Rpg.Level<TInteger>.Binding>
    where TInteger : System.Numerics.IBinaryInteger<TInteger>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Level_TInteger_.TInteger'></a>

`TInteger`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → <em>Cubusky.Stats.Stat&lt;</em>[TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.TInteger')<em>&gt;</em> → <em>Cubusky.Stats.ClampedStat&lt;</em>[TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.TInteger')<em>&gt;</em> → Level\<TInteger\>

Implements [Cubusky\.Stats\.Rpg\.ILevel&lt;](README.md#Cubusky.Stats.Rpg.ILevel_TInteger_ 'Cubusky\.Stats\.Rpg\.ILevel\<TInteger\>')[TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.TInteger')[&gt;](README.md#Cubusky.Stats.Rpg.ILevel_TInteger_ 'Cubusky\.Stats\.Rpg\.ILevel\<TInteger\>'), <em>Cubusky.Stats.IClampedStat&lt;</em>[TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.TInteger')<em>&gt;</em>, <em>Cubusky.Stats.IStat&lt;</em>[TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.TInteger')<em>&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.Stat&lt;</em>[TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.TInteger')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.Stat.Binding&lt;</em>[TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.TInteger')<em>&gt;&gt;</em>, [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable'), <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.ClampedStat&lt;</em>[TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.TInteger')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.ClampedStat.Binding&lt;</em>[TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.TInteger')<em>&gt;&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;</em>[Cubusky\.Stats\.Rpg\.Level&lt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_ 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>')[TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.TInteger')[&gt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_ 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>')<em>&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;</em>[Cubusky\.Stats\.Rpg\.Level\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_.Binding 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.Binding')[TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.TInteger')[&gt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_.Binding 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.Binding')<em>&gt;</em>

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Level_TInteger_.Level(TInteger,System.Collections.Generic.Comparer_TInteger_)'></a>

## 🔝 Level\(TInteger, Comparer\<TInteger\>\) Constructor

An observable level stat clamped to a min and max that can perform operations\.

```csharp
public Level(TInteger value, System.Collections.Generic.Comparer<TInteger>? comparer=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Level_TInteger_.Level(TInteger,System.Collections.Generic.Comparer_TInteger_).value'></a>

`value` [TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.TInteger')

The initial value, which must be within the bounds\.

<a name='Cubusky.Stats.Rpg.Level_TInteger_.Level(TInteger,System.Collections.Generic.Comparer_TInteger_).comparer'></a>

`comparer` [System\.Collections\.Generic\.Comparer&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')[TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.TInteger')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')

The comparer used for ordering; defaults to [System\.Collections\.Generic\.Comparer&lt;&gt;\.Default](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1.default 'System\.Collections\.Generic\.Comparer\`1\.Default')\.

<a name='Cubusky.Stats.Rpg.Level_TInteger_.Level(TInteger,TInteger,System.Collections.Generic.Comparer_TInteger_)'></a>

## 🔝 Level\(TInteger, TInteger, Comparer\<TInteger\>\) Constructor

An observable level stat clamped to a min and max that can perform operations\.

```csharp
public Level(TInteger value, TInteger max, System.Collections.Generic.Comparer<TInteger>? comparer=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Level_TInteger_.Level(TInteger,TInteger,System.Collections.Generic.Comparer_TInteger_).value'></a>

`value` [TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.TInteger')

The initial value, which must be within the bounds\.

<a name='Cubusky.Stats.Rpg.Level_TInteger_.Level(TInteger,TInteger,System.Collections.Generic.Comparer_TInteger_).max'></a>

`max` [TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.TInteger')

The inclusive maximum value\.

<a name='Cubusky.Stats.Rpg.Level_TInteger_.Level(TInteger,TInteger,System.Collections.Generic.Comparer_TInteger_).comparer'></a>

`comparer` [System\.Collections\.Generic\.Comparer&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')[TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.TInteger')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')

The comparer used for ordering; defaults to [System\.Collections\.Generic\.Comparer&lt;&gt;\.Default](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1.default 'System\.Collections\.Generic\.Comparer\`1\.Default')\.

<a name='Cubusky.Stats.Rpg.Level_TInteger_.Level(TInteger,TInteger,TInteger,System.Collections.Generic.Comparer_TInteger_)'></a>

## 🔝 Level\(TInteger, TInteger, TInteger, Comparer\<TInteger\>\) Constructor

An observable level stat clamped to a min and max that can perform operations\.

```csharp
public Level(TInteger value, TInteger min, TInteger max, System.Collections.Generic.Comparer<TInteger>? comparer=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Level_TInteger_.Level(TInteger,TInteger,TInteger,System.Collections.Generic.Comparer_TInteger_).value'></a>

`value` [TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.TInteger')

The initial value, which must be within the bounds\.

<a name='Cubusky.Stats.Rpg.Level_TInteger_.Level(TInteger,TInteger,TInteger,System.Collections.Generic.Comparer_TInteger_).min'></a>

`min` [TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.TInteger')

The inclusive minimum value\.

<a name='Cubusky.Stats.Rpg.Level_TInteger_.Level(TInteger,TInteger,TInteger,System.Collections.Generic.Comparer_TInteger_).max'></a>

`max` [TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.TInteger')

The inclusive maximum value\.

<a name='Cubusky.Stats.Rpg.Level_TInteger_.Level(TInteger,TInteger,TInteger,System.Collections.Generic.Comparer_TInteger_).comparer'></a>

`comparer` [System\.Collections\.Generic\.Comparer&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')[TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.TInteger')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')

The comparer used for ordering; defaults to [System\.Collections\.Generic\.Comparer&lt;&gt;\.Default](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1.default 'System\.Collections\.Generic\.Comparer\`1\.Default')\.

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Level_TInteger_.Bind()'></a>

## 🔝 Level\<TInteger\>\.Bind\(\) Method

```csharp
public Cubusky.Stats.Rpg.Level<TInteger>.Binding Bind();
```

Implements [Bind\(\)](README.md#Cubusky.Stats.Rpg.ILevel_TInteger_.Bind() 'Cubusky\.Stats\.Rpg\.ILevel\<TInteger\>\.Bind\(\)'), <em>Bind()</em>, <em>Bind()</em>

#### Returns
[Cubusky\.Stats\.Rpg\.Level\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_.Binding 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.Binding')[TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.TInteger')[&gt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_.Binding 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.Binding')

</details>


<details>
<summary>Operators</summary>


<a name='Cubusky.Stats.Rpg.Level_TInteger_.op_ImplicitCubusky.Stats.Rpg.Level_TInteger_(TInteger)'></a>

## 🔝 Level\<TInteger\>\.implicit operator Level\<TInteger\>\(TInteger\) Operator

An observable level stat clamped to a min and max that can perform operations\.

```csharp
public static Cubusky.Stats.Rpg.Level<TInteger> implicit operator Cubusky.Stats.Rpg.Level<TInteger>(TInteger value);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Level_TInteger_.op_ImplicitCubusky.Stats.Rpg.Level_TInteger_(TInteger).value'></a>

`value` [TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.TInteger')

The initial value, which must be within the bounds\.

#### Returns
[Cubusky\.Stats\.Rpg\.Level&lt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_ 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>')[TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.TInteger')[&gt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_ 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>')

</details>


<details>
<summary>Explicit Interface Implementations</summary>


<a name='Cubusky.Stats.Rpg.Level_TInteger_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.Level_TInteger__.Perform_TOperation_(TOperation)'></a>

## 🔝 Cubusky\.BuildingBlocks\.IOperator\<Cubusky\.Stats\.Rpg\.Level\<TInteger\>\>\.Perform\<TOperation\>\(TOperation\) Method

```csharp
void Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Rpg.Level<TInteger>>.Perform<TOperation>(in TOperation operation)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Level<TInteger>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.Level_TInteger_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.Level_TInteger__.Perform_TOperation_(TOperation).TOperation'></a>

`TOperation`
#### Parameters

<a name='Cubusky.Stats.Rpg.Level_TInteger_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.Level_TInteger__.Perform_TOperation_(TOperation).operation'></a>

`operation` [TOperation](README.md#Cubusky.Stats.Rpg.Level_TInteger_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.Level_TInteger__.Perform_TOperation_(TOperation).TOperation 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.Cubusky\.BuildingBlocks\.IOperator\<Cubusky\.Stats\.Rpg\.Level\<TInteger\>\>\.Perform\<TOperation\>\(TOperation\)\.TOperation')

Implements <em>Perform&lt;TOperation&gt;(TOperation)</em>


</details>

<a name='Cubusky.Stats.Rpg.Level_TInteger_.Binding'></a>

## 🔝 Level\<TInteger\>\.Binding Class

Registers callbacks for stat changes and operations\.

```csharp
public class Level<TInteger>.Binding : Cubusky.Stats.ClampedStat<TInteger>.Binding
    where TInteger : System.Numerics.IBinaryInteger<TInteger>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Level_TInteger_.Binding.TInteger'></a>

`TInteger`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → <em>Chickensoft.Sync.SyncBinding</em> → <em>Cubusky.Stats.Stat.Binding&lt;</em>[TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.Binding.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.Binding\.TInteger')<em>&gt;</em> → <em>Cubusky.Stats.ClampedStat.Binding&lt;</em>[TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.Binding.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.Binding\.TInteger')<em>&gt;</em> → Binding

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Level_TInteger_.Binding.Binding(Chickensoft.Sync.ISyncSubject)'></a>

## 🔝 Binding\(ISyncSubject\) Constructor

Initializes a binding for a synchronization subject\.

```csharp
protected internal Binding(Chickensoft.Sync.ISyncSubject subject);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Level_TInteger_.Binding.Binding(Chickensoft.Sync.ISyncSubject).subject'></a>

`subject` <em>Chickensoft.Sync.ISyncSubject</em>

The subject to observe\.

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Level_TInteger_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_)'></a>

## 🔝 Level\<TInteger\>\.Binding\.On\<TOperation\>\(Callback\<TOperation\>, Condition\<TOperation\>\) Method

Registers a callback for operations targeting this stat\.

```csharp
public Cubusky.Stats.Rpg.Level<TInteger>.Binding On<TOperation>(Chickensoft.Sync.Callback<TOperation> callback, Chickensoft.Sync.Condition<TOperation>? condition=null)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Level<TInteger>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.Level_TInteger_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).TOperation'></a>

`TOperation`

The operation type to observe\.
#### Parameters

<a name='Cubusky.Stats.Rpg.Level_TInteger_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).callback'></a>

`callback` <em>Chickensoft.Sync.Callback&lt;</em>[TOperation](README.md#Cubusky.Stats.Rpg.Level_TInteger_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).TOperation 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.Binding\.On\<TOperation\>\(Chickensoft\.Sync\.Callback\<TOperation\>, Chickensoft\.Sync\.Condition\<TOperation\>\)\.TOperation')<em>&gt;</em>

The callback invoked when a matching operation is broadcast\.

<a name='Cubusky.Stats.Rpg.Level_TInteger_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).condition'></a>

`condition` <em>Chickensoft.Sync.Condition&lt;</em>[TOperation](README.md#Cubusky.Stats.Rpg.Level_TInteger_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).TOperation 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.Binding\.On\<TOperation\>\(Chickensoft\.Sync\.Callback\<TOperation\>, Chickensoft\.Sync\.Condition\<TOperation\>\)\.TOperation')<em>&gt;</em>

An optional predicate that determines whether the callback runs\.

#### Returns
[Cubusky\.Stats\.Rpg\.Level\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_.Binding 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.Binding')[TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.Binding.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.Binding\.TInteger')[&gt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_.Binding 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.Binding')  
This binding, for chaining additional registrations\.


</details>

<a name='Cubusky.Stats.Rpg.Level_TInteger_.Broadcaster'></a>

## 🔝 Level\<TInteger\>\.Broadcaster Class

Broadcasts operations performed on this stat\.

```csharp
public class Level<TInteger>.Broadcaster : Cubusky.Stats.ClampedStat<TInteger>.Broadcaster
    where TInteger : System.Numerics.IBinaryInteger<TInteger>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Level_TInteger_.Broadcaster.TInteger'></a>

`TInteger`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → <em>Cubusky.Stats.Stat.Broadcaster&lt;</em>[TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.Broadcaster.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.Broadcaster\.TInteger')<em>&gt;</em> → <em>Cubusky.Stats.ClampedStat.Broadcaster&lt;</em>[TInteger](README.md#Cubusky.Stats.Rpg.Level_TInteger_.Broadcaster.TInteger 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.Broadcaster\.TInteger')<em>&gt;</em> → Broadcaster

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Level_TInteger_.Broadcaster.Broadcaster(Chickensoft.Sync.SyncSubject)'></a>

## 🔝 Broadcaster\(SyncSubject\) Constructor

Initializes a broadcaster for a synchronization subject\.

```csharp
protected internal Broadcaster(Chickensoft.Sync.SyncSubject subject);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Level_TInteger_.Broadcaster.Broadcaster(Chickensoft.Sync.SyncSubject).subject'></a>

`subject` <em>Chickensoft.Sync.SyncSubject</em>

The subject that sends broadcasts\.

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Level_TInteger_.Broadcaster.Broadcast_TOperation_(TOperation)'></a>

## 🔝 Level\<TInteger\>\.Broadcaster\.Broadcast\<TOperation\>\(TOperation\) Method

Broadcasts an operation to bindings listening to this stat\.

```csharp
public void Broadcast<TOperation>(in TOperation operation)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Level<TInteger>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.Level_TInteger_.Broadcaster.Broadcast_TOperation_(TOperation).TOperation'></a>

`TOperation`

An operation targeting this stat type\.
#### Parameters

<a name='Cubusky.Stats.Rpg.Level_TInteger_.Broadcaster.Broadcast_TOperation_(TOperation).operation'></a>

`operation` [TOperation](README.md#Cubusky.Stats.Rpg.Level_TInteger_.Broadcaster.Broadcast_TOperation_(TOperation).TOperation 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.Broadcaster\.Broadcast\<TOperation\>\(TOperation\)\.TOperation')

The operation to broadcast\.


</details>

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_'></a>

## 🌀 ManaPoints\<TNumber\> Class

An observable stat clamped to a min and a max that can perform operations\.

```csharp
public class ManaPoints<TNumber> : Cubusky.Stats.ClampedStat<TNumber>, Chickensoft.Sync.IPerform<Cubusky.Stats.Rpg.ManaPoints<TNumber>.SyncIsDepletedOp>, Cubusky.Stats.Rpg.IManaPoints<TNumber>, Cubusky.Stats.IClampedStat<TNumber>, Cubusky.Stats.IStat<TNumber>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Stat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Stat<TNumber>.Binding>, System.IDisposable, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.ClampedStat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.ClampedStat<TNumber>.Binding>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Rpg.ManaPoints<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Rpg.ManaPoints<TNumber>.Binding>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber'></a>

`TNumber`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → <em>Cubusky.Stats.Stat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')<em>&gt;</em> → <em>Cubusky.Stats.ClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')<em>&gt;</em> → ManaPoints\<TNumber\>

Implements <em>Chickensoft.Sync.IPerform&lt;Cubusky.Stats.Rpg.ManaPoints.SyncIsDepletedOp&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, [Cubusky\.Stats\.Rpg\.IManaPoints&lt;](README.md#Cubusky.Stats.Rpg.IManaPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.IManaPoints\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.IManaPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.IManaPoints\<TNumber\>'), <em>Cubusky.Stats.IClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.Stats.IStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.Stat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.Stat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable'), <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.ClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.ClampedStat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;</em>[Cubusky\.Stats\.Rpg\.ManaPoints&lt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>')<em>&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;</em>[Cubusky\.Stats\.Rpg\.ManaPoints\.Binding&lt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Binding')<em>&gt;</em>

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.ManaPoints(TNumber,System.Collections.Generic.Comparer_TNumber_)'></a>

## 🌀 ManaPoints\(TNumber, Comparer\<TNumber\>\) Constructor

An observable mana\-points stat clamped to a min and max that can perform operations\.

```csharp
public ManaPoints(TNumber value, System.Collections.Generic.Comparer<TNumber>? comparer=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.ManaPoints(TNumber,System.Collections.Generic.Comparer_TNumber_).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.ManaPoints(TNumber,System.Collections.Generic.Comparer_TNumber_).comparer'></a>

`comparer` [System\.Collections\.Generic\.Comparer&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')

The comparer used for ordering; defaults to [System\.Collections\.Generic\.Comparer&lt;&gt;\.Default](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1.default 'System\.Collections\.Generic\.Comparer\`1\.Default')\.

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.ManaPoints(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_)'></a>

## 🌀 ManaPoints\(TNumber, TNumber, Comparer\<TNumber\>\) Constructor

An observable mana\-points stat clamped to a min and max that can perform operations\.

```csharp
public ManaPoints(TNumber value, TNumber max, System.Collections.Generic.Comparer<TNumber>? comparer=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.ManaPoints(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.ManaPoints(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).max'></a>

`max` [TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')

The inclusive maximum value\.

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.ManaPoints(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).comparer'></a>

`comparer` [System\.Collections\.Generic\.Comparer&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')

The comparer used for ordering; defaults to [System\.Collections\.Generic\.Comparer&lt;&gt;\.Default](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1.default 'System\.Collections\.Generic\.Comparer\`1\.Default')\.

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.ManaPoints(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_)'></a>

## 🌀 ManaPoints\(TNumber, TNumber, TNumber, Comparer\<TNumber\>\) Constructor

An observable mana\-points stat clamped to a min and max that can perform operations\.

```csharp
public ManaPoints(TNumber value, TNumber min, TNumber max, System.Collections.Generic.Comparer<TNumber>? comparer=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.ManaPoints(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.ManaPoints(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).min'></a>

`min` [TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')

The inclusive minimum value\.

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.ManaPoints(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).max'></a>

`max` [TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')

The inclusive maximum value\.

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.ManaPoints(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).comparer'></a>

`comparer` [System\.Collections\.Generic\.Comparer&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')

The comparer used for ordering; defaults to [System\.Collections\.Generic\.Comparer&lt;&gt;\.Default](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1.default 'System\.Collections\.Generic\.Comparer\`1\.Default')\.

</details>


<details>
<summary>Properties</summary>


<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.IsDepleted'></a>

## 🌀 ManaPoints\<TNumber\>\.IsDepleted Property

Gets whether the mana\-points value is zero or negative\.

```csharp
public bool IsDepleted { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Bind()'></a>

## 🌀 ManaPoints\<TNumber\>\.Bind\(\) Method

```csharp
public Cubusky.Stats.Rpg.ManaPoints<TNumber>.Binding Bind();
```

Implements [Bind\(\)](README.md#Cubusky.Stats.Rpg.IManaPoints_TNumber_.Bind() 'Cubusky\.Stats\.Rpg\.IManaPoints\<TNumber\>\.Bind\(\)'), <em>Bind()</em>, <em>Bind()</em>

#### Returns
[Cubusky\.Stats\.Rpg\.ManaPoints\.Binding&lt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Binding')

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Perform(Cubusky.Stats.Stat_TNumber_.SetValueOp)'></a>

## 🌀 ManaPoints\<TNumber\>\.Perform\(SetValueOp\) Method

Sets and broadcasts the value\.

```csharp
protected override void Perform(in Cubusky.Stats.Stat<TNumber>.SetValueOp op);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Perform(Cubusky.Stats.Stat_TNumber_.SetValueOp).op'></a>

`op` <em>Cubusky.Stats.Stat.SetValueOp&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')<em>&gt;</em>

</details>


<details>
<summary>Operators</summary>


<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.op_ImplicitCubusky.Stats.Rpg.ManaPoints_TNumber_(TNumber)'></a>

## 🌀 ManaPoints\<TNumber\>\.implicit operator ManaPoints\<TNumber\>\(TNumber\) Operator

An observable mana\-points stat clamped to a min and max that can perform operations\.

```csharp
public static Cubusky.Stats.Rpg.ManaPoints<TNumber> implicit operator Cubusky.Stats.Rpg.ManaPoints<TNumber>(TNumber value);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.op_ImplicitCubusky.Stats.Rpg.ManaPoints_TNumber_(TNumber).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

#### Returns
[Cubusky\.Stats\.Rpg\.ManaPoints&lt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>')

</details>


<details>
<summary>Explicit Interface Implementations</summary>


<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Chickensoft.Sync.IPerform_Cubusky.Stats.Rpg.ManaPoints_TNumber_.SyncIsDepletedOp_.Perform(Cubusky.Stats.Rpg.ManaPoints_TNumber_.SyncIsDepletedOp)'></a>

## 🌀 Chickensoft\.Sync\.IPerform\<Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.SyncIsDepletedOp\>\.Perform\(SyncIsDepletedOp\) Method

```csharp
void Chickensoft.Sync.IPerform<Cubusky.Stats.Rpg.ManaPoints<TNumber>.SyncIsDepletedOp>.Perform(in Cubusky.Stats.Rpg.ManaPoints<TNumber>.SyncIsDepletedOp op);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Chickensoft.Sync.IPerform_Cubusky.Stats.Rpg.ManaPoints_TNumber_.SyncIsDepletedOp_.Perform(Cubusky.Stats.Rpg.ManaPoints_TNumber_.SyncIsDepletedOp).op'></a>

`op` <em>Cubusky.Stats.Rpg.ManaPoints.SyncIsDepletedOp&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.TNumber')<em>&gt;</em>

Implements <em>Perform(SyncIsDepletedOp)</em>

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.ManaPoints_TNumber__.Perform_TOperation_(TOperation)'></a>

## 🌀 Cubusky\.BuildingBlocks\.IOperator\<Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\>\.Perform\<TOperation\>\(TOperation\) Method

```csharp
void Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Rpg.ManaPoints<TNumber>>.Perform<TOperation>(in TOperation operation)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.ManaPoints<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.ManaPoints_TNumber__.Perform_TOperation_(TOperation).TOperation'></a>

`TOperation`
#### Parameters

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.ManaPoints_TNumber__.Perform_TOperation_(TOperation).operation'></a>

`operation` [TOperation](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.ManaPoints_TNumber__.Perform_TOperation_(TOperation).TOperation 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Cubusky\.BuildingBlocks\.IOperator\<Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\>\.Perform\<TOperation\>\(TOperation\)\.TOperation')

Implements <em>Perform&lt;TOperation&gt;(TOperation)</em>


</details>

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding'></a>

## 🌀 ManaPoints\<TNumber\>\.Binding Class

Registers callbacks for stat changes and operations\.

```csharp
public class ManaPoints<TNumber>.Binding : Cubusky.Stats.ClampedStat<TNumber>.Binding
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding.TNumber'></a>

`TNumber`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → <em>Chickensoft.Sync.SyncBinding</em> → <em>Cubusky.Stats.Stat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Binding\.TNumber')<em>&gt;</em> → <em>Cubusky.Stats.ClampedStat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Binding\.TNumber')<em>&gt;</em> → Binding

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding.Binding(Chickensoft.Sync.ISyncSubject)'></a>

## 🌀 Binding\(ISyncSubject\) Constructor

Initializes a binding for a synchronization subject\.

```csharp
protected internal Binding(Chickensoft.Sync.ISyncSubject subject);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding.Binding(Chickensoft.Sync.ISyncSubject).subject'></a>

`subject` <em>Chickensoft.Sync.ISyncSubject</em>

The subject to observe\.

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_)'></a>

## 🌀 ManaPoints\<TNumber\>\.Binding\.On\<TOperation\>\(Callback\<TOperation\>, Condition\<TOperation\>\) Method

Registers a callback for operations targeting this stat\.

```csharp
public Cubusky.Stats.Rpg.ManaPoints<TNumber>.Binding On<TOperation>(Chickensoft.Sync.Callback<TOperation> callback, Chickensoft.Sync.Condition<TOperation>? condition=null)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.ManaPoints<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).TOperation'></a>

`TOperation`

The operation type to observe\.
#### Parameters

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).callback'></a>

`callback` <em>Chickensoft.Sync.Callback&lt;</em>[TOperation](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).TOperation 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Binding\.On\<TOperation\>\(Chickensoft\.Sync\.Callback\<TOperation\>, Chickensoft\.Sync\.Condition\<TOperation\>\)\.TOperation')<em>&gt;</em>

The callback invoked when a matching operation is broadcast\.

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).condition'></a>

`condition` <em>Chickensoft.Sync.Condition&lt;</em>[TOperation](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).TOperation 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Binding\.On\<TOperation\>\(Chickensoft\.Sync\.Callback\<TOperation\>, Chickensoft\.Sync\.Condition\<TOperation\>\)\.TOperation')<em>&gt;</em>

An optional predicate that determines whether the callback runs\.

#### Returns
[Cubusky\.Stats\.Rpg\.ManaPoints\.Binding&lt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Binding\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Binding')  
This binding, for chaining additional registrations\.

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding.OnIsDepleted(System.Action_TNumber_,System.Func_TNumber,bool_)'></a>

## 🌀 ManaPoints\<TNumber\>\.Binding\.OnIsDepleted\(Action\<TNumber\>, Func\<TNumber,bool\>\) Method

Invokes a callback immediately with the is depleted state and again when the depleted state changes\.

```csharp
public Cubusky.Stats.Rpg.ManaPoints<TNumber>.Binding OnIsDepleted(System.Action<TNumber> callback, System.Func<TNumber,bool>? condition=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding.OnIsDepleted(System.Action_TNumber_,System.Func_TNumber,bool_).callback'></a>

`callback` [System\.Action&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Binding\.TNumber')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')

The callback receiving the current value\.

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding.OnIsDepleted(System.Action_TNumber_,System.Func_TNumber,bool_).condition'></a>

`condition` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Binding\.TNumber')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

An optional predicate that must return [true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') for the callback to run\.

#### Returns
[Cubusky\.Stats\.Rpg\.ManaPoints\.Binding&lt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Binding\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Binding')  
This binding, for chaining additional registrations\.


</details>

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Broadcaster'></a>

## 🌀 ManaPoints\<TNumber\>\.Broadcaster Class

Broadcasts operations performed on this stat\.

```csharp
public class ManaPoints<TNumber>.Broadcaster : Cubusky.Stats.ClampedStat<TNumber>.Broadcaster
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Broadcaster.TNumber'></a>

`TNumber`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → <em>Cubusky.Stats.Stat.Broadcaster&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Broadcaster.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Broadcaster\.TNumber')<em>&gt;</em> → <em>Cubusky.Stats.ClampedStat.Broadcaster&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Broadcaster.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Broadcaster\.TNumber')<em>&gt;</em> → Broadcaster

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Broadcaster.Broadcaster(Chickensoft.Sync.SyncSubject)'></a>

## 🌀 Broadcaster\(SyncSubject\) Constructor

Initializes a broadcaster for a synchronization subject\.

```csharp
protected internal Broadcaster(Chickensoft.Sync.SyncSubject subject);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Broadcaster.Broadcaster(Chickensoft.Sync.SyncSubject).subject'></a>

`subject` <em>Chickensoft.Sync.SyncSubject</em>

The subject that sends broadcasts\.

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation)'></a>

## 🌀 ManaPoints\<TNumber\>\.Broadcaster\.Broadcast\<TOperation\>\(TOperation\) Method

Broadcasts an operation to bindings listening to this stat\.

```csharp
public void Broadcast<TOperation>(in TOperation operation)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.ManaPoints<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation).TOperation'></a>

`TOperation`

An operation targeting this stat type\.
#### Parameters

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation).operation'></a>

`operation` [TOperation](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation).TOperation 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Broadcaster\.Broadcast\<TOperation\>\(TOperation\)\.TOperation')

The operation to broadcast\.


</details>

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_'></a>

## ⚡ Stamina\<TNumber\> Class

An observable stat clamped to a min and a max that can perform operations\.

```csharp
public class Stamina<TNumber> : Cubusky.Stats.ClampedStat<TNumber>, Chickensoft.Sync.IPerform<Cubusky.Stats.Rpg.Stamina<TNumber>.SyncIsExhaustedOp>, Cubusky.Stats.Rpg.IStamina<TNumber>, Cubusky.Stats.IClampedStat<TNumber>, Cubusky.Stats.IStat<TNumber>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Stat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Stat<TNumber>.Binding>, System.IDisposable, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.ClampedStat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.ClampedStat<TNumber>.Binding>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Rpg.Stamina<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Rpg.Stamina<TNumber>.Binding>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber'></a>

`TNumber`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → <em>Cubusky.Stats.Stat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')<em>&gt;</em> → <em>Cubusky.Stats.ClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')<em>&gt;</em> → Stamina\<TNumber\>

Implements <em>Chickensoft.Sync.IPerform&lt;Cubusky.Stats.Rpg.Stamina.SyncIsExhaustedOp&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, [Cubusky\.Stats\.Rpg\.IStamina&lt;](README.md#Cubusky.Stats.Rpg.IStamina_TNumber_ 'Cubusky\.Stats\.Rpg\.IStamina\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.IStamina_TNumber_ 'Cubusky\.Stats\.Rpg\.IStamina\<TNumber\>'), <em>Cubusky.Stats.IClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.Stats.IStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.Stat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.Stat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable'), <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.ClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.ClampedStat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;</em>[Cubusky\.Stats\.Rpg\.Stamina&lt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_ 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_ 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>')<em>&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;</em>[Cubusky\.Stats\.Rpg\.Stamina\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Binding')<em>&gt;</em>

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Stamina(TNumber,System.Collections.Generic.Comparer_TNumber_)'></a>

## ⚡ Stamina\(TNumber, Comparer\<TNumber\>\) Constructor

An observable stamina stat clamped to a min and max that can perform operations\.

```csharp
public Stamina(TNumber value, System.Collections.Generic.Comparer<TNumber>? comparer=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Stamina(TNumber,System.Collections.Generic.Comparer_TNumber_).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Stamina(TNumber,System.Collections.Generic.Comparer_TNumber_).comparer'></a>

`comparer` [System\.Collections\.Generic\.Comparer&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')

The comparer used for ordering; defaults to [System\.Collections\.Generic\.Comparer&lt;&gt;\.Default](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1.default 'System\.Collections\.Generic\.Comparer\`1\.Default')\.

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Stamina(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_)'></a>

## ⚡ Stamina\(TNumber, TNumber, Comparer\<TNumber\>\) Constructor

An observable stamina stat clamped to a min and max that can perform operations\.

```csharp
public Stamina(TNumber value, TNumber max, System.Collections.Generic.Comparer<TNumber>? comparer=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Stamina(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Stamina(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).max'></a>

`max` [TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')

The inclusive maximum value\.

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Stamina(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).comparer'></a>

`comparer` [System\.Collections\.Generic\.Comparer&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')

The comparer used for ordering; defaults to [System\.Collections\.Generic\.Comparer&lt;&gt;\.Default](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1.default 'System\.Collections\.Generic\.Comparer\`1\.Default')\.

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Stamina(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_)'></a>

## ⚡ Stamina\(TNumber, TNumber, TNumber, Comparer\<TNumber\>\) Constructor

An observable stamina stat clamped to a min and max that can perform operations\.

```csharp
public Stamina(TNumber value, TNumber min, TNumber max, System.Collections.Generic.Comparer<TNumber>? comparer=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Stamina(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Stamina(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).min'></a>

`min` [TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')

The inclusive minimum value\.

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Stamina(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).max'></a>

`max` [TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')

The inclusive maximum value\.

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Stamina(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).comparer'></a>

`comparer` [System\.Collections\.Generic\.Comparer&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')

The comparer used for ordering; defaults to [System\.Collections\.Generic\.Comparer&lt;&gt;\.Default](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1.default 'System\.Collections\.Generic\.Comparer\`1\.Default')\.

</details>


<details>
<summary>Properties</summary>


<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.IsExhausted'></a>

## ⚡ Stamina\<TNumber\>\.IsExhausted Property

Gets whether the stamina value is zero or negative\.

```csharp
public bool IsExhausted { get; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Bind()'></a>

## ⚡ Stamina\<TNumber\>\.Bind\(\) Method

```csharp
public Cubusky.Stats.Rpg.Stamina<TNumber>.Binding Bind();
```

Implements [Bind\(\)](README.md#Cubusky.Stats.Rpg.IStamina_TNumber_.Bind() 'Cubusky\.Stats\.Rpg\.IStamina\<TNumber\>\.Bind\(\)'), <em>Bind()</em>, <em>Bind()</em>

#### Returns
[Cubusky\.Stats\.Rpg\.Stamina\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Binding')

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Perform(Cubusky.Stats.Stat_TNumber_.SetValueOp)'></a>

## ⚡ Stamina\<TNumber\>\.Perform\(SetValueOp\) Method

Sets and broadcasts the value\.

```csharp
protected override void Perform(in Cubusky.Stats.Stat<TNumber>.SetValueOp op);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Perform(Cubusky.Stats.Stat_TNumber_.SetValueOp).op'></a>

`op` <em>Cubusky.Stats.Stat.SetValueOp&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')<em>&gt;</em>

</details>


<details>
<summary>Operators</summary>


<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.op_ImplicitCubusky.Stats.Rpg.Stamina_TNumber_(TNumber)'></a>

## ⚡ Stamina\<TNumber\>\.implicit operator Stamina\<TNumber\>\(TNumber\) Operator

An observable stamina stat clamped to a min and max that can perform operations\.

```csharp
public static Cubusky.Stats.Rpg.Stamina<TNumber> implicit operator Cubusky.Stats.Rpg.Stamina<TNumber>(TNumber value);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.op_ImplicitCubusky.Stats.Rpg.Stamina_TNumber_(TNumber).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

#### Returns
[Cubusky\.Stats\.Rpg\.Stamina&lt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_ 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_ 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>')

</details>


<details>
<summary>Explicit Interface Implementations</summary>


<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Chickensoft.Sync.IPerform_Cubusky.Stats.Rpg.Stamina_TNumber_.SyncIsExhaustedOp_.Perform(Cubusky.Stats.Rpg.Stamina_TNumber_.SyncIsExhaustedOp)'></a>

## ⚡ Chickensoft\.Sync\.IPerform\<Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.SyncIsExhaustedOp\>\.Perform\(SyncIsExhaustedOp\) Method

```csharp
void Chickensoft.Sync.IPerform<Cubusky.Stats.Rpg.Stamina<TNumber>.SyncIsExhaustedOp>.Perform(in Cubusky.Stats.Rpg.Stamina<TNumber>.SyncIsExhaustedOp op);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Chickensoft.Sync.IPerform_Cubusky.Stats.Rpg.Stamina_TNumber_.SyncIsExhaustedOp_.Perform(Cubusky.Stats.Rpg.Stamina_TNumber_.SyncIsExhaustedOp).op'></a>

`op` <em>Cubusky.Stats.Rpg.Stamina.SyncIsExhaustedOp&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.TNumber')<em>&gt;</em>

Implements <em>Perform(SyncIsExhaustedOp)</em>

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.Stamina_TNumber__.Perform_TOperation_(TOperation)'></a>

## ⚡ Cubusky\.BuildingBlocks\.IOperator\<Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\>\.Perform\<TOperation\>\(TOperation\) Method

```csharp
void Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Rpg.Stamina<TNumber>>.Perform<TOperation>(in TOperation operation)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Stamina<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.Stamina_TNumber__.Perform_TOperation_(TOperation).TOperation'></a>

`TOperation`
#### Parameters

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.Stamina_TNumber__.Perform_TOperation_(TOperation).operation'></a>

`operation` [TOperation](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.Stamina_TNumber__.Perform_TOperation_(TOperation).TOperation 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Cubusky\.BuildingBlocks\.IOperator\<Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\>\.Perform\<TOperation\>\(TOperation\)\.TOperation')

Implements <em>Perform&lt;TOperation&gt;(TOperation)</em>


</details>

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Binding'></a>

## ⚡ Stamina\<TNumber\>\.Binding Class

Registers callbacks for stat changes and operations\.

```csharp
public class Stamina<TNumber>.Binding : Cubusky.Stats.ClampedStat<TNumber>.Binding
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Binding.TNumber'></a>

`TNumber`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → <em>Chickensoft.Sync.SyncBinding</em> → <em>Cubusky.Stats.Stat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Binding\.TNumber')<em>&gt;</em> → <em>Cubusky.Stats.ClampedStat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Binding\.TNumber')<em>&gt;</em> → Binding

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Binding.Binding(Chickensoft.Sync.ISyncSubject)'></a>

## ⚡ Binding\(ISyncSubject\) Constructor

Initializes a binding for a synchronization subject\.

```csharp
protected internal Binding(Chickensoft.Sync.ISyncSubject subject);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Binding.Binding(Chickensoft.Sync.ISyncSubject).subject'></a>

`subject` <em>Chickensoft.Sync.ISyncSubject</em>

The subject to observe\.

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_)'></a>

## ⚡ Stamina\<TNumber\>\.Binding\.On\<TOperation\>\(Callback\<TOperation\>, Condition\<TOperation\>\) Method

Registers a callback for operations targeting this stat\.

```csharp
public Cubusky.Stats.Rpg.Stamina<TNumber>.Binding On<TOperation>(Chickensoft.Sync.Callback<TOperation> callback, Chickensoft.Sync.Condition<TOperation>? condition=null)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Stamina<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).TOperation'></a>

`TOperation`

The operation type to observe\.
#### Parameters

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).callback'></a>

`callback` <em>Chickensoft.Sync.Callback&lt;</em>[TOperation](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).TOperation 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Binding\.On\<TOperation\>\(Chickensoft\.Sync\.Callback\<TOperation\>, Chickensoft\.Sync\.Condition\<TOperation\>\)\.TOperation')<em>&gt;</em>

The callback invoked when a matching operation is broadcast\.

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).condition'></a>

`condition` <em>Chickensoft.Sync.Condition&lt;</em>[TOperation](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).TOperation 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Binding\.On\<TOperation\>\(Chickensoft\.Sync\.Callback\<TOperation\>, Chickensoft\.Sync\.Condition\<TOperation\>\)\.TOperation')<em>&gt;</em>

An optional predicate that determines whether the callback runs\.

#### Returns
[Cubusky\.Stats\.Rpg\.Stamina\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Binding\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Binding')  
This binding, for chaining additional registrations\.

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Binding.OnIsExhausted(System.Action_TNumber_,System.Func_TNumber,bool_)'></a>

## ⚡ Stamina\<TNumber\>\.Binding\.OnIsExhausted\(Action\<TNumber\>, Func\<TNumber,bool\>\) Method

Invokes a callback immediately with the is exhausted state and again when the exhausted state changes\.

```csharp
public Cubusky.Stats.Rpg.Stamina<TNumber>.Binding OnIsExhausted(System.Action<TNumber> callback, System.Func<TNumber,bool>? condition=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Binding.OnIsExhausted(System.Action_TNumber_,System.Func_TNumber,bool_).callback'></a>

`callback` [System\.Action&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Binding\.TNumber')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.action-1 'System\.Action\`1')

The callback receiving the current value\.

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Binding.OnIsExhausted(System.Action_TNumber_,System.Func_TNumber,bool_).condition'></a>

`condition` [System\.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Binding\.TNumber')[,](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-2 'System\.Func\`2')

An optional predicate that must return [true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs\.microsoft\.com/en\-us/dotnet/csharp/language\-reference/builtin\-types/bool') for the callback to run\.

#### Returns
[Cubusky\.Stats\.Rpg\.Stamina\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Binding\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Binding')  
This binding, for chaining additional registrations\.


</details>

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Broadcaster'></a>

## ⚡ Stamina\<TNumber\>\.Broadcaster Class

Broadcasts operations performed on this stat\.

```csharp
public class Stamina<TNumber>.Broadcaster : Cubusky.Stats.ClampedStat<TNumber>.Broadcaster
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Broadcaster.TNumber'></a>

`TNumber`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → <em>Cubusky.Stats.Stat.Broadcaster&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Broadcaster.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Broadcaster\.TNumber')<em>&gt;</em> → <em>Cubusky.Stats.ClampedStat.Broadcaster&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Broadcaster.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Broadcaster\.TNumber')<em>&gt;</em> → Broadcaster

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Broadcaster.Broadcaster(Chickensoft.Sync.SyncSubject)'></a>

## ⚡ Broadcaster\(SyncSubject\) Constructor

Initializes a broadcaster for a synchronization subject\.

```csharp
protected internal Broadcaster(Chickensoft.Sync.SyncSubject subject);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Broadcaster.Broadcaster(Chickensoft.Sync.SyncSubject).subject'></a>

`subject` <em>Chickensoft.Sync.SyncSubject</em>

The subject that sends broadcasts\.

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation)'></a>

## ⚡ Stamina\<TNumber\>\.Broadcaster\.Broadcast\<TOperation\>\(TOperation\) Method

Broadcasts an operation to bindings listening to this stat\.

```csharp
public void Broadcast<TOperation>(in TOperation operation)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Stamina<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation).TOperation'></a>

`TOperation`

An operation targeting this stat type\.
#### Parameters

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation).operation'></a>

`operation` [TOperation](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation).TOperation 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Broadcaster\.Broadcast\<TOperation\>\(TOperation\)\.TOperation')

The operation to broadcast\.


</details>

<a name='Cubusky.Stats.Rpg.Weight_TNumber_'></a>

## 🪨 Weight\<TNumber\> Class

An observable stat clamped to a min and a max that can perform operations\.

```csharp
public class Weight<TNumber> : Cubusky.Stats.ClampedStat<TNumber>, Cubusky.Stats.Rpg.IWeight<TNumber>, Cubusky.Stats.IClampedStat<TNumber>, Cubusky.Stats.IStat<TNumber>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Stat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Stat<TNumber>.Binding>, System.IDisposable, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.ClampedStat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.ClampedStat<TNumber>.Binding>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Rpg.Weight<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Rpg.Weight<TNumber>.Binding>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.TNumber'></a>

`TNumber`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → <em>Cubusky.Stats.Stat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.TNumber')<em>&gt;</em> → <em>Cubusky.Stats.ClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.TNumber')<em>&gt;</em> → Weight\<TNumber\>

Implements [Cubusky\.Stats\.Rpg\.IWeight&lt;](README.md#Cubusky.Stats.Rpg.IWeight_TNumber_ 'Cubusky\.Stats\.Rpg\.IWeight\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.IWeight_TNumber_ 'Cubusky\.Stats\.Rpg\.IWeight\<TNumber\>'), <em>Cubusky.Stats.IClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.Stats.IStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.Stat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.Stat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable'), <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.ClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.ClampedStat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;</em>[Cubusky\.Stats\.Rpg\.Weight&lt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_ 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_ 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>')<em>&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;</em>[Cubusky\.Stats\.Rpg\.Weight\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.Binding')<em>&gt;</em>

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Weight(TNumber,System.Collections.Generic.Comparer_TNumber_)'></a>

## 🪨 Weight\(TNumber, Comparer\<TNumber\>\) Constructor

An observable weight stat clamped to a min and max that can perform operations\.

```csharp
public Weight(TNumber value, System.Collections.Generic.Comparer<TNumber>? comparer=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Weight(TNumber,System.Collections.Generic.Comparer_TNumber_).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Weight(TNumber,System.Collections.Generic.Comparer_TNumber_).comparer'></a>

`comparer` [System\.Collections\.Generic\.Comparer&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')[TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.TNumber')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')

The comparer used for ordering; defaults to [System\.Collections\.Generic\.Comparer&lt;&gt;\.Default](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1.default 'System\.Collections\.Generic\.Comparer\`1\.Default')\.

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Weight(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_)'></a>

## 🪨 Weight\(TNumber, TNumber, Comparer\<TNumber\>\) Constructor

An observable weight stat clamped to a min and max that can perform operations\.

```csharp
public Weight(TNumber value, TNumber max, System.Collections.Generic.Comparer<TNumber>? comparer=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Weight(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Weight(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).max'></a>

`max` [TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.TNumber')

The inclusive maximum value\.

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Weight(TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).comparer'></a>

`comparer` [System\.Collections\.Generic\.Comparer&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')[TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.TNumber')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')

The comparer used for ordering; defaults to [System\.Collections\.Generic\.Comparer&lt;&gt;\.Default](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1.default 'System\.Collections\.Generic\.Comparer\`1\.Default')\.

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Weight(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_)'></a>

## 🪨 Weight\(TNumber, TNumber, TNumber, Comparer\<TNumber\>\) Constructor

An observable weight stat clamped to a min and max that can perform operations\.

```csharp
public Weight(TNumber value, TNumber min, TNumber max, System.Collections.Generic.Comparer<TNumber>? comparer=null);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Weight(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Weight(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).min'></a>

`min` [TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.TNumber')

The inclusive minimum value\.

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Weight(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).max'></a>

`max` [TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.TNumber')

The inclusive maximum value\.

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Weight(TNumber,TNumber,TNumber,System.Collections.Generic.Comparer_TNumber_).comparer'></a>

`comparer` [System\.Collections\.Generic\.Comparer&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')[TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.TNumber')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1 'System\.Collections\.Generic\.Comparer\`1')

The comparer used for ordering; defaults to [System\.Collections\.Generic\.Comparer&lt;&gt;\.Default](https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.comparer-1.default 'System\.Collections\.Generic\.Comparer\`1\.Default')\.

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Bind()'></a>

## 🪨 Weight\<TNumber\>\.Bind\(\) Method

```csharp
public Cubusky.Stats.Rpg.Weight<TNumber>.Binding Bind();
```

Implements [Bind\(\)](README.md#Cubusky.Stats.Rpg.IWeight_TNumber_.Bind() 'Cubusky\.Stats\.Rpg\.IWeight\<TNumber\>\.Bind\(\)'), <em>Bind()</em>, <em>Bind()</em>

#### Returns
[Cubusky\.Stats\.Rpg\.Weight\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.Binding')

</details>


<details>
<summary>Operators</summary>


<a name='Cubusky.Stats.Rpg.Weight_TNumber_.op_ImplicitCubusky.Stats.Rpg.Weight_TNumber_(TNumber)'></a>

## 🪨 Weight\<TNumber\>\.implicit operator Weight\<TNumber\>\(TNumber\) Operator

An observable weight stat clamped to a min and max that can perform operations\.

```csharp
public static Cubusky.Stats.Rpg.Weight<TNumber> implicit operator Cubusky.Stats.Rpg.Weight<TNumber>(TNumber value);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.op_ImplicitCubusky.Stats.Rpg.Weight_TNumber_(TNumber).value'></a>

`value` [TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.TNumber')

The initial value, which must be within the bounds\.

#### Returns
[Cubusky\.Stats\.Rpg\.Weight&lt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_ 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_ 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>')

</details>


<details>
<summary>Explicit Interface Implementations</summary>


<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.Weight_TNumber__.Perform_TOperation_(TOperation)'></a>

## 🪨 Cubusky\.BuildingBlocks\.IOperator\<Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\>\.Perform\<TOperation\>\(TOperation\) Method

```csharp
void Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Rpg.Weight<TNumber>>.Perform<TOperation>(in TOperation operation)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Weight<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.Weight_TNumber__.Perform_TOperation_(TOperation).TOperation'></a>

`TOperation`
#### Parameters

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.Weight_TNumber__.Perform_TOperation_(TOperation).operation'></a>

`operation` [TOperation](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.Cubusky.BuildingBlocks.IOperator_Cubusky.Stats.Rpg.Weight_TNumber__.Perform_TOperation_(TOperation).TOperation 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.Cubusky\.BuildingBlocks\.IOperator\<Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\>\.Perform\<TOperation\>\(TOperation\)\.TOperation')

Implements <em>Perform&lt;TOperation&gt;(TOperation)</em>


</details>

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Binding'></a>

## 🪨 Weight\<TNumber\>\.Binding Class

Registers callbacks for stat changes and operations\.

```csharp
public class Weight<TNumber>.Binding : Cubusky.Stats.ClampedStat<TNumber>.Binding
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Binding.TNumber'></a>

`TNumber`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → <em>Chickensoft.Sync.SyncBinding</em> → <em>Cubusky.Stats.Stat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.Binding\.TNumber')<em>&gt;</em> → <em>Cubusky.Stats.ClampedStat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.Binding\.TNumber')<em>&gt;</em> → Binding

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Binding.Binding(Chickensoft.Sync.ISyncSubject)'></a>

## 🪨 Binding\(ISyncSubject\) Constructor

Initializes a binding for a synchronization subject\.

```csharp
protected internal Binding(Chickensoft.Sync.ISyncSubject subject);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Binding.Binding(Chickensoft.Sync.ISyncSubject).subject'></a>

`subject` <em>Chickensoft.Sync.ISyncSubject</em>

The subject to observe\.

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_)'></a>

## 🪨 Weight\<TNumber\>\.Binding\.On\<TOperation\>\(Callback\<TOperation\>, Condition\<TOperation\>\) Method

Registers a callback for operations targeting this stat\.

```csharp
public Cubusky.Stats.Rpg.Weight<TNumber>.Binding On<TOperation>(Chickensoft.Sync.Callback<TOperation> callback, Chickensoft.Sync.Condition<TOperation>? condition=null)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Weight<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).TOperation'></a>

`TOperation`

The operation type to observe\.
#### Parameters

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).callback'></a>

`callback` <em>Chickensoft.Sync.Callback&lt;</em>[TOperation](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).TOperation 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.Binding\.On\<TOperation\>\(Chickensoft\.Sync\.Callback\<TOperation\>, Chickensoft\.Sync\.Condition\<TOperation\>\)\.TOperation')<em>&gt;</em>

The callback invoked when a matching operation is broadcast\.

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).condition'></a>

`condition` <em>Chickensoft.Sync.Condition&lt;</em>[TOperation](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.Binding.On_TOperation_(Chickensoft.Sync.Callback_TOperation_,Chickensoft.Sync.Condition_TOperation_).TOperation 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.Binding\.On\<TOperation\>\(Chickensoft\.Sync\.Callback\<TOperation\>, Chickensoft\.Sync\.Condition\<TOperation\>\)\.TOperation')<em>&gt;</em>

An optional predicate that determines whether the callback runs\.

#### Returns
[Cubusky\.Stats\.Rpg\.Weight\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.Binding.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.Binding\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.Binding')  
This binding, for chaining additional registrations\.


</details>

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Broadcaster'></a>

## 🪨 Weight\<TNumber\>\.Broadcaster Class

Broadcasts operations performed on this stat\.

```csharp
public class Weight<TNumber>.Broadcaster : Cubusky.Stats.ClampedStat<TNumber>.Broadcaster
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Broadcaster.TNumber'></a>

`TNumber`

Inheritance [System\.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System\.Object') → <em>Cubusky.Stats.Stat.Broadcaster&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.Broadcaster.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.Broadcaster\.TNumber')<em>&gt;</em> → <em>Cubusky.Stats.ClampedStat.Broadcaster&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.Broadcaster.TNumber 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.Broadcaster\.TNumber')<em>&gt;</em> → Broadcaster

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Broadcaster.Broadcaster(Chickensoft.Sync.SyncSubject)'></a>

## 🪨 Broadcaster\(SyncSubject\) Constructor

Initializes a broadcaster for a synchronization subject\.

```csharp
protected internal Broadcaster(Chickensoft.Sync.SyncSubject subject);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Broadcaster.Broadcaster(Chickensoft.Sync.SyncSubject).subject'></a>

`subject` <em>Chickensoft.Sync.SyncSubject</em>

The subject that sends broadcasts\.

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation)'></a>

## 🪨 Weight\<TNumber\>\.Broadcaster\.Broadcast\<TOperation\>\(TOperation\) Method

Broadcasts an operation to bindings listening to this stat\.

```csharp
public void Broadcast<TOperation>(in TOperation operation)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Weight<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation).TOperation'></a>

`TOperation`

An operation targeting this stat type\.
#### Parameters

<a name='Cubusky.Stats.Rpg.Weight_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation).operation'></a>

`operation` [TOperation](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.Broadcaster.Broadcast_TOperation_(TOperation).TOperation 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.Broadcaster\.Broadcast\<TOperation\>\(TOperation\)\.TOperation')

The operation to broadcast\.

</details>

### Structs

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.IsDeadBroadcast'></a>

## ❤️ HitPoints\<TNumber\>\.IsDeadBroadcast Struct

Represents a notification that the hit\-points stat is zero or negative\.

```csharp
protected readonly record struct HitPoints<TNumber>.IsDeadBroadcast : System.IEquatable<Cubusky.Stats.Rpg.HitPoints<TNumber>.IsDeadBroadcast>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.IsDeadBroadcast.TNumber'></a>

`TNumber`

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[Cubusky\.Stats\.Rpg\.HitPoints\.IsDeadBroadcast&lt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.IsDeadBroadcast 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.IsDeadBroadcast')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.IsDeadBroadcast.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.IsDeadBroadcast\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.IsDeadBroadcast 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.IsDeadBroadcast')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.IsDeadBroadcast.IsDeadBroadcast(TNumber)'></a>

## ❤️ IsDeadBroadcast\(TNumber\) Constructor

Represents a notification that the hit\-points stat is zero or negative\.

```csharp
public IsDeadBroadcast(TNumber Value);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.IsDeadBroadcast.IsDeadBroadcast(TNumber).Value'></a>

`Value` [TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.IsDeadBroadcast.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.IsDeadBroadcast\.TNumber')

</details>


<details>
<summary>Properties</summary>


<a name='Cubusky.Stats.Rpg.HitPoints_TNumber_.IsDeadBroadcast.Value'></a>

## ❤️ HitPoints\<TNumber\>\.IsDeadBroadcast\.Value Property

```csharp
public TNumber Value { get; init; }
```

#### Property Value
[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.IsDeadBroadcast.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.IsDeadBroadcast\.TNumber')


</details>

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.IsDepletedBroadcast'></a>

## 🌀 ManaPoints\<TNumber\>\.IsDepletedBroadcast Struct

Represents a notification that the mana\-points stat is zero or negative\.

```csharp
protected readonly record struct ManaPoints<TNumber>.IsDepletedBroadcast : System.IEquatable<Cubusky.Stats.Rpg.ManaPoints<TNumber>.IsDepletedBroadcast>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.IsDepletedBroadcast.TNumber'></a>

`TNumber`

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[Cubusky\.Stats\.Rpg\.ManaPoints\.IsDepletedBroadcast&lt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.IsDepletedBroadcast 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.IsDepletedBroadcast')[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.IsDepletedBroadcast.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.IsDepletedBroadcast\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.IsDepletedBroadcast 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.IsDepletedBroadcast')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.IsDepletedBroadcast.IsDepletedBroadcast(TNumber)'></a>

## 🌀 IsDepletedBroadcast\(TNumber\) Constructor

Represents a notification that the mana\-points stat is zero or negative\.

```csharp
public IsDepletedBroadcast(TNumber Value);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.IsDepletedBroadcast.IsDepletedBroadcast(TNumber).Value'></a>

`Value` [TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.IsDepletedBroadcast.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.IsDepletedBroadcast\.TNumber')

</details>


<details>
<summary>Properties</summary>


<a name='Cubusky.Stats.Rpg.ManaPoints_TNumber_.IsDepletedBroadcast.Value'></a>

## 🌀 ManaPoints\<TNumber\>\.IsDepletedBroadcast\.Value Property

```csharp
public TNumber Value { get; init; }
```

#### Property Value
[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.IsDepletedBroadcast.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.IsDepletedBroadcast\.TNumber')


</details>

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.IsExhaustedBroadcast'></a>

## ⚡ Stamina\<TNumber\>\.IsExhaustedBroadcast Struct

Represents a notification that the stamina stat is zero or negative\.

```csharp
protected readonly record struct Stamina<TNumber>.IsExhaustedBroadcast : System.IEquatable<Cubusky.Stats.Rpg.Stamina<TNumber>.IsExhaustedBroadcast>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.IsExhaustedBroadcast.TNumber'></a>

`TNumber`

Implements [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[Cubusky\.Stats\.Rpg\.Stamina\.IsExhaustedBroadcast&lt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.IsExhaustedBroadcast 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.IsExhaustedBroadcast')[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.IsExhaustedBroadcast.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.IsExhaustedBroadcast\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.IsExhaustedBroadcast 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.IsExhaustedBroadcast')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.IsExhaustedBroadcast.IsExhaustedBroadcast(TNumber)'></a>

## ⚡ IsExhaustedBroadcast\(TNumber\) Constructor

Represents a notification that the stamina stat is zero or negative\.

```csharp
public IsExhaustedBroadcast(TNumber Value);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.IsExhaustedBroadcast.IsExhaustedBroadcast(TNumber).Value'></a>

`Value` [TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.IsExhaustedBroadcast.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.IsExhaustedBroadcast\.TNumber')

</details>


<details>
<summary>Properties</summary>


<a name='Cubusky.Stats.Rpg.Stamina_TNumber_.IsExhaustedBroadcast.Value'></a>

## ⚡ Stamina\<TNumber\>\.IsExhaustedBroadcast\.Value Property

```csharp
public TNumber Value { get; init; }
```

#### Property Value
[TNumber](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.IsExhaustedBroadcast.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.IsExhaustedBroadcast\.TNumber')

</details>

### Interfaces

<a name='Cubusky.Stats.Rpg.ICurrency_TNumber_'></a>

## 🪙 ICurrency\<TNumber\> Interface

An observable stat clamped to a min and a max that can perform operations\.

```csharp
public interface ICurrency<TNumber> : Cubusky.Stats.IClampedStat<TNumber>, Cubusky.Stats.IStat<TNumber>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Stat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Stat<TNumber>.Binding>, System.IDisposable, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.ClampedStat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.ClampedStat<TNumber>.Binding>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Rpg.Currency<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Rpg.Currency<TNumber>.Binding>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.ICurrency_TNumber_.TNumber'></a>

`TNumber`

Derived  
↳ [Currency&lt;TNumber&gt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_ 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>')

Implements <em>Cubusky.Stats.IClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ICurrency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ICurrency\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.Stats.IStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ICurrency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ICurrency\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.Stat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ICurrency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ICurrency\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.Stat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ICurrency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ICurrency\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable'), <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.ClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ICurrency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ICurrency\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.ClampedStat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.ICurrency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ICurrency\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;</em>[Cubusky\.Stats\.Rpg\.Currency&lt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_ 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.ICurrency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ICurrency\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_ 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>')<em>&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;</em>[Cubusky\.Stats\.Rpg\.Currency\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.ICurrency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ICurrency\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.Binding')<em>&gt;</em>

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.ICurrency_TNumber_.Bind()'></a>

## 🪙 ICurrency\<TNumber\>\.Bind\(\) Method

```csharp
Cubusky.Stats.Rpg.Currency<TNumber>.Binding Bind();
```

Implements <em>Bind()</em>, <em>Bind()</em>

#### Returns
[Cubusky\.Stats\.Rpg\.Currency\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.ICurrency_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ICurrency\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.Binding')

<a name='Cubusky.Stats.Rpg.ICurrency_TNumber_.Perform_TOperation_(TOperation)'></a>

## 🪙 ICurrency\<TNumber\>\.Perform\<TOperation\>\(TOperation\) Method

```csharp
void Perform<TOperation>(in TOperation operation)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Currency<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.ICurrency_TNumber_.Perform_TOperation_(TOperation).TOperation'></a>

`TOperation`
#### Parameters

<a name='Cubusky.Stats.Rpg.ICurrency_TNumber_.Perform_TOperation_(TOperation).operation'></a>

`operation` [TOperation](README.md#Cubusky.Stats.Rpg.ICurrency_TNumber_.Perform_TOperation_(TOperation).TOperation 'Cubusky\.Stats\.Rpg\.ICurrency\<TNumber\>\.Perform\<TOperation\>\(TOperation\)\.TOperation')

Implements <em>Perform&lt;TOperation&gt;(TOperation)</em>, <em>Perform&lt;TOperation&gt;(TOperation)</em>


</details>

<a name='Cubusky.Stats.Rpg.IDurability_TNumber_'></a>

## 🛡️ IDurability\<TNumber\> Interface

An observable stat clamped to a min and a max that can perform operations\.

```csharp
public interface IDurability<TNumber> : Cubusky.Stats.IClampedStat<TNumber>, Cubusky.Stats.IStat<TNumber>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Stat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Stat<TNumber>.Binding>, System.IDisposable, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.ClampedStat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.ClampedStat<TNumber>.Binding>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Rpg.Durability<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Rpg.Durability<TNumber>.Binding>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.IDurability_TNumber_.TNumber'></a>

`TNumber`

Derived  
↳ [Durability&lt;TNumber&gt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_ 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>')

Implements <em>Cubusky.Stats.IClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IDurability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IDurability\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.Stats.IStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IDurability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IDurability\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.Stat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IDurability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IDurability\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.Stat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IDurability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IDurability\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable'), <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.ClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IDurability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IDurability\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.ClampedStat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IDurability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IDurability\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;</em>[Cubusky\.Stats\.Rpg\.Durability&lt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_ 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.IDurability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IDurability\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_ 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>')<em>&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;</em>[Cubusky\.Stats\.Rpg\.Durability\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.IDurability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IDurability\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.Binding')<em>&gt;</em>

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.IDurability_TNumber_.Bind()'></a>

## 🛡️ IDurability\<TNumber\>\.Bind\(\) Method

```csharp
Cubusky.Stats.Rpg.Durability<TNumber>.Binding Bind();
```

Implements <em>Bind()</em>, <em>Bind()</em>

#### Returns
[Cubusky\.Stats\.Rpg\.Durability\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.IDurability_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IDurability\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.Binding')

<a name='Cubusky.Stats.Rpg.IDurability_TNumber_.Perform_TOperation_(TOperation)'></a>

## 🛡️ IDurability\<TNumber\>\.Perform\<TOperation\>\(TOperation\) Method

```csharp
void Perform<TOperation>(in TOperation operation)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Durability<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.IDurability_TNumber_.Perform_TOperation_(TOperation).TOperation'></a>

`TOperation`
#### Parameters

<a name='Cubusky.Stats.Rpg.IDurability_TNumber_.Perform_TOperation_(TOperation).operation'></a>

`operation` [TOperation](README.md#Cubusky.Stats.Rpg.IDurability_TNumber_.Perform_TOperation_(TOperation).TOperation 'Cubusky\.Stats\.Rpg\.IDurability\<TNumber\>\.Perform\<TOperation\>\(TOperation\)\.TOperation')

Implements <em>Perform&lt;TOperation&gt;(TOperation)</em>, <em>Perform&lt;TOperation&gt;(TOperation)</em>


</details>

<a name='Cubusky.Stats.Rpg.IExperiencePoints_TNumber_'></a>

## ✨ IExperiencePoints\<TNumber\> Interface

An observable stat clamped to a min and a max that can perform operations\.

```csharp
public interface IExperiencePoints<TNumber> : Cubusky.Stats.IClampedStat<TNumber>, Cubusky.Stats.IStat<TNumber>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Stat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Stat<TNumber>.Binding>, System.IDisposable, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.ClampedStat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.ClampedStat<TNumber>.Binding>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Rpg.ExperiencePoints<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Rpg.ExperiencePoints<TNumber>.Binding>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.IExperiencePoints_TNumber_.TNumber'></a>

`TNumber`

Derived  
↳ [ExperiencePoints&lt;TNumber&gt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>')

Implements <em>Cubusky.Stats.IClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IExperiencePoints\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.Stats.IStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IExperiencePoints\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.Stat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IExperiencePoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.Stat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IExperiencePoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable'), <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.ClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IExperiencePoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.ClampedStat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IExperiencePoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;</em>[Cubusky\.Stats\.Rpg\.ExperiencePoints&lt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.IExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IExperiencePoints\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>')<em>&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;</em>[Cubusky\.Stats\.Rpg\.ExperiencePoints\.Binding&lt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.IExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IExperiencePoints\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.Binding')<em>&gt;</em>

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.IExperiencePoints_TNumber_.Bind()'></a>

## ✨ IExperiencePoints\<TNumber\>\.Bind\(\) Method

```csharp
Cubusky.Stats.Rpg.ExperiencePoints<TNumber>.Binding Bind();
```

Implements <em>Bind()</em>, <em>Bind()</em>

#### Returns
[Cubusky\.Stats\.Rpg\.ExperiencePoints\.Binding&lt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.IExperiencePoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IExperiencePoints\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.Binding')

<a name='Cubusky.Stats.Rpg.IExperiencePoints_TNumber_.Perform_TOperation_(TOperation)'></a>

## ✨ IExperiencePoints\<TNumber\>\.Perform\<TOperation\>\(TOperation\) Method

```csharp
void Perform<TOperation>(in TOperation operation)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.ExperiencePoints<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.IExperiencePoints_TNumber_.Perform_TOperation_(TOperation).TOperation'></a>

`TOperation`
#### Parameters

<a name='Cubusky.Stats.Rpg.IExperiencePoints_TNumber_.Perform_TOperation_(TOperation).operation'></a>

`operation` [TOperation](README.md#Cubusky.Stats.Rpg.IExperiencePoints_TNumber_.Perform_TOperation_(TOperation).TOperation 'Cubusky\.Stats\.Rpg\.IExperiencePoints\<TNumber\>\.Perform\<TOperation\>\(TOperation\)\.TOperation')

Implements <em>Perform&lt;TOperation&gt;(TOperation)</em>, <em>Perform&lt;TOperation&gt;(TOperation)</em>


</details>

<a name='Cubusky.Stats.Rpg.IHitPoints_TNumber_'></a>

## ❤️ IHitPoints\<TNumber\> Interface

An observable stat clamped to a min and a max that can perform operations\.

```csharp
public interface IHitPoints<TNumber> : Cubusky.Stats.IClampedStat<TNumber>, Cubusky.Stats.IStat<TNumber>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Stat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Stat<TNumber>.Binding>, System.IDisposable, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.ClampedStat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.ClampedStat<TNumber>.Binding>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Rpg.HitPoints<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Rpg.HitPoints<TNumber>.Binding>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.IHitPoints_TNumber_.TNumber'></a>

`TNumber`

Derived  
↳ [HitPoints&lt;TNumber&gt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>')

Implements <em>Cubusky.Stats.IClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IHitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IHitPoints\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.Stats.IStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IHitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IHitPoints\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.Stat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IHitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IHitPoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.Stat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IHitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IHitPoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable'), <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.ClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IHitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IHitPoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.ClampedStat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IHitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IHitPoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;</em>[Cubusky\.Stats\.Rpg\.HitPoints&lt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.IHitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IHitPoints\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>')<em>&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;</em>[Cubusky\.Stats\.Rpg\.HitPoints\.Binding&lt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.IHitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IHitPoints\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Binding')<em>&gt;</em>

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.IHitPoints_TNumber_.Bind()'></a>

## ❤️ IHitPoints\<TNumber\>\.Bind\(\) Method

```csharp
Cubusky.Stats.Rpg.HitPoints<TNumber>.Binding Bind();
```

Implements <em>Bind()</em>, <em>Bind()</em>

#### Returns
[Cubusky\.Stats\.Rpg\.HitPoints\.Binding&lt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.IHitPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IHitPoints\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Binding')

<a name='Cubusky.Stats.Rpg.IHitPoints_TNumber_.Perform_TOperation_(TOperation)'></a>

## ❤️ IHitPoints\<TNumber\>\.Perform\<TOperation\>\(TOperation\) Method

```csharp
void Perform<TOperation>(in TOperation operation)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.HitPoints<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.IHitPoints_TNumber_.Perform_TOperation_(TOperation).TOperation'></a>

`TOperation`
#### Parameters

<a name='Cubusky.Stats.Rpg.IHitPoints_TNumber_.Perform_TOperation_(TOperation).operation'></a>

`operation` [TOperation](README.md#Cubusky.Stats.Rpg.IHitPoints_TNumber_.Perform_TOperation_(TOperation).TOperation 'Cubusky\.Stats\.Rpg\.IHitPoints\<TNumber\>\.Perform\<TOperation\>\(TOperation\)\.TOperation')

Implements <em>Perform&lt;TOperation&gt;(TOperation)</em>, <em>Perform&lt;TOperation&gt;(TOperation)</em>


</details>

<a name='Cubusky.Stats.Rpg.ILevel_TInteger_'></a>

## 🔝 ILevel\<TInteger\> Interface

An observable stat clamped to a min and a max that can perform operations\.

```csharp
public interface ILevel<TInteger> : Cubusky.Stats.IClampedStat<TInteger>, Cubusky.Stats.IStat<TInteger>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Stat<TInteger>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Stat<TInteger>.Binding>, System.IDisposable, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.ClampedStat<TInteger>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.ClampedStat<TInteger>.Binding>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Rpg.Level<TInteger>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Rpg.Level<TInteger>.Binding>
    where TInteger : System.Numerics.IBinaryInteger<TInteger>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.ILevel_TInteger_.TInteger'></a>

`TInteger`

Derived  
↳ [Level&lt;TInteger&gt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_ 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>')

Implements <em>Cubusky.Stats.IClampedStat&lt;</em>[TInteger](README.md#Cubusky.Stats.Rpg.ILevel_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.ILevel\<TInteger\>\.TInteger')<em>&gt;</em>, <em>Cubusky.Stats.IStat&lt;</em>[TInteger](README.md#Cubusky.Stats.Rpg.ILevel_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.ILevel\<TInteger\>\.TInteger')<em>&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.Stat&lt;</em>[TInteger](README.md#Cubusky.Stats.Rpg.ILevel_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.ILevel\<TInteger\>\.TInteger')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.Stat.Binding&lt;</em>[TInteger](README.md#Cubusky.Stats.Rpg.ILevel_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.ILevel\<TInteger\>\.TInteger')<em>&gt;&gt;</em>, [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable'), <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.ClampedStat&lt;</em>[TInteger](README.md#Cubusky.Stats.Rpg.ILevel_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.ILevel\<TInteger\>\.TInteger')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.ClampedStat.Binding&lt;</em>[TInteger](README.md#Cubusky.Stats.Rpg.ILevel_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.ILevel\<TInteger\>\.TInteger')<em>&gt;&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;</em>[Cubusky\.Stats\.Rpg\.Level&lt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_ 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>')[TInteger](README.md#Cubusky.Stats.Rpg.ILevel_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.ILevel\<TInteger\>\.TInteger')[&gt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_ 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>')<em>&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;</em>[Cubusky\.Stats\.Rpg\.Level\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_.Binding 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.Binding')[TInteger](README.md#Cubusky.Stats.Rpg.ILevel_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.ILevel\<TInteger\>\.TInteger')[&gt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_.Binding 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.Binding')<em>&gt;</em>

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.ILevel_TInteger_.Bind()'></a>

## 🔝 ILevel\<TInteger\>\.Bind\(\) Method

```csharp
Cubusky.Stats.Rpg.Level<TInteger>.Binding Bind();
```

Implements <em>Bind()</em>, <em>Bind()</em>

#### Returns
[Cubusky\.Stats\.Rpg\.Level\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_.Binding 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.Binding')[TInteger](README.md#Cubusky.Stats.Rpg.ILevel_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.ILevel\<TInteger\>\.TInteger')[&gt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_.Binding 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.Binding')

<a name='Cubusky.Stats.Rpg.ILevel_TInteger_.Perform_TOperation_(TOperation)'></a>

## 🔝 ILevel\<TInteger\>\.Perform\<TOperation\>\(TOperation\) Method

```csharp
void Perform<TOperation>(in TOperation operation)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Level<TInteger>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.ILevel_TInteger_.Perform_TOperation_(TOperation).TOperation'></a>

`TOperation`
#### Parameters

<a name='Cubusky.Stats.Rpg.ILevel_TInteger_.Perform_TOperation_(TOperation).operation'></a>

`operation` [TOperation](README.md#Cubusky.Stats.Rpg.ILevel_TInteger_.Perform_TOperation_(TOperation).TOperation 'Cubusky\.Stats\.Rpg\.ILevel\<TInteger\>\.Perform\<TOperation\>\(TOperation\)\.TOperation')

Implements <em>Perform&lt;TOperation&gt;(TOperation)</em>, <em>Perform&lt;TOperation&gt;(TOperation)</em>


</details>

<a name='Cubusky.Stats.Rpg.IManaPoints_TNumber_'></a>

## 🌀 IManaPoints\<TNumber\> Interface

An observable stat clamped to a min and a max that can perform operations\.

```csharp
public interface IManaPoints<TNumber> : Cubusky.Stats.IClampedStat<TNumber>, Cubusky.Stats.IStat<TNumber>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Stat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Stat<TNumber>.Binding>, System.IDisposable, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.ClampedStat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.ClampedStat<TNumber>.Binding>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Rpg.ManaPoints<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Rpg.ManaPoints<TNumber>.Binding>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.IManaPoints_TNumber_.TNumber'></a>

`TNumber`

Derived  
↳ [ManaPoints&lt;TNumber&gt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>')

Implements <em>Cubusky.Stats.IClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IManaPoints\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.Stats.IStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IManaPoints\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.Stat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IManaPoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.Stat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IManaPoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable'), <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.ClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IManaPoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.ClampedStat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IManaPoints\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;</em>[Cubusky\.Stats\.Rpg\.ManaPoints&lt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.IManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IManaPoints\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>')<em>&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;</em>[Cubusky\.Stats\.Rpg\.ManaPoints\.Binding&lt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.IManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IManaPoints\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Binding')<em>&gt;</em>

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.IManaPoints_TNumber_.Bind()'></a>

## 🌀 IManaPoints\<TNumber\>\.Bind\(\) Method

```csharp
Cubusky.Stats.Rpg.ManaPoints<TNumber>.Binding Bind();
```

Implements <em>Bind()</em>, <em>Bind()</em>

#### Returns
[Cubusky\.Stats\.Rpg\.ManaPoints\.Binding&lt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.IManaPoints_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IManaPoints\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Binding')

<a name='Cubusky.Stats.Rpg.IManaPoints_TNumber_.Perform_TOperation_(TOperation)'></a>

## 🌀 IManaPoints\<TNumber\>\.Perform\<TOperation\>\(TOperation\) Method

```csharp
void Perform<TOperation>(in TOperation operation)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.ManaPoints<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.IManaPoints_TNumber_.Perform_TOperation_(TOperation).TOperation'></a>

`TOperation`
#### Parameters

<a name='Cubusky.Stats.Rpg.IManaPoints_TNumber_.Perform_TOperation_(TOperation).operation'></a>

`operation` [TOperation](README.md#Cubusky.Stats.Rpg.IManaPoints_TNumber_.Perform_TOperation_(TOperation).TOperation 'Cubusky\.Stats\.Rpg\.IManaPoints\<TNumber\>\.Perform\<TOperation\>\(TOperation\)\.TOperation')

Implements <em>Perform&lt;TOperation&gt;(TOperation)</em>, <em>Perform&lt;TOperation&gt;(TOperation)</em>


</details>

<a name='Cubusky.Stats.Rpg.IStamina_TNumber_'></a>

## ⚡ IStamina\<TNumber\> Interface

An observable stat clamped to a min and a max that can perform operations\.

```csharp
public interface IStamina<TNumber> : Cubusky.Stats.IClampedStat<TNumber>, Cubusky.Stats.IStat<TNumber>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Stat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Stat<TNumber>.Binding>, System.IDisposable, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.ClampedStat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.ClampedStat<TNumber>.Binding>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Rpg.Stamina<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Rpg.Stamina<TNumber>.Binding>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.IStamina_TNumber_.TNumber'></a>

`TNumber`

Derived  
↳ [Stamina&lt;TNumber&gt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_ 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>')

Implements <em>Cubusky.Stats.IClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IStamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IStamina\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.Stats.IStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IStamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IStamina\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.Stat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IStamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IStamina\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.Stat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IStamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IStamina\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable'), <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.ClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IStamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IStamina\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.ClampedStat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IStamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IStamina\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;</em>[Cubusky\.Stats\.Rpg\.Stamina&lt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_ 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.IStamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IStamina\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_ 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>')<em>&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;</em>[Cubusky\.Stats\.Rpg\.Stamina\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.IStamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IStamina\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Binding')<em>&gt;</em>

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.IStamina_TNumber_.Bind()'></a>

## ⚡ IStamina\<TNumber\>\.Bind\(\) Method

```csharp
Cubusky.Stats.Rpg.Stamina<TNumber>.Binding Bind();
```

Implements <em>Bind()</em>, <em>Bind()</em>

#### Returns
[Cubusky\.Stats\.Rpg\.Stamina\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.IStamina_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IStamina\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Binding')

<a name='Cubusky.Stats.Rpg.IStamina_TNumber_.Perform_TOperation_(TOperation)'></a>

## ⚡ IStamina\<TNumber\>\.Perform\<TOperation\>\(TOperation\) Method

```csharp
void Perform<TOperation>(in TOperation operation)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Stamina<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.IStamina_TNumber_.Perform_TOperation_(TOperation).TOperation'></a>

`TOperation`
#### Parameters

<a name='Cubusky.Stats.Rpg.IStamina_TNumber_.Perform_TOperation_(TOperation).operation'></a>

`operation` [TOperation](README.md#Cubusky.Stats.Rpg.IStamina_TNumber_.Perform_TOperation_(TOperation).TOperation 'Cubusky\.Stats\.Rpg\.IStamina\<TNumber\>\.Perform\<TOperation\>\(TOperation\)\.TOperation')

Implements <em>Perform&lt;TOperation&gt;(TOperation)</em>, <em>Perform&lt;TOperation&gt;(TOperation)</em>


</details>

<a name='Cubusky.Stats.Rpg.IWeight_TNumber_'></a>

## 🪨 IWeight\<TNumber\> Interface

An observable stat clamped to a min and a max that can perform operations\.

```csharp
public interface IWeight<TNumber> : Cubusky.Stats.IClampedStat<TNumber>, Cubusky.Stats.IStat<TNumber>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Stat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Stat<TNumber>.Binding>, System.IDisposable, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.ClampedStat<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.ClampedStat<TNumber>.Binding>, Cubusky.BuildingBlocks.IOperator<Cubusky.Stats.Rpg.Weight<TNumber>>, Chickensoft.Sync.Primitives.IAutoObject<Cubusky.Stats.Rpg.Weight<TNumber>.Binding>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.IWeight_TNumber_.TNumber'></a>

`TNumber`

Derived  
↳ [Weight&lt;TNumber&gt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_ 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>')

Implements <em>Cubusky.Stats.IClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IWeight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IWeight\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.Stats.IStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IWeight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IWeight\<TNumber\>\.TNumber')<em>&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.Stat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IWeight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IWeight\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.Stat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IWeight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IWeight\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, [System\.IDisposable](https://learn.microsoft.com/en-us/dotnet/api/system.idisposable 'System\.IDisposable'), <em>Cubusky.BuildingBlocks.IOperator&lt;Cubusky.Stats.ClampedStat&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IWeight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IWeight\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;Cubusky.Stats.ClampedStat.Binding&lt;</em>[TNumber](README.md#Cubusky.Stats.Rpg.IWeight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IWeight\<TNumber\>\.TNumber')<em>&gt;&gt;</em>, <em>Cubusky.BuildingBlocks.IOperator&lt;</em>[Cubusky\.Stats\.Rpg\.Weight&lt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_ 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.IWeight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IWeight\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_ 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>')<em>&gt;</em>, <em>Chickensoft.Sync.Primitives.IAutoObject&lt;</em>[Cubusky\.Stats\.Rpg\.Weight\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.IWeight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IWeight\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.Binding')<em>&gt;</em>

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.IWeight_TNumber_.Bind()'></a>

## 🪨 IWeight\<TNumber\>\.Bind\(\) Method

```csharp
Cubusky.Stats.Rpg.Weight<TNumber>.Binding Bind();
```

Implements <em>Bind()</em>, <em>Bind()</em>

#### Returns
[Cubusky\.Stats\.Rpg\.Weight\.Binding&lt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.Binding')[TNumber](README.md#Cubusky.Stats.Rpg.IWeight_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.IWeight\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.Binding 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.Binding')

<a name='Cubusky.Stats.Rpg.IWeight_TNumber_.Perform_TOperation_(TOperation)'></a>

## 🪨 IWeight\<TNumber\>\.Perform\<TOperation\>\(TOperation\) Method

```csharp
void Perform<TOperation>(in TOperation operation)
    where TOperation : struct, Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Weight<TNumber>>;
```
#### Type parameters

<a name='Cubusky.Stats.Rpg.IWeight_TNumber_.Perform_TOperation_(TOperation).TOperation'></a>

`TOperation`
#### Parameters

<a name='Cubusky.Stats.Rpg.IWeight_TNumber_.Perform_TOperation_(TOperation).operation'></a>

`operation` [TOperation](README.md#Cubusky.Stats.Rpg.IWeight_TNumber_.Perform_TOperation_(TOperation).TOperation 'Cubusky\.Stats\.Rpg\.IWeight\<TNumber\>\.Perform\<TOperation\>\(TOperation\)\.TOperation')

Implements <em>Perform&lt;TOperation&gt;(TOperation)</em>, <em>Perform&lt;TOperation&gt;(TOperation)</em>


</details>

<a name='Cubusky.Stats.Rpg.Currency'></a>

## 🪙 Cubusky\.Stats\.Rpg\.Currency Namespace
### Structs

<a name='Cubusky.Stats.Rpg.Currency.Earn_TNumber_'></a>

## 🪙 Earn\<TNumber\> Struct

Adds currency up to the stat's maximum\.

```csharp
public readonly record struct Earn<TNumber> : Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Currency<TNumber>>, System.IEquatable<Cubusky.Stats.Rpg.Currency.Earn<TNumber>>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Currency.Earn_TNumber_.TNumber'></a>

`TNumber`

Implements <em>Cubusky.BuildingBlocks.IOperation&lt;</em>[Cubusky\.Stats\.Rpg\.Currency&lt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_ 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Currency.Earn_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\.Earn\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_ 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>')<em>&gt;</em>, [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[Cubusky\.Stats\.Rpg\.Currency\.Earn&lt;](README.md#Cubusky.Stats.Rpg.Currency.Earn_TNumber_ 'Cubusky\.Stats\.Rpg\.Currency\.Earn\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Currency.Earn_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\.Earn\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Currency.Earn_TNumber_ 'Cubusky\.Stats\.Rpg\.Currency\.Earn\<TNumber\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Currency.Earn_TNumber_.Earn(TNumber)'></a>

## 🪙 Earn\(TNumber\) Constructor

Adds currency up to the stat's maximum\.

```csharp
public Earn(TNumber Value);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Currency.Earn_TNumber_.Earn(TNumber).Value'></a>

`Value` [TNumber](README.md#Cubusky.Stats.Rpg.Currency.Earn_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\.Earn\<TNumber\>\.TNumber')

The positive amount of currency to earn\.

</details>


<details>
<summary>Properties</summary>


<a name='Cubusky.Stats.Rpg.Currency.Earn_TNumber_.Value'></a>

## 🪙 Earn\<TNumber\>\.Value Property

The positive amount of currency to earn\.

```csharp
public TNumber Value { get; init; }
```

#### Property Value
[TNumber](README.md#Cubusky.Stats.Rpg.Currency.Earn_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\.Earn\<TNumber\>\.TNumber')

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Currency.Earn_TNumber_.Callback(Cubusky.Stats.Rpg.Currency_TNumber_,Cubusky.Stats.Rpg.Currency.Earn_TNumber_,Cubusky.Stats.Rpg.Currency_TNumber_.Broadcaster)'></a>

## 🪙 Earn\<TNumber\>\.Callback\(Currency\<TNumber\>, Earn\<TNumber\>, Broadcaster\) Method

Applies this increase and broadcasts the operation\.

```csharp
public static void Callback(Cubusky.Stats.Rpg.Currency<TNumber> currency, in Cubusky.Stats.Rpg.Currency.Earn<TNumber> earn, Cubusky.Stats.Rpg.Currency<TNumber>.Broadcaster broadcaster);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Currency.Earn_TNumber_.Callback(Cubusky.Stats.Rpg.Currency_TNumber_,Cubusky.Stats.Rpg.Currency.Earn_TNumber_,Cubusky.Stats.Rpg.Currency_TNumber_.Broadcaster).currency'></a>

`currency` [Cubusky\.Stats\.Rpg\.Currency&lt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_ 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Currency.Earn_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\.Earn\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_ 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>')

The currency to update\.

<a name='Cubusky.Stats.Rpg.Currency.Earn_TNumber_.Callback(Cubusky.Stats.Rpg.Currency_TNumber_,Cubusky.Stats.Rpg.Currency.Earn_TNumber_,Cubusky.Stats.Rpg.Currency_TNumber_.Broadcaster).earn'></a>

`earn` [Cubusky\.Stats\.Rpg\.Currency\.Earn&lt;](README.md#Cubusky.Stats.Rpg.Currency.Earn_TNumber_ 'Cubusky\.Stats\.Rpg\.Currency\.Earn\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Currency.Earn_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\.Earn\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Currency.Earn_TNumber_ 'Cubusky\.Stats\.Rpg\.Currency\.Earn\<TNumber\>')

The requested increase\.

<a name='Cubusky.Stats.Rpg.Currency.Earn_TNumber_.Callback(Cubusky.Stats.Rpg.Currency_TNumber_,Cubusky.Stats.Rpg.Currency.Earn_TNumber_,Cubusky.Stats.Rpg.Currency_TNumber_.Broadcaster).broadcaster'></a>

`broadcaster` [Cubusky\.Stats\.Rpg\.Currency\.Broadcaster&lt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.Broadcaster')[TNumber](README.md#Cubusky.Stats.Rpg.Currency.Earn_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\.Earn\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.Broadcaster')

The broadcaster used to publish the operation\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
[Value](README.md#Cubusky.Stats.Rpg.Currency.Earn_TNumber_.Value 'Cubusky\.Stats\.Rpg\.Currency\.Earn\<TNumber\>\.Value') is negative\.


</details>

<a name='Cubusky.Stats.Rpg.Currency.Spend_TNumber_'></a>

## 🪙 Spend\<TNumber\> Struct

Subtracts currency or throws if insufficient funds\.

```csharp
public readonly record struct Spend<TNumber> : Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Currency<TNumber>>, System.IEquatable<Cubusky.Stats.Rpg.Currency.Spend<TNumber>>
    where TNumber : System.Numerics.INumber<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Currency.Spend_TNumber_.TNumber'></a>

`TNumber`

Implements <em>Cubusky.BuildingBlocks.IOperation&lt;</em>[Cubusky\.Stats\.Rpg\.Currency&lt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_ 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Currency.Spend_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\.Spend\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_ 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>')<em>&gt;</em>, [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[Cubusky\.Stats\.Rpg\.Currency\.Spend&lt;](README.md#Cubusky.Stats.Rpg.Currency.Spend_TNumber_ 'Cubusky\.Stats\.Rpg\.Currency\.Spend\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Currency.Spend_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\.Spend\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Currency.Spend_TNumber_ 'Cubusky\.Stats\.Rpg\.Currency\.Spend\<TNumber\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Currency.Spend_TNumber_.Spend(TNumber)'></a>

## 🪙 Spend\(TNumber\) Constructor

Subtracts currency or throws if insufficient funds\.

```csharp
public Spend(TNumber Value);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Currency.Spend_TNumber_.Spend(TNumber).Value'></a>

`Value` [TNumber](README.md#Cubusky.Stats.Rpg.Currency.Spend_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\.Spend\<TNumber\>\.TNumber')

The positive amount of currency to spend\.

</details>


<details>
<summary>Properties</summary>


<a name='Cubusky.Stats.Rpg.Currency.Spend_TNumber_.Value'></a>

## 🪙 Spend\<TNumber\>\.Value Property

The positive amount of currency to spend\.

```csharp
public TNumber Value { get; init; }
```

#### Property Value
[TNumber](README.md#Cubusky.Stats.Rpg.Currency.Spend_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\.Spend\<TNumber\>\.TNumber')

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Currency.Spend_TNumber_.Callback(Cubusky.Stats.Rpg.Currency_TNumber_,Cubusky.Stats.Rpg.Currency.Spend_TNumber_,Cubusky.Stats.Rpg.Currency_TNumber_.Broadcaster)'></a>

## 🪙 Spend\<TNumber\>\.Callback\(Currency\<TNumber\>, Spend\<TNumber\>, Broadcaster\) Method

Applies this decrease and broadcasts the operation\.

```csharp
public static void Callback(Cubusky.Stats.Rpg.Currency<TNumber> currency, in Cubusky.Stats.Rpg.Currency.Spend<TNumber> spend, Cubusky.Stats.Rpg.Currency<TNumber>.Broadcaster broadcaster);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Currency.Spend_TNumber_.Callback(Cubusky.Stats.Rpg.Currency_TNumber_,Cubusky.Stats.Rpg.Currency.Spend_TNumber_,Cubusky.Stats.Rpg.Currency_TNumber_.Broadcaster).currency'></a>

`currency` [Cubusky\.Stats\.Rpg\.Currency&lt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_ 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Currency.Spend_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\.Spend\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_ 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>')

The currency to update\.

<a name='Cubusky.Stats.Rpg.Currency.Spend_TNumber_.Callback(Cubusky.Stats.Rpg.Currency_TNumber_,Cubusky.Stats.Rpg.Currency.Spend_TNumber_,Cubusky.Stats.Rpg.Currency_TNumber_.Broadcaster).spend'></a>

`spend` [Cubusky\.Stats\.Rpg\.Currency\.Spend&lt;](README.md#Cubusky.Stats.Rpg.Currency.Spend_TNumber_ 'Cubusky\.Stats\.Rpg\.Currency\.Spend\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Currency.Spend_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\.Spend\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Currency.Spend_TNumber_ 'Cubusky\.Stats\.Rpg\.Currency\.Spend\<TNumber\>')

The requested decrease\.

<a name='Cubusky.Stats.Rpg.Currency.Spend_TNumber_.Callback(Cubusky.Stats.Rpg.Currency_TNumber_,Cubusky.Stats.Rpg.Currency.Spend_TNumber_,Cubusky.Stats.Rpg.Currency_TNumber_.Broadcaster).broadcaster'></a>

`broadcaster` [Cubusky\.Stats\.Rpg\.Currency\.Broadcaster&lt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.Broadcaster')[TNumber](README.md#Cubusky.Stats.Rpg.Currency.Spend_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Currency\.Spend\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Currency_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.Currency\<TNumber\>\.Broadcaster')

The broadcaster used to publish the operation\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
[Value](README.md#Cubusky.Stats.Rpg.Currency.Spend_TNumber_.Value 'Cubusky\.Stats\.Rpg\.Currency\.Spend\<TNumber\>\.Value') is negative or if there are insufficient funds\.


</details>

<a name='Cubusky.Stats.Rpg.Durability'></a>

## 🛡️ Cubusky\.Stats\.Rpg\.Durability Namespace
### Structs

<a name='Cubusky.Stats.Rpg.Durability.Degrade_TNumber_'></a>

## 🛡️ Degrade\<TNumber\> Struct

Subtracts durability up to the stat's minimum\.

```csharp
public readonly record struct Degrade<TNumber> : Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Durability<TNumber>>, System.IEquatable<Cubusky.Stats.Rpg.Durability.Degrade<TNumber>>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Durability.Degrade_TNumber_.TNumber'></a>

`TNumber`

Implements <em>Cubusky.BuildingBlocks.IOperation&lt;</em>[Cubusky\.Stats\.Rpg\.Durability&lt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_ 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Durability.Degrade_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\.Degrade\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_ 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>')<em>&gt;</em>, [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[Cubusky\.Stats\.Rpg\.Durability\.Degrade&lt;](README.md#Cubusky.Stats.Rpg.Durability.Degrade_TNumber_ 'Cubusky\.Stats\.Rpg\.Durability\.Degrade\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Durability.Degrade_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\.Degrade\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Durability.Degrade_TNumber_ 'Cubusky\.Stats\.Rpg\.Durability\.Degrade\<TNumber\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Durability.Degrade_TNumber_.Degrade(TNumber)'></a>

## 🛡️ Degrade\(TNumber\) Constructor

Subtracts durability up to the stat's minimum\.

```csharp
public Degrade(TNumber Value);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Durability.Degrade_TNumber_.Degrade(TNumber).Value'></a>

`Value` [TNumber](README.md#Cubusky.Stats.Rpg.Durability.Degrade_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\.Degrade\<TNumber\>\.TNumber')

The positive amount of durability to degrade\.

</details>


<details>
<summary>Properties</summary>


<a name='Cubusky.Stats.Rpg.Durability.Degrade_TNumber_.Value'></a>

## 🛡️ Degrade\<TNumber\>\.Value Property

The positive amount of durability to degrade\.

```csharp
public TNumber Value { get; init; }
```

#### Property Value
[TNumber](README.md#Cubusky.Stats.Rpg.Durability.Degrade_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\.Degrade\<TNumber\>\.TNumber')

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Durability.Degrade_TNumber_.Callback(Cubusky.Stats.Rpg.Durability_TNumber_,Cubusky.Stats.Rpg.Durability.Degrade_TNumber_,Cubusky.Stats.Rpg.Durability_TNumber_.Broadcaster)'></a>

## 🛡️ Degrade\<TNumber\>\.Callback\(Durability\<TNumber\>, Degrade\<TNumber\>, Broadcaster\) Method

Applies this decrease and broadcasts the operation\.

```csharp
public static void Callback(Cubusky.Stats.Rpg.Durability<TNumber> durability, in Cubusky.Stats.Rpg.Durability.Degrade<TNumber> degrade, Cubusky.Stats.Rpg.Durability<TNumber>.Broadcaster broadcaster);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Durability.Degrade_TNumber_.Callback(Cubusky.Stats.Rpg.Durability_TNumber_,Cubusky.Stats.Rpg.Durability.Degrade_TNumber_,Cubusky.Stats.Rpg.Durability_TNumber_.Broadcaster).durability'></a>

`durability` [Cubusky\.Stats\.Rpg\.Durability&lt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_ 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Durability.Degrade_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\.Degrade\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_ 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>')

The durability to update\.

<a name='Cubusky.Stats.Rpg.Durability.Degrade_TNumber_.Callback(Cubusky.Stats.Rpg.Durability_TNumber_,Cubusky.Stats.Rpg.Durability.Degrade_TNumber_,Cubusky.Stats.Rpg.Durability_TNumber_.Broadcaster).degrade'></a>

`degrade` [Cubusky\.Stats\.Rpg\.Durability\.Degrade&lt;](README.md#Cubusky.Stats.Rpg.Durability.Degrade_TNumber_ 'Cubusky\.Stats\.Rpg\.Durability\.Degrade\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Durability.Degrade_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\.Degrade\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Durability.Degrade_TNumber_ 'Cubusky\.Stats\.Rpg\.Durability\.Degrade\<TNumber\>')

The requested decrease\.

<a name='Cubusky.Stats.Rpg.Durability.Degrade_TNumber_.Callback(Cubusky.Stats.Rpg.Durability_TNumber_,Cubusky.Stats.Rpg.Durability.Degrade_TNumber_,Cubusky.Stats.Rpg.Durability_TNumber_.Broadcaster).broadcaster'></a>

`broadcaster` [Cubusky\.Stats\.Rpg\.Durability\.Broadcaster&lt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.Broadcaster')[TNumber](README.md#Cubusky.Stats.Rpg.Durability.Degrade_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\.Degrade\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.Broadcaster')

The broadcaster used to publish the operation\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
[Value](README.md#Cubusky.Stats.Rpg.Durability.Degrade_TNumber_.Value 'Cubusky\.Stats\.Rpg\.Durability\.Degrade\<TNumber\>\.Value') is negative\.


</details>

<a name='Cubusky.Stats.Rpg.Durability.Repair_TNumber_'></a>

## 🛡️ Repair\<TNumber\> Struct

Adds durability up to the stat's maximum\.

```csharp
public readonly record struct Repair<TNumber> : Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Durability<TNumber>>, System.IEquatable<Cubusky.Stats.Rpg.Durability.Repair<TNumber>>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Durability.Repair_TNumber_.TNumber'></a>

`TNumber`

Implements <em>Cubusky.BuildingBlocks.IOperation&lt;</em>[Cubusky\.Stats\.Rpg\.Durability&lt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_ 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Durability.Repair_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\.Repair\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_ 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>')<em>&gt;</em>, [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[Cubusky\.Stats\.Rpg\.Durability\.Repair&lt;](README.md#Cubusky.Stats.Rpg.Durability.Repair_TNumber_ 'Cubusky\.Stats\.Rpg\.Durability\.Repair\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Durability.Repair_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\.Repair\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Durability.Repair_TNumber_ 'Cubusky\.Stats\.Rpg\.Durability\.Repair\<TNumber\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Durability.Repair_TNumber_.Repair(TNumber)'></a>

## 🛡️ Repair\(TNumber\) Constructor

Adds durability up to the stat's maximum\.

```csharp
public Repair(TNumber Value);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Durability.Repair_TNumber_.Repair(TNumber).Value'></a>

`Value` [TNumber](README.md#Cubusky.Stats.Rpg.Durability.Repair_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\.Repair\<TNumber\>\.TNumber')

The positive amount of durability to repair\.

</details>


<details>
<summary>Properties</summary>


<a name='Cubusky.Stats.Rpg.Durability.Repair_TNumber_.Value'></a>

## 🛡️ Repair\<TNumber\>\.Value Property

The positive amount of durability to repair\.

```csharp
public TNumber Value { get; init; }
```

#### Property Value
[TNumber](README.md#Cubusky.Stats.Rpg.Durability.Repair_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\.Repair\<TNumber\>\.TNumber')

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Durability.Repair_TNumber_.Callback(Cubusky.Stats.Rpg.Durability_TNumber_,Cubusky.Stats.Rpg.Durability.Repair_TNumber_,Cubusky.Stats.Rpg.Durability_TNumber_.Broadcaster)'></a>

## 🛡️ Repair\<TNumber\>\.Callback\(Durability\<TNumber\>, Repair\<TNumber\>, Broadcaster\) Method

Applies this increase and broadcasts the operation\.

```csharp
public static void Callback(Cubusky.Stats.Rpg.Durability<TNumber> durability, in Cubusky.Stats.Rpg.Durability.Repair<TNumber> repair, Cubusky.Stats.Rpg.Durability<TNumber>.Broadcaster broadcaster);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Durability.Repair_TNumber_.Callback(Cubusky.Stats.Rpg.Durability_TNumber_,Cubusky.Stats.Rpg.Durability.Repair_TNumber_,Cubusky.Stats.Rpg.Durability_TNumber_.Broadcaster).durability'></a>

`durability` [Cubusky\.Stats\.Rpg\.Durability&lt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_ 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Durability.Repair_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\.Repair\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_ 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>')

The durability to update\.

<a name='Cubusky.Stats.Rpg.Durability.Repair_TNumber_.Callback(Cubusky.Stats.Rpg.Durability_TNumber_,Cubusky.Stats.Rpg.Durability.Repair_TNumber_,Cubusky.Stats.Rpg.Durability_TNumber_.Broadcaster).repair'></a>

`repair` [Cubusky\.Stats\.Rpg\.Durability\.Repair&lt;](README.md#Cubusky.Stats.Rpg.Durability.Repair_TNumber_ 'Cubusky\.Stats\.Rpg\.Durability\.Repair\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Durability.Repair_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\.Repair\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Durability.Repair_TNumber_ 'Cubusky\.Stats\.Rpg\.Durability\.Repair\<TNumber\>')

The requested increase\.

<a name='Cubusky.Stats.Rpg.Durability.Repair_TNumber_.Callback(Cubusky.Stats.Rpg.Durability_TNumber_,Cubusky.Stats.Rpg.Durability.Repair_TNumber_,Cubusky.Stats.Rpg.Durability_TNumber_.Broadcaster).broadcaster'></a>

`broadcaster` [Cubusky\.Stats\.Rpg\.Durability\.Broadcaster&lt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.Broadcaster')[TNumber](README.md#Cubusky.Stats.Rpg.Durability.Repair_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Durability\.Repair\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Durability_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.Durability\<TNumber\>\.Broadcaster')

The broadcaster used to publish the operation\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
[Value](README.md#Cubusky.Stats.Rpg.Durability.Repair_TNumber_.Value 'Cubusky\.Stats\.Rpg\.Durability\.Repair\<TNumber\>\.Value') is negative\.


</details>

<a name='Cubusky.Stats.Rpg.ExperiencePoints'></a>

## ✨ Cubusky\.Stats\.Rpg\.ExperiencePoints Namespace
### Structs

<a name='Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_'></a>

## ✨ Increase\<TNumber\> Struct

Adds experience points up to the stat's maximum\.

```csharp
public readonly record struct Increase<TNumber> : Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.ExperiencePoints<TNumber>>, System.IEquatable<Cubusky.Stats.Rpg.ExperiencePoints.Increase<TNumber>>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_.TNumber'></a>

`TNumber`

Implements <em>Cubusky.BuildingBlocks.IOperation&lt;</em>[Cubusky\.Stats\.Rpg\.ExperiencePoints&lt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\.Increase\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>')<em>&gt;</em>, [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[Cubusky\.Stats\.Rpg\.ExperiencePoints\.Increase&lt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_ 'Cubusky\.Stats\.Rpg\.ExperiencePoints\.Increase\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\.Increase\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_ 'Cubusky\.Stats\.Rpg\.ExperiencePoints\.Increase\<TNumber\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_.Increase(TNumber,int)'></a>

## ✨ Increase\(TNumber, int\) Constructor

Adds experience points up to the stat's maximum\.

```csharp
public Increase(TNumber Value, int Loops=0);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_.Increase(TNumber,int).Value'></a>

`Value` [TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\.Increase\<TNumber\>\.TNumber')

The positive amount of experience points to add\.

<a name='Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_.Increase(TNumber,int).Loops'></a>

`Loops` [System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

The number of bound crossings to apply as level advances\.

</details>


<details>
<summary>Properties</summary>


<a name='Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_.Loops'></a>

## ✨ Increase\<TNumber\>\.Loops Property

The number of bound crossings to apply as level advances\.

```csharp
public int Loops { get; init; }
```

#### Property Value
[System\.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System\.Int32')

<a name='Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_.Value'></a>

## ✨ Increase\<TNumber\>\.Value Property

The positive amount of experience points to add\.

```csharp
public TNumber Value { get; init; }
```

#### Property Value
[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\.Increase\<TNumber\>\.TNumber')

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_.Callback(Cubusky.Stats.Rpg.ExperiencePoints_TNumber_,Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_,Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Broadcaster)'></a>

## ✨ Increase\<TNumber\>\.Callback\(ExperiencePoints\<TNumber\>, Increase\<TNumber\>, Broadcaster\) Method

Applies this increase and broadcasts the operation\.

```csharp
public static void Callback(Cubusky.Stats.Rpg.ExperiencePoints<TNumber> experiencePoints, in Cubusky.Stats.Rpg.ExperiencePoints.Increase<TNumber> increase, Cubusky.Stats.Rpg.ExperiencePoints<TNumber>.Broadcaster broadcaster);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_.Callback(Cubusky.Stats.Rpg.ExperiencePoints_TNumber_,Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_,Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Broadcaster).experiencePoints'></a>

`experiencePoints` [Cubusky\.Stats\.Rpg\.ExperiencePoints&lt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\.Increase\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>')

The experience points to update\.

<a name='Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_.Callback(Cubusky.Stats.Rpg.ExperiencePoints_TNumber_,Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_,Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Broadcaster).increase'></a>

`increase` [Cubusky\.Stats\.Rpg\.ExperiencePoints\.Increase&lt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_ 'Cubusky\.Stats\.Rpg\.ExperiencePoints\.Increase\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\.Increase\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_ 'Cubusky\.Stats\.Rpg\.ExperiencePoints\.Increase\<TNumber\>')

The requested increase\.

<a name='Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_.Callback(Cubusky.Stats.Rpg.ExperiencePoints_TNumber_,Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_,Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Broadcaster).broadcaster'></a>

`broadcaster` [Cubusky\.Stats\.Rpg\.ExperiencePoints\.Broadcaster&lt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.Broadcaster')[TNumber](README.md#Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ExperiencePoints\.Increase\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ExperiencePoints_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.ExperiencePoints\<TNumber\>\.Broadcaster')

The broadcaster used to publish the operation\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
[Value](README.md#Cubusky.Stats.Rpg.ExperiencePoints.Increase_TNumber_.Value 'Cubusky\.Stats\.Rpg\.ExperiencePoints\.Increase\<TNumber\>\.Value') is negative\.


</details>

<a name='Cubusky.Stats.Rpg.HitPoints'></a>

## ❤️ Cubusky\.Stats\.Rpg\.HitPoints Namespace
### Structs

<a name='Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_'></a>

## ❤️ Damage\<TNumber\> Struct

Subtracts hit points down to the stat's minimum\.

```csharp
public readonly record struct Damage<TNumber> : Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.HitPoints<TNumber>>, System.IEquatable<Cubusky.Stats.Rpg.HitPoints.Damage<TNumber>>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_.TNumber'></a>

`TNumber`

Implements <em>Cubusky.BuildingBlocks.IOperation&lt;</em>[Cubusky\.Stats\.Rpg\.HitPoints&lt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\.Damage\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>')<em>&gt;</em>, [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[Cubusky\.Stats\.Rpg\.HitPoints\.Damage&lt;](README.md#Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\.Damage\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\.Damage\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\.Damage\<TNumber\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_.Damage(TNumber)'></a>

## ❤️ Damage\(TNumber\) Constructor

Subtracts hit points down to the stat's minimum\.

```csharp
public Damage(TNumber Value);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_.Damage(TNumber).Value'></a>

`Value` [TNumber](README.md#Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\.Damage\<TNumber\>\.TNumber')

The positive amount of hit points to damage\.

</details>


<details>
<summary>Properties</summary>


<a name='Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_.Value'></a>

## ❤️ Damage\<TNumber\>\.Value Property

The positive amount of hit points to damage\.

```csharp
public TNumber Value { get; init; }
```

#### Property Value
[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\.Damage\<TNumber\>\.TNumber')

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_.Callback(Cubusky.Stats.Rpg.HitPoints_TNumber_,Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_,Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster)'></a>

## ❤️ Damage\<TNumber\>\.Callback\(HitPoints\<TNumber\>, Damage\<TNumber\>, Broadcaster\) Method

Applies this damage and broadcasts the operation\.

```csharp
public static void Callback(Cubusky.Stats.Rpg.HitPoints<TNumber> hitPoints, in Cubusky.Stats.Rpg.HitPoints.Damage<TNumber> damage, Cubusky.Stats.Rpg.HitPoints<TNumber>.Broadcaster broadcaster);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_.Callback(Cubusky.Stats.Rpg.HitPoints_TNumber_,Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_,Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster).hitPoints'></a>

`hitPoints` [Cubusky\.Stats\.Rpg\.HitPoints&lt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\.Damage\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>')

The hit points to update\.

<a name='Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_.Callback(Cubusky.Stats.Rpg.HitPoints_TNumber_,Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_,Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster).damage'></a>

`damage` [Cubusky\.Stats\.Rpg\.HitPoints\.Damage&lt;](README.md#Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\.Damage\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\.Damage\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\.Damage\<TNumber\>')

The requested damage\.

<a name='Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_.Callback(Cubusky.Stats.Rpg.HitPoints_TNumber_,Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_,Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster).broadcaster'></a>

`broadcaster` [Cubusky\.Stats\.Rpg\.HitPoints\.Broadcaster&lt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Broadcaster')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\.Damage\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Broadcaster')

The broadcaster used to publish the operation\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
[Value](README.md#Cubusky.Stats.Rpg.HitPoints.Damage_TNumber_.Value 'Cubusky\.Stats\.Rpg\.HitPoints\.Damage\<TNumber\>\.Value') is negative\.


</details>

<a name='Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_'></a>

## ❤️ Heal\<TNumber\> Struct

Adds hit points up to the stat's maximum\.

```csharp
public readonly record struct Heal<TNumber> : Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.HitPoints<TNumber>>, System.IEquatable<Cubusky.Stats.Rpg.HitPoints.Heal<TNumber>>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_.TNumber'></a>

`TNumber`

Implements <em>Cubusky.BuildingBlocks.IOperation&lt;</em>[Cubusky\.Stats\.Rpg\.HitPoints&lt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\.Heal\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>')<em>&gt;</em>, [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[Cubusky\.Stats\.Rpg\.HitPoints\.Heal&lt;](README.md#Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\.Heal\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\.Heal\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\.Heal\<TNumber\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_.Heal(TNumber,bool)'></a>

## ❤️ Heal\(TNumber, bool\) Constructor

Adds hit points up to the stat's maximum\.

```csharp
public Heal(TNumber Value, bool FromDeath=false);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_.Heal(TNumber,bool).Value'></a>

`Value` [TNumber](README.md#Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\.Heal\<TNumber\>\.TNumber')

The positive amount of hit points to heal\.

<a name='Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_.Heal(TNumber,bool).FromDeath'></a>

`FromDeath` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether healing can restore hit points from a dead state\.

</details>


<details>
<summary>Properties</summary>


<a name='Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_.FromDeath'></a>

## ❤️ Heal\<TNumber\>\.FromDeath Property

Whether healing can restore hit points from a dead state\.

```csharp
public bool FromDeath { get; init; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_.Value'></a>

## ❤️ Heal\<TNumber\>\.Value Property

The positive amount of hit points to heal\.

```csharp
public TNumber Value { get; init; }
```

#### Property Value
[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\.Heal\<TNumber\>\.TNumber')

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_.Callback(Cubusky.Stats.Rpg.HitPoints_TNumber_,Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_,Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster)'></a>

## ❤️ Heal\<TNumber\>\.Callback\(HitPoints\<TNumber\>, Heal\<TNumber\>, Broadcaster\) Method

Applies this healing and broadcasts the operation\.

```csharp
public static void Callback(Cubusky.Stats.Rpg.HitPoints<TNumber> hitPoints, in Cubusky.Stats.Rpg.HitPoints.Heal<TNumber> heal, Cubusky.Stats.Rpg.HitPoints<TNumber>.Broadcaster broadcaster);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_.Callback(Cubusky.Stats.Rpg.HitPoints_TNumber_,Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_,Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster).hitPoints'></a>

`hitPoints` [Cubusky\.Stats\.Rpg\.HitPoints&lt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\.Heal\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>')

The hit points to update\.

<a name='Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_.Callback(Cubusky.Stats.Rpg.HitPoints_TNumber_,Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_,Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster).heal'></a>

`heal` [Cubusky\.Stats\.Rpg\.HitPoints\.Heal&lt;](README.md#Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\.Heal\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\.Heal\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\.Heal\<TNumber\>')

The requested healing\.

<a name='Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_.Callback(Cubusky.Stats.Rpg.HitPoints_TNumber_,Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_,Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster).broadcaster'></a>

`broadcaster` [Cubusky\.Stats\.Rpg\.HitPoints\.Broadcaster&lt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Broadcaster')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\.Heal\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Broadcaster')

The broadcaster used to publish the operation\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
[Value](README.md#Cubusky.Stats.Rpg.HitPoints.Heal_TNumber_.Value 'Cubusky\.Stats\.Rpg\.HitPoints\.Heal\<TNumber\>\.Value') is negative\.


</details>

<a name='Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_'></a>

## ❤️ Revive\<TNumber\> Struct

Sets dead hit points to a positive value\.

```csharp
public readonly record struct Revive<TNumber> : Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.HitPoints<TNumber>>, System.IEquatable<Cubusky.Stats.Rpg.HitPoints.Revive<TNumber>>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_.TNumber'></a>

`TNumber`

Implements <em>Cubusky.BuildingBlocks.IOperation&lt;</em>[Cubusky\.Stats\.Rpg\.HitPoints&lt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\.Revive\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>')<em>&gt;</em>, [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[Cubusky\.Stats\.Rpg\.HitPoints\.Revive&lt;](README.md#Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\.Revive\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\.Revive\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\.Revive\<TNumber\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_.Revive(TNumber)'></a>

## ❤️ Revive\(TNumber\) Constructor

Sets dead hit points to a positive value\.

```csharp
public Revive(TNumber Value);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_.Revive(TNumber).Value'></a>

`Value` [TNumber](README.md#Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\.Revive\<TNumber\>\.TNumber')

The positive hit points value to set when reviving\.

</details>


<details>
<summary>Properties</summary>


<a name='Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_.Value'></a>

## ❤️ Revive\<TNumber\>\.Value Property

The positive hit points value to set when reviving\.

```csharp
public TNumber Value { get; init; }
```

#### Property Value
[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\.Revive\<TNumber\>\.TNumber')

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_.Callback(Cubusky.Stats.Rpg.HitPoints_TNumber_,Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_,Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster)'></a>

## ❤️ Revive\<TNumber\>\.Callback\(HitPoints\<TNumber\>, Revive\<TNumber\>, Broadcaster\) Method

Applies this revival and broadcasts the operation\.

```csharp
public static void Callback(Cubusky.Stats.Rpg.HitPoints<TNumber> hitPoints, in Cubusky.Stats.Rpg.HitPoints.Revive<TNumber> revive, Cubusky.Stats.Rpg.HitPoints<TNumber>.Broadcaster broadcaster);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_.Callback(Cubusky.Stats.Rpg.HitPoints_TNumber_,Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_,Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster).hitPoints'></a>

`hitPoints` [Cubusky\.Stats\.Rpg\.HitPoints&lt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\.Revive\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>')

The hit points to update\.

<a name='Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_.Callback(Cubusky.Stats.Rpg.HitPoints_TNumber_,Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_,Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster).revive'></a>

`revive` [Cubusky\.Stats\.Rpg\.HitPoints\.Revive&lt;](README.md#Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\.Revive\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\.Revive\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_ 'Cubusky\.Stats\.Rpg\.HitPoints\.Revive\<TNumber\>')

The requested revival\.

<a name='Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_.Callback(Cubusky.Stats.Rpg.HitPoints_TNumber_,Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_,Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster).broadcaster'></a>

`broadcaster` [Cubusky\.Stats\.Rpg\.HitPoints\.Broadcaster&lt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Broadcaster')[TNumber](README.md#Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.HitPoints\.Revive\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.HitPoints_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.HitPoints\<TNumber\>\.Broadcaster')

The broadcaster used to publish the operation\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
[Value](README.md#Cubusky.Stats.Rpg.HitPoints.Revive_TNumber_.Value 'Cubusky\.Stats\.Rpg\.HitPoints\.Revive\<TNumber\>\.Value') is negative\.


</details>

<a name='Cubusky.Stats.Rpg.Level'></a>

## 🔝 Cubusky\.Stats\.Rpg\.Level Namespace
### Structs

<a name='Cubusky.Stats.Rpg.Level.Decrease_TInteger_'></a>

## 🔝 Decrease\<TInteger\> Struct

Subtracts levels down to the stat's minimum\.

```csharp
public readonly record struct Decrease<TInteger> : Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Level<TInteger>>, System.IEquatable<Cubusky.Stats.Rpg.Level.Decrease<TInteger>>
    where TInteger : System.Numerics.IBinaryInteger<TInteger>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Level.Decrease_TInteger_.TInteger'></a>

`TInteger`

Implements <em>Cubusky.BuildingBlocks.IOperation&lt;</em>[Cubusky\.Stats\.Rpg\.Level&lt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_ 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>')[TInteger](README.md#Cubusky.Stats.Rpg.Level.Decrease_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\.Decrease\<TInteger\>\.TInteger')[&gt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_ 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>')<em>&gt;</em>, [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[Cubusky\.Stats\.Rpg\.Level\.Decrease&lt;](README.md#Cubusky.Stats.Rpg.Level.Decrease_TInteger_ 'Cubusky\.Stats\.Rpg\.Level\.Decrease\<TInteger\>')[TInteger](README.md#Cubusky.Stats.Rpg.Level.Decrease_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\.Decrease\<TInteger\>\.TInteger')[&gt;](README.md#Cubusky.Stats.Rpg.Level.Decrease_TInteger_ 'Cubusky\.Stats\.Rpg\.Level\.Decrease\<TInteger\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Level.Decrease_TInteger_.Decrease(TInteger)'></a>

## 🔝 Decrease\(TInteger\) Constructor

Subtracts levels down to the stat's minimum\.

```csharp
public Decrease(TInteger Value);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Level.Decrease_TInteger_.Decrease(TInteger).Value'></a>

`Value` [TInteger](README.md#Cubusky.Stats.Rpg.Level.Decrease_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\.Decrease\<TInteger\>\.TInteger')

The positive number of levels to decrease\.

</details>


<details>
<summary>Properties</summary>


<a name='Cubusky.Stats.Rpg.Level.Decrease_TInteger_.Value'></a>

## 🔝 Decrease\<TInteger\>\.Value Property

The positive number of levels to decrease\.

```csharp
public TInteger Value { get; init; }
```

#### Property Value
[TInteger](README.md#Cubusky.Stats.Rpg.Level.Decrease_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\.Decrease\<TInteger\>\.TInteger')

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Level.Decrease_TInteger_.Callback(Cubusky.Stats.Rpg.Level_TInteger_,Cubusky.Stats.Rpg.Level.Decrease_TInteger_,Cubusky.Stats.Rpg.Level_TInteger_.Broadcaster)'></a>

## 🔝 Decrease\<TInteger\>\.Callback\(Level\<TInteger\>, Decrease\<TInteger\>, Broadcaster\) Method

Applies this decrease and broadcasts the operation\.

```csharp
public static void Callback(Cubusky.Stats.Rpg.Level<TInteger> level, in Cubusky.Stats.Rpg.Level.Decrease<TInteger> decrease, Cubusky.Stats.Rpg.Level<TInteger>.Broadcaster broadcaster);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Level.Decrease_TInteger_.Callback(Cubusky.Stats.Rpg.Level_TInteger_,Cubusky.Stats.Rpg.Level.Decrease_TInteger_,Cubusky.Stats.Rpg.Level_TInteger_.Broadcaster).level'></a>

`level` [Cubusky\.Stats\.Rpg\.Level&lt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_ 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>')[TInteger](README.md#Cubusky.Stats.Rpg.Level.Decrease_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\.Decrease\<TInteger\>\.TInteger')[&gt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_ 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>')

The level to update\.

<a name='Cubusky.Stats.Rpg.Level.Decrease_TInteger_.Callback(Cubusky.Stats.Rpg.Level_TInteger_,Cubusky.Stats.Rpg.Level.Decrease_TInteger_,Cubusky.Stats.Rpg.Level_TInteger_.Broadcaster).decrease'></a>

`decrease` [Cubusky\.Stats\.Rpg\.Level\.Decrease&lt;](README.md#Cubusky.Stats.Rpg.Level.Decrease_TInteger_ 'Cubusky\.Stats\.Rpg\.Level\.Decrease\<TInteger\>')[TInteger](README.md#Cubusky.Stats.Rpg.Level.Decrease_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\.Decrease\<TInteger\>\.TInteger')[&gt;](README.md#Cubusky.Stats.Rpg.Level.Decrease_TInteger_ 'Cubusky\.Stats\.Rpg\.Level\.Decrease\<TInteger\>')

The requested decrease\.

<a name='Cubusky.Stats.Rpg.Level.Decrease_TInteger_.Callback(Cubusky.Stats.Rpg.Level_TInteger_,Cubusky.Stats.Rpg.Level.Decrease_TInteger_,Cubusky.Stats.Rpg.Level_TInteger_.Broadcaster).broadcaster'></a>

`broadcaster` [Cubusky\.Stats\.Rpg\.Level\.Broadcaster&lt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_.Broadcaster 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.Broadcaster')[TInteger](README.md#Cubusky.Stats.Rpg.Level.Decrease_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\.Decrease\<TInteger\>\.TInteger')[&gt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_.Broadcaster 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.Broadcaster')

The broadcaster used to publish the operation\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
[Value](README.md#Cubusky.Stats.Rpg.Level.Decrease_TInteger_.Value 'Cubusky\.Stats\.Rpg\.Level\.Decrease\<TInteger\>\.Value') is negative\.


</details>

<a name='Cubusky.Stats.Rpg.Level.Increase_TInteger_'></a>

## 🔝 Increase\<TInteger\> Struct

Adds levels up to the stat's maximum\.

```csharp
public readonly record struct Increase<TInteger> : Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Level<TInteger>>, System.IEquatable<Cubusky.Stats.Rpg.Level.Increase<TInteger>>
    where TInteger : System.Numerics.IBinaryInteger<TInteger>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Level.Increase_TInteger_.TInteger'></a>

`TInteger`

Implements <em>Cubusky.BuildingBlocks.IOperation&lt;</em>[Cubusky\.Stats\.Rpg\.Level&lt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_ 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>')[TInteger](README.md#Cubusky.Stats.Rpg.Level.Increase_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\.Increase\<TInteger\>\.TInteger')[&gt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_ 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>')<em>&gt;</em>, [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[Cubusky\.Stats\.Rpg\.Level\.Increase&lt;](README.md#Cubusky.Stats.Rpg.Level.Increase_TInteger_ 'Cubusky\.Stats\.Rpg\.Level\.Increase\<TInteger\>')[TInteger](README.md#Cubusky.Stats.Rpg.Level.Increase_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\.Increase\<TInteger\>\.TInteger')[&gt;](README.md#Cubusky.Stats.Rpg.Level.Increase_TInteger_ 'Cubusky\.Stats\.Rpg\.Level\.Increase\<TInteger\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Level.Increase_TInteger_.Increase(TInteger)'></a>

## 🔝 Increase\(TInteger\) Constructor

Adds levels up to the stat's maximum\.

```csharp
public Increase(TInteger Value);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Level.Increase_TInteger_.Increase(TInteger).Value'></a>

`Value` [TInteger](README.md#Cubusky.Stats.Rpg.Level.Increase_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\.Increase\<TInteger\>\.TInteger')

The positive number of levels to increase\.

</details>


<details>
<summary>Properties</summary>


<a name='Cubusky.Stats.Rpg.Level.Increase_TInteger_.Value'></a>

## 🔝 Increase\<TInteger\>\.Value Property

The positive number of levels to increase\.

```csharp
public TInteger Value { get; init; }
```

#### Property Value
[TInteger](README.md#Cubusky.Stats.Rpg.Level.Increase_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\.Increase\<TInteger\>\.TInteger')

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Level.Increase_TInteger_.Callback(Cubusky.Stats.Rpg.Level_TInteger_,Cubusky.Stats.Rpg.Level.Increase_TInteger_,Cubusky.Stats.Rpg.Level_TInteger_.Broadcaster)'></a>

## 🔝 Increase\<TInteger\>\.Callback\(Level\<TInteger\>, Increase\<TInteger\>, Broadcaster\) Method

Applies this increase and broadcasts the operation\.

```csharp
public static void Callback(Cubusky.Stats.Rpg.Level<TInteger> level, in Cubusky.Stats.Rpg.Level.Increase<TInteger> increase, Cubusky.Stats.Rpg.Level<TInteger>.Broadcaster broadcaster);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Level.Increase_TInteger_.Callback(Cubusky.Stats.Rpg.Level_TInteger_,Cubusky.Stats.Rpg.Level.Increase_TInteger_,Cubusky.Stats.Rpg.Level_TInteger_.Broadcaster).level'></a>

`level` [Cubusky\.Stats\.Rpg\.Level&lt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_ 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>')[TInteger](README.md#Cubusky.Stats.Rpg.Level.Increase_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\.Increase\<TInteger\>\.TInteger')[&gt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_ 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>')

The level to update\.

<a name='Cubusky.Stats.Rpg.Level.Increase_TInteger_.Callback(Cubusky.Stats.Rpg.Level_TInteger_,Cubusky.Stats.Rpg.Level.Increase_TInteger_,Cubusky.Stats.Rpg.Level_TInteger_.Broadcaster).increase'></a>

`increase` [Cubusky\.Stats\.Rpg\.Level\.Increase&lt;](README.md#Cubusky.Stats.Rpg.Level.Increase_TInteger_ 'Cubusky\.Stats\.Rpg\.Level\.Increase\<TInteger\>')[TInteger](README.md#Cubusky.Stats.Rpg.Level.Increase_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\.Increase\<TInteger\>\.TInteger')[&gt;](README.md#Cubusky.Stats.Rpg.Level.Increase_TInteger_ 'Cubusky\.Stats\.Rpg\.Level\.Increase\<TInteger\>')

The requested increase\.

<a name='Cubusky.Stats.Rpg.Level.Increase_TInteger_.Callback(Cubusky.Stats.Rpg.Level_TInteger_,Cubusky.Stats.Rpg.Level.Increase_TInteger_,Cubusky.Stats.Rpg.Level_TInteger_.Broadcaster).broadcaster'></a>

`broadcaster` [Cubusky\.Stats\.Rpg\.Level\.Broadcaster&lt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_.Broadcaster 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.Broadcaster')[TInteger](README.md#Cubusky.Stats.Rpg.Level.Increase_TInteger_.TInteger 'Cubusky\.Stats\.Rpg\.Level\.Increase\<TInteger\>\.TInteger')[&gt;](README.md#Cubusky.Stats.Rpg.Level_TInteger_.Broadcaster 'Cubusky\.Stats\.Rpg\.Level\<TInteger\>\.Broadcaster')

The broadcaster used to publish the operation\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
[Value](README.md#Cubusky.Stats.Rpg.Level.Increase_TInteger_.Value 'Cubusky\.Stats\.Rpg\.Level\.Increase\<TInteger\>\.Value') is negative\.


</details>

<a name='Cubusky.Stats.Rpg.ManaPoints'></a>

## 🌀 Cubusky\.Stats\.Rpg\.ManaPoints Namespace
### Structs

<a name='Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_'></a>

## 🌀 Consume\<TNumber\> Struct

Subtracts mana points down to the stat's minimum\.

```csharp
public readonly record struct Consume<TNumber> : Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.ManaPoints<TNumber>>, System.IEquatable<Cubusky.Stats.Rpg.ManaPoints.Consume<TNumber>>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_.TNumber'></a>

`TNumber`

Implements <em>Cubusky.BuildingBlocks.IOperation&lt;</em>[Cubusky\.Stats\.Rpg\.ManaPoints&lt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\.Consume\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>')<em>&gt;</em>, [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[Cubusky\.Stats\.Rpg\.ManaPoints\.Consume&lt;](README.md#Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_ 'Cubusky\.Stats\.Rpg\.ManaPoints\.Consume\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\.Consume\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_ 'Cubusky\.Stats\.Rpg\.ManaPoints\.Consume\<TNumber\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_.Consume(TNumber)'></a>

## 🌀 Consume\(TNumber\) Constructor

Subtracts mana points down to the stat's minimum\.

```csharp
public Consume(TNumber Value);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_.Consume(TNumber).Value'></a>

`Value` [TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\.Consume\<TNumber\>\.TNumber')

The positive amount of mana points to consume\.

</details>


<details>
<summary>Properties</summary>


<a name='Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_.Value'></a>

## 🌀 Consume\<TNumber\>\.Value Property

The positive amount of mana points to consume\.

```csharp
public TNumber Value { get; init; }
```

#### Property Value
[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\.Consume\<TNumber\>\.TNumber')

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_.Callback(Cubusky.Stats.Rpg.ManaPoints_TNumber_,Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_,Cubusky.Stats.Rpg.ManaPoints_TNumber_.Broadcaster)'></a>

## 🌀 Consume\<TNumber\>\.Callback\(ManaPoints\<TNumber\>, Consume\<TNumber\>, Broadcaster\) Method

Applies this consumption and broadcasts the operation\.

```csharp
public static void Callback(Cubusky.Stats.Rpg.ManaPoints<TNumber> manaPoints, in Cubusky.Stats.Rpg.ManaPoints.Consume<TNumber> consume, Cubusky.Stats.Rpg.ManaPoints<TNumber>.Broadcaster broadcaster);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_.Callback(Cubusky.Stats.Rpg.ManaPoints_TNumber_,Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_,Cubusky.Stats.Rpg.ManaPoints_TNumber_.Broadcaster).manaPoints'></a>

`manaPoints` [Cubusky\.Stats\.Rpg\.ManaPoints&lt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\.Consume\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>')

The mana points to update\.

<a name='Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_.Callback(Cubusky.Stats.Rpg.ManaPoints_TNumber_,Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_,Cubusky.Stats.Rpg.ManaPoints_TNumber_.Broadcaster).consume'></a>

`consume` [Cubusky\.Stats\.Rpg\.ManaPoints\.Consume&lt;](README.md#Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_ 'Cubusky\.Stats\.Rpg\.ManaPoints\.Consume\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\.Consume\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_ 'Cubusky\.Stats\.Rpg\.ManaPoints\.Consume\<TNumber\>')

The requested amount to consume\.

<a name='Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_.Callback(Cubusky.Stats.Rpg.ManaPoints_TNumber_,Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_,Cubusky.Stats.Rpg.ManaPoints_TNumber_.Broadcaster).broadcaster'></a>

`broadcaster` [Cubusky\.Stats\.Rpg\.ManaPoints\.Broadcaster&lt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Broadcaster')[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\.Consume\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Broadcaster')

The broadcaster used to publish the operation\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
[Value](README.md#Cubusky.Stats.Rpg.ManaPoints.Consume_TNumber_.Value 'Cubusky\.Stats\.Rpg\.ManaPoints\.Consume\<TNumber\>\.Value') is negative\.


</details>

<a name='Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_'></a>

## 🌀 Recover\<TNumber\> Struct

Adds mana points up to the stat's maximum\.

```csharp
public readonly record struct Recover<TNumber> : Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.ManaPoints<TNumber>>, System.IEquatable<Cubusky.Stats.Rpg.ManaPoints.Recover<TNumber>>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_.TNumber'></a>

`TNumber`

Implements <em>Cubusky.BuildingBlocks.IOperation&lt;</em>[Cubusky\.Stats\.Rpg\.ManaPoints&lt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\.Recover\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>')<em>&gt;</em>, [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[Cubusky\.Stats\.Rpg\.ManaPoints\.Recover&lt;](README.md#Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_ 'Cubusky\.Stats\.Rpg\.ManaPoints\.Recover\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\.Recover\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_ 'Cubusky\.Stats\.Rpg\.ManaPoints\.Recover\<TNumber\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_.Recover(TNumber,bool)'></a>

## 🌀 Recover\(TNumber, bool\) Constructor

Adds mana points up to the stat's maximum\.

```csharp
public Recover(TNumber Value, bool FromDepletion=false);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_.Recover(TNumber,bool).Value'></a>

`Value` [TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\.Recover\<TNumber\>\.TNumber')

The positive amount of mana points to recover\.

<a name='Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_.Recover(TNumber,bool).FromDepletion'></a>

`FromDepletion` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether recovery can restore mana from a depleted state\.

</details>


<details>
<summary>Properties</summary>


<a name='Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_.FromDepletion'></a>

## 🌀 Recover\<TNumber\>\.FromDepletion Property

Whether recovery can restore mana from a depleted state\.

```csharp
public bool FromDepletion { get; init; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_.Value'></a>

## 🌀 Recover\<TNumber\>\.Value Property

The positive amount of mana points to recover\.

```csharp
public TNumber Value { get; init; }
```

#### Property Value
[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\.Recover\<TNumber\>\.TNumber')

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_.Callback(Cubusky.Stats.Rpg.ManaPoints_TNumber_,Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_,Cubusky.Stats.Rpg.ManaPoints_TNumber_.Broadcaster)'></a>

## 🌀 Recover\<TNumber\>\.Callback\(ManaPoints\<TNumber\>, Recover\<TNumber\>, Broadcaster\) Method

Applies this recovery and broadcasts the operation\.

```csharp
public static void Callback(Cubusky.Stats.Rpg.ManaPoints<TNumber> manaPoints, in Cubusky.Stats.Rpg.ManaPoints.Recover<TNumber> recover, Cubusky.Stats.Rpg.ManaPoints<TNumber>.Broadcaster broadcaster);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_.Callback(Cubusky.Stats.Rpg.ManaPoints_TNumber_,Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_,Cubusky.Stats.Rpg.ManaPoints_TNumber_.Broadcaster).manaPoints'></a>

`manaPoints` [Cubusky\.Stats\.Rpg\.ManaPoints&lt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\.Recover\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_ 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>')

The mana points to update\.

<a name='Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_.Callback(Cubusky.Stats.Rpg.ManaPoints_TNumber_,Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_,Cubusky.Stats.Rpg.ManaPoints_TNumber_.Broadcaster).recover'></a>

`recover` [Cubusky\.Stats\.Rpg\.ManaPoints\.Recover&lt;](README.md#Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_ 'Cubusky\.Stats\.Rpg\.ManaPoints\.Recover\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\.Recover\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_ 'Cubusky\.Stats\.Rpg\.ManaPoints\.Recover\<TNumber\>')

The requested recovery\.

<a name='Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_.Callback(Cubusky.Stats.Rpg.ManaPoints_TNumber_,Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_,Cubusky.Stats.Rpg.ManaPoints_TNumber_.Broadcaster).broadcaster'></a>

`broadcaster` [Cubusky\.Stats\.Rpg\.ManaPoints\.Broadcaster&lt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Broadcaster')[TNumber](README.md#Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.ManaPoints\.Recover\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.ManaPoints_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.ManaPoints\<TNumber\>\.Broadcaster')

The broadcaster used to publish the operation\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
[Value](README.md#Cubusky.Stats.Rpg.ManaPoints.Recover_TNumber_.Value 'Cubusky\.Stats\.Rpg\.ManaPoints\.Recover\<TNumber\>\.Value') is negative\.


</details>

<a name='Cubusky.Stats.Rpg.Stamina'></a>

## ⚡ Cubusky\.Stats\.Rpg\.Stamina Namespace
### Structs

<a name='Cubusky.Stats.Rpg.Stamina.Consume_TNumber_'></a>

## ⚡ Consume\<TNumber\> Struct

Subtracts stamina down to the stat's minimum\.

```csharp
public readonly record struct Consume<TNumber> : Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Stamina<TNumber>>, System.IEquatable<Cubusky.Stats.Rpg.Stamina.Consume<TNumber>>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Stamina.Consume_TNumber_.TNumber'></a>

`TNumber`

Implements <em>Cubusky.BuildingBlocks.IOperation&lt;</em>[Cubusky\.Stats\.Rpg\.Stamina&lt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_ 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Stamina.Consume_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\.Consume\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_ 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>')<em>&gt;</em>, [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[Cubusky\.Stats\.Rpg\.Stamina\.Consume&lt;](README.md#Cubusky.Stats.Rpg.Stamina.Consume_TNumber_ 'Cubusky\.Stats\.Rpg\.Stamina\.Consume\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Stamina.Consume_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\.Consume\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Stamina.Consume_TNumber_ 'Cubusky\.Stats\.Rpg\.Stamina\.Consume\<TNumber\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Stamina.Consume_TNumber_.Consume(TNumber)'></a>

## ⚡ Consume\(TNumber\) Constructor

Subtracts stamina down to the stat's minimum\.

```csharp
public Consume(TNumber Value);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Stamina.Consume_TNumber_.Consume(TNumber).Value'></a>

`Value` [TNumber](README.md#Cubusky.Stats.Rpg.Stamina.Consume_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\.Consume\<TNumber\>\.TNumber')

The positive amount of stamina to consume\.

</details>


<details>
<summary>Properties</summary>


<a name='Cubusky.Stats.Rpg.Stamina.Consume_TNumber_.Value'></a>

## ⚡ Consume\<TNumber\>\.Value Property

The positive amount of stamina to consume\.

```csharp
public TNumber Value { get; init; }
```

#### Property Value
[TNumber](README.md#Cubusky.Stats.Rpg.Stamina.Consume_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\.Consume\<TNumber\>\.TNumber')

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Stamina.Consume_TNumber_.Callback(Cubusky.Stats.Rpg.Stamina_TNumber_,Cubusky.Stats.Rpg.Stamina.Consume_TNumber_,Cubusky.Stats.Rpg.Stamina_TNumber_.Broadcaster)'></a>

## ⚡ Consume\<TNumber\>\.Callback\(Stamina\<TNumber\>, Consume\<TNumber\>, Broadcaster\) Method

Applies this consumption and broadcasts the operation\.

```csharp
public static void Callback(Cubusky.Stats.Rpg.Stamina<TNumber> stamina, in Cubusky.Stats.Rpg.Stamina.Consume<TNumber> consume, Cubusky.Stats.Rpg.Stamina<TNumber>.Broadcaster broadcaster);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Stamina.Consume_TNumber_.Callback(Cubusky.Stats.Rpg.Stamina_TNumber_,Cubusky.Stats.Rpg.Stamina.Consume_TNumber_,Cubusky.Stats.Rpg.Stamina_TNumber_.Broadcaster).stamina'></a>

`stamina` [Cubusky\.Stats\.Rpg\.Stamina&lt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_ 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Stamina.Consume_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\.Consume\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_ 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>')

The stamina to update\.

<a name='Cubusky.Stats.Rpg.Stamina.Consume_TNumber_.Callback(Cubusky.Stats.Rpg.Stamina_TNumber_,Cubusky.Stats.Rpg.Stamina.Consume_TNumber_,Cubusky.Stats.Rpg.Stamina_TNumber_.Broadcaster).consume'></a>

`consume` [Cubusky\.Stats\.Rpg\.Stamina\.Consume&lt;](README.md#Cubusky.Stats.Rpg.Stamina.Consume_TNumber_ 'Cubusky\.Stats\.Rpg\.Stamina\.Consume\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Stamina.Consume_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\.Consume\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Stamina.Consume_TNumber_ 'Cubusky\.Stats\.Rpg\.Stamina\.Consume\<TNumber\>')

The requested amount to consume\.

<a name='Cubusky.Stats.Rpg.Stamina.Consume_TNumber_.Callback(Cubusky.Stats.Rpg.Stamina_TNumber_,Cubusky.Stats.Rpg.Stamina.Consume_TNumber_,Cubusky.Stats.Rpg.Stamina_TNumber_.Broadcaster).broadcaster'></a>

`broadcaster` [Cubusky\.Stats\.Rpg\.Stamina\.Broadcaster&lt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Broadcaster')[TNumber](README.md#Cubusky.Stats.Rpg.Stamina.Consume_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\.Consume\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Broadcaster')

The broadcaster used to publish the operation\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
[Value](README.md#Cubusky.Stats.Rpg.Stamina.Consume_TNumber_.Value 'Cubusky\.Stats\.Rpg\.Stamina\.Consume\<TNumber\>\.Value') is negative\.


</details>

<a name='Cubusky.Stats.Rpg.Stamina.Recover_TNumber_'></a>

## ⚡ Recover\<TNumber\> Struct

Adds stamina up to the stat's maximum\.

```csharp
public readonly record struct Recover<TNumber> : Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Stamina<TNumber>>, System.IEquatable<Cubusky.Stats.Rpg.Stamina.Recover<TNumber>>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Stamina.Recover_TNumber_.TNumber'></a>

`TNumber`

Implements <em>Cubusky.BuildingBlocks.IOperation&lt;</em>[Cubusky\.Stats\.Rpg\.Stamina&lt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_ 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Stamina.Recover_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\.Recover\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_ 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>')<em>&gt;</em>, [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[Cubusky\.Stats\.Rpg\.Stamina\.Recover&lt;](README.md#Cubusky.Stats.Rpg.Stamina.Recover_TNumber_ 'Cubusky\.Stats\.Rpg\.Stamina\.Recover\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Stamina.Recover_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\.Recover\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Stamina.Recover_TNumber_ 'Cubusky\.Stats\.Rpg\.Stamina\.Recover\<TNumber\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Stamina.Recover_TNumber_.Recover(TNumber,bool)'></a>

## ⚡ Recover\(TNumber, bool\) Constructor

Adds stamina up to the stat's maximum\.

```csharp
public Recover(TNumber Value, bool FromExhaustion=false);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Stamina.Recover_TNumber_.Recover(TNumber,bool).Value'></a>

`Value` [TNumber](README.md#Cubusky.Stats.Rpg.Stamina.Recover_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\.Recover\<TNumber\>\.TNumber')

The positive amount of stamina to recover\.

<a name='Cubusky.Stats.Rpg.Stamina.Recover_TNumber_.Recover(TNumber,bool).FromExhaustion'></a>

`FromExhaustion` [System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

Whether recovery can restore stamina from an exhausted state\.

</details>


<details>
<summary>Properties</summary>


<a name='Cubusky.Stats.Rpg.Stamina.Recover_TNumber_.FromExhaustion'></a>

## ⚡ Recover\<TNumber\>\.FromExhaustion Property

Whether recovery can restore stamina from an exhausted state\.

```csharp
public bool FromExhaustion { get; init; }
```

#### Property Value
[System\.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System\.Boolean')

<a name='Cubusky.Stats.Rpg.Stamina.Recover_TNumber_.Value'></a>

## ⚡ Recover\<TNumber\>\.Value Property

The positive amount of stamina to recover\.

```csharp
public TNumber Value { get; init; }
```

#### Property Value
[TNumber](README.md#Cubusky.Stats.Rpg.Stamina.Recover_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\.Recover\<TNumber\>\.TNumber')

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Stamina.Recover_TNumber_.Callback(Cubusky.Stats.Rpg.Stamina_TNumber_,Cubusky.Stats.Rpg.Stamina.Recover_TNumber_,Cubusky.Stats.Rpg.Stamina_TNumber_.Broadcaster)'></a>

## ⚡ Recover\<TNumber\>\.Callback\(Stamina\<TNumber\>, Recover\<TNumber\>, Broadcaster\) Method

Applies this recovery and broadcasts the operation\.

```csharp
public static void Callback(Cubusky.Stats.Rpg.Stamina<TNumber> stamina, in Cubusky.Stats.Rpg.Stamina.Recover<TNumber> recover, Cubusky.Stats.Rpg.Stamina<TNumber>.Broadcaster broadcaster);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Stamina.Recover_TNumber_.Callback(Cubusky.Stats.Rpg.Stamina_TNumber_,Cubusky.Stats.Rpg.Stamina.Recover_TNumber_,Cubusky.Stats.Rpg.Stamina_TNumber_.Broadcaster).stamina'></a>

`stamina` [Cubusky\.Stats\.Rpg\.Stamina&lt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_ 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Stamina.Recover_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\.Recover\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_ 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>')

The stamina to update\.

<a name='Cubusky.Stats.Rpg.Stamina.Recover_TNumber_.Callback(Cubusky.Stats.Rpg.Stamina_TNumber_,Cubusky.Stats.Rpg.Stamina.Recover_TNumber_,Cubusky.Stats.Rpg.Stamina_TNumber_.Broadcaster).recover'></a>

`recover` [Cubusky\.Stats\.Rpg\.Stamina\.Recover&lt;](README.md#Cubusky.Stats.Rpg.Stamina.Recover_TNumber_ 'Cubusky\.Stats\.Rpg\.Stamina\.Recover\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Stamina.Recover_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\.Recover\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Stamina.Recover_TNumber_ 'Cubusky\.Stats\.Rpg\.Stamina\.Recover\<TNumber\>')

The requested recovery\.

<a name='Cubusky.Stats.Rpg.Stamina.Recover_TNumber_.Callback(Cubusky.Stats.Rpg.Stamina_TNumber_,Cubusky.Stats.Rpg.Stamina.Recover_TNumber_,Cubusky.Stats.Rpg.Stamina_TNumber_.Broadcaster).broadcaster'></a>

`broadcaster` [Cubusky\.Stats\.Rpg\.Stamina\.Broadcaster&lt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Broadcaster')[TNumber](README.md#Cubusky.Stats.Rpg.Stamina.Recover_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Stamina\.Recover\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Stamina_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.Stamina\<TNumber\>\.Broadcaster')

The broadcaster used to publish the operation\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
[Value](README.md#Cubusky.Stats.Rpg.Stamina.Recover_TNumber_.Value 'Cubusky\.Stats\.Rpg\.Stamina\.Recover\<TNumber\>\.Value') is negative\.


</details>

<a name='Cubusky.Stats.Rpg.Weight'></a>

## 🪨 Cubusky\.Stats\.Rpg\.Weight Namespace
### Structs

<a name='Cubusky.Stats.Rpg.Weight.Decrease_TNumber_'></a>

## 🪨 Decrease\<TNumber\> Struct

Subtracts weight down to the stat's minimum\.

```csharp
public readonly record struct Decrease<TNumber> : Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Weight<TNumber>>, System.IEquatable<Cubusky.Stats.Rpg.Weight.Decrease<TNumber>>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Weight.Decrease_TNumber_.TNumber'></a>

`TNumber`

Implements <em>Cubusky.BuildingBlocks.IOperation&lt;</em>[Cubusky\.Stats\.Rpg\.Weight&lt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_ 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Weight.Decrease_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\.Decrease\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_ 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>')<em>&gt;</em>, [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[Cubusky\.Stats\.Rpg\.Weight\.Decrease&lt;](README.md#Cubusky.Stats.Rpg.Weight.Decrease_TNumber_ 'Cubusky\.Stats\.Rpg\.Weight\.Decrease\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Weight.Decrease_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\.Decrease\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Weight.Decrease_TNumber_ 'Cubusky\.Stats\.Rpg\.Weight\.Decrease\<TNumber\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Weight.Decrease_TNumber_.Decrease(TNumber)'></a>

## 🪨 Decrease\(TNumber\) Constructor

Subtracts weight down to the stat's minimum\.

```csharp
public Decrease(TNumber Value);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Weight.Decrease_TNumber_.Decrease(TNumber).Value'></a>

`Value` [TNumber](README.md#Cubusky.Stats.Rpg.Weight.Decrease_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\.Decrease\<TNumber\>\.TNumber')

The positive amount of weight to decrease\.

</details>


<details>
<summary>Properties</summary>


<a name='Cubusky.Stats.Rpg.Weight.Decrease_TNumber_.Value'></a>

## 🪨 Decrease\<TNumber\>\.Value Property

The positive amount of weight to decrease\.

```csharp
public TNumber Value { get; init; }
```

#### Property Value
[TNumber](README.md#Cubusky.Stats.Rpg.Weight.Decrease_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\.Decrease\<TNumber\>\.TNumber')

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Weight.Decrease_TNumber_.Callback(Cubusky.Stats.Rpg.Weight_TNumber_,Cubusky.Stats.Rpg.Weight.Decrease_TNumber_,Cubusky.Stats.Rpg.Weight_TNumber_.Broadcaster)'></a>

## 🪨 Decrease\<TNumber\>\.Callback\(Weight\<TNumber\>, Decrease\<TNumber\>, Broadcaster\) Method

Applies this decrease and broadcasts the operation\.

```csharp
public static void Callback(Cubusky.Stats.Rpg.Weight<TNumber> weight, in Cubusky.Stats.Rpg.Weight.Decrease<TNumber> decrease, Cubusky.Stats.Rpg.Weight<TNumber>.Broadcaster broadcaster);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Weight.Decrease_TNumber_.Callback(Cubusky.Stats.Rpg.Weight_TNumber_,Cubusky.Stats.Rpg.Weight.Decrease_TNumber_,Cubusky.Stats.Rpg.Weight_TNumber_.Broadcaster).weight'></a>

`weight` [Cubusky\.Stats\.Rpg\.Weight&lt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_ 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Weight.Decrease_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\.Decrease\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_ 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>')

The weight to update\.

<a name='Cubusky.Stats.Rpg.Weight.Decrease_TNumber_.Callback(Cubusky.Stats.Rpg.Weight_TNumber_,Cubusky.Stats.Rpg.Weight.Decrease_TNumber_,Cubusky.Stats.Rpg.Weight_TNumber_.Broadcaster).decrease'></a>

`decrease` [Cubusky\.Stats\.Rpg\.Weight\.Decrease&lt;](README.md#Cubusky.Stats.Rpg.Weight.Decrease_TNumber_ 'Cubusky\.Stats\.Rpg\.Weight\.Decrease\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Weight.Decrease_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\.Decrease\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Weight.Decrease_TNumber_ 'Cubusky\.Stats\.Rpg\.Weight\.Decrease\<TNumber\>')

The requested decrease\.

<a name='Cubusky.Stats.Rpg.Weight.Decrease_TNumber_.Callback(Cubusky.Stats.Rpg.Weight_TNumber_,Cubusky.Stats.Rpg.Weight.Decrease_TNumber_,Cubusky.Stats.Rpg.Weight_TNumber_.Broadcaster).broadcaster'></a>

`broadcaster` [Cubusky\.Stats\.Rpg\.Weight\.Broadcaster&lt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.Broadcaster')[TNumber](README.md#Cubusky.Stats.Rpg.Weight.Decrease_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\.Decrease\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.Broadcaster')

The broadcaster used to publish the operation\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
[Value](README.md#Cubusky.Stats.Rpg.Weight.Decrease_TNumber_.Value 'Cubusky\.Stats\.Rpg\.Weight\.Decrease\<TNumber\>\.Value') is negative\.


</details>

<a name='Cubusky.Stats.Rpg.Weight.Increase_TNumber_'></a>

## 🪨 Increase\<TNumber\> Struct

Adds weight up to the stat's maximum\.

```csharp
public readonly record struct Increase<TNumber> : Cubusky.BuildingBlocks.IOperation<Cubusky.Stats.Rpg.Weight<TNumber>>, System.IEquatable<Cubusky.Stats.Rpg.Weight.Increase<TNumber>>
    where TNumber : System.Numerics.INumberBase<TNumber>
```

<details>
<summary>Type details</summary>

#### Type parameters

<a name='Cubusky.Stats.Rpg.Weight.Increase_TNumber_.TNumber'></a>

`TNumber`

Implements <em>Cubusky.BuildingBlocks.IOperation&lt;</em>[Cubusky\.Stats\.Rpg\.Weight&lt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_ 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Weight.Increase_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\.Increase\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_ 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>')<em>&gt;</em>, [System\.IEquatable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')[Cubusky\.Stats\.Rpg\.Weight\.Increase&lt;](README.md#Cubusky.Stats.Rpg.Weight.Increase_TNumber_ 'Cubusky\.Stats\.Rpg\.Weight\.Increase\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Weight.Increase_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\.Increase\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Weight.Increase_TNumber_ 'Cubusky\.Stats\.Rpg\.Weight\.Increase\<TNumber\>')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.iequatable-1 'System\.IEquatable\`1')

</details>


<details>
<summary>Constructors</summary>


<a name='Cubusky.Stats.Rpg.Weight.Increase_TNumber_.Increase(TNumber)'></a>

## 🪨 Increase\(TNumber\) Constructor

Adds weight up to the stat's maximum\.

```csharp
public Increase(TNumber Value);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Weight.Increase_TNumber_.Increase(TNumber).Value'></a>

`Value` [TNumber](README.md#Cubusky.Stats.Rpg.Weight.Increase_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\.Increase\<TNumber\>\.TNumber')

The positive amount of weight to add\.

</details>


<details>
<summary>Properties</summary>


<a name='Cubusky.Stats.Rpg.Weight.Increase_TNumber_.Value'></a>

## 🪨 Increase\<TNumber\>\.Value Property

The positive amount of weight to add\.

```csharp
public TNumber Value { get; init; }
```

#### Property Value
[TNumber](README.md#Cubusky.Stats.Rpg.Weight.Increase_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\.Increase\<TNumber\>\.TNumber')

</details>


<details>
<summary>Methods</summary>


<a name='Cubusky.Stats.Rpg.Weight.Increase_TNumber_.Callback(Cubusky.Stats.Rpg.Weight_TNumber_,Cubusky.Stats.Rpg.Weight.Increase_TNumber_,Cubusky.Stats.Rpg.Weight_TNumber_.Broadcaster)'></a>

## 🪨 Increase\<TNumber\>\.Callback\(Weight\<TNumber\>, Increase\<TNumber\>, Broadcaster\) Method

Applies this increase and broadcasts the operation\.

```csharp
public static void Callback(Cubusky.Stats.Rpg.Weight<TNumber> weight, in Cubusky.Stats.Rpg.Weight.Increase<TNumber> increase, Cubusky.Stats.Rpg.Weight<TNumber>.Broadcaster broadcaster);
```
#### Parameters

<a name='Cubusky.Stats.Rpg.Weight.Increase_TNumber_.Callback(Cubusky.Stats.Rpg.Weight_TNumber_,Cubusky.Stats.Rpg.Weight.Increase_TNumber_,Cubusky.Stats.Rpg.Weight_TNumber_.Broadcaster).weight'></a>

`weight` [Cubusky\.Stats\.Rpg\.Weight&lt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_ 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Weight.Increase_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\.Increase\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_ 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>')

The weight to update\.

<a name='Cubusky.Stats.Rpg.Weight.Increase_TNumber_.Callback(Cubusky.Stats.Rpg.Weight_TNumber_,Cubusky.Stats.Rpg.Weight.Increase_TNumber_,Cubusky.Stats.Rpg.Weight_TNumber_.Broadcaster).increase'></a>

`increase` [Cubusky\.Stats\.Rpg\.Weight\.Increase&lt;](README.md#Cubusky.Stats.Rpg.Weight.Increase_TNumber_ 'Cubusky\.Stats\.Rpg\.Weight\.Increase\<TNumber\>')[TNumber](README.md#Cubusky.Stats.Rpg.Weight.Increase_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\.Increase\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Weight.Increase_TNumber_ 'Cubusky\.Stats\.Rpg\.Weight\.Increase\<TNumber\>')

The requested increase\.

<a name='Cubusky.Stats.Rpg.Weight.Increase_TNumber_.Callback(Cubusky.Stats.Rpg.Weight_TNumber_,Cubusky.Stats.Rpg.Weight.Increase_TNumber_,Cubusky.Stats.Rpg.Weight_TNumber_.Broadcaster).broadcaster'></a>

`broadcaster` [Cubusky\.Stats\.Rpg\.Weight\.Broadcaster&lt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.Broadcaster')[TNumber](README.md#Cubusky.Stats.Rpg.Weight.Increase_TNumber_.TNumber 'Cubusky\.Stats\.Rpg\.Weight\.Increase\<TNumber\>\.TNumber')[&gt;](README.md#Cubusky.Stats.Rpg.Weight_TNumber_.Broadcaster 'Cubusky\.Stats\.Rpg\.Weight\<TNumber\>\.Broadcaster')

The broadcaster used to publish the operation\.

#### Exceptions

[System\.ArgumentOutOfRangeException](https://learn.microsoft.com/en-us/dotnet/api/system.argumentoutofrangeexception 'System\.ArgumentOutOfRangeException')  
[Value](README.md#Cubusky.Stats.Rpg.Weight.Increase_TNumber_.Value 'Cubusky\.Stats\.Rpg\.Weight\.Increase\<TNumber\>\.Value') is negative\.

</details>
