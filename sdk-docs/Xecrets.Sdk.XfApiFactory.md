#### [Xecrets.Sdk](index.md 'index')
### [Xecrets.Sdk](Xecrets.Sdk.md 'Xecrets.Sdk')

## XfApiFactory Class

Create an [IXfApi](Xecrets.Sdk.Abstractions.md#Xecrets.Sdk.Abstractions.IXfApi 'Xecrets.Sdk.Abstractions.IXfApi') instance.

```csharp
public class XfApiFactory : Xecrets.Sdk.Abstractions.IXfApiFactory
```

Inheritance [System.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System.Object') → XfApiFactory

Implements [IXfApiFactory](Xecrets.Sdk.Abstractions.md#Xecrets.Sdk.Abstractions.IXfApiFactory 'Xecrets.Sdk.Abstractions.IXfApiFactory')
### Constructors

<a name='Xecrets.Sdk.XfApiFactory.XfApiFactory(string,System.Func_bool_,string,string,ReactiveUI.Primitives.Concurrency.ISequencer,ReactiveUI.Primitives.Concurrency.ISequencer)'></a>

## XfApiFactory(string, Func<bool>, string, string, ISequencer, ISequencer) Constructor

Create an [IXfApi](Xecrets.Sdk.Abstractions.md#Xecrets.Sdk.Abstractions.IXfApi 'Xecrets.Sdk.Abstractions.IXfApi') instance.

```csharp
public XfApiFactory(string license, System.Func<bool> debugCli, string workFolder, string crashLogName, ReactiveUI.Primitives.Concurrency.ISequencer taskpoolScheduler, ReactiveUI.Primitives.Concurrency.ISequencer mainthreadScheduler);
```
#### Parameters

<a name='Xecrets.Sdk.XfApiFactory.XfApiFactory(string,System.Func_bool_,string,string,ReactiveUI.Primitives.Concurrency.ISequencer,ReactiveUI.Primitives.Concurrency.ISequencer).license'></a>

`license` [System.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System.String')

A Xecrets license string to provide for a ready built version of XecretsCli.

<a name='Xecrets.Sdk.XfApiFactory.XfApiFactory(string,System.Func_bool_,string,string,ReactiveUI.Primitives.Concurrency.ISequencer,ReactiveUI.Primitives.Concurrency.ISequencer).debugCli'></a>

`debugCli` [System.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System.Func`1')[System.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System.Func`1')

Set to [true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool') to cause the command line to stop on a breakpoint and
            enable attaching a debugger. (Windows only)

<a name='Xecrets.Sdk.XfApiFactory.XfApiFactory(string,System.Func_bool_,string,string,ReactiveUI.Primitives.Concurrency.ISequencer,ReactiveUI.Primitives.Concurrency.ISequencer).workFolder'></a>

`workFolder` [System.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System.String')

A folder where the command line can write logs and settings.

<a name='Xecrets.Sdk.XfApiFactory.XfApiFactory(string,System.Func_bool_,string,string,ReactiveUI.Primitives.Concurrency.ISequencer,ReactiveUI.Primitives.Concurrency.ISequencer).crashLogName'></a>

`crashLogName` [System.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System.String')

The file name where command line can write a crash log on non-zero return
            status.

<a name='Xecrets.Sdk.XfApiFactory.XfApiFactory(string,System.Func_bool_,string,string,ReactiveUI.Primitives.Concurrency.ISequencer,ReactiveUI.Primitives.Concurrency.ISequencer).taskpoolScheduler'></a>

`taskpoolScheduler` [ReactiveUI.Primitives.Concurrency.ISequencer](https://learn.microsoft.com/en-us/dotnet/api/reactiveui.primitives.concurrency.isequencer 'ReactiveUI.Primitives.Concurrency.ISequencer')

An [ReactiveUI.Primitives.Concurrency.ISequencer](https://learn.microsoft.com/en-us/dotnet/api/reactiveui.primitives.concurrency.isequencer 'ReactiveUI.Primitives.Concurrency.ISequencer') instance to schedule work on the
            taskpool.

<a name='Xecrets.Sdk.XfApiFactory.XfApiFactory(string,System.Func_bool_,string,string,ReactiveUI.Primitives.Concurrency.ISequencer,ReactiveUI.Primitives.Concurrency.ISequencer).mainthreadScheduler'></a>

`mainthreadScheduler` [ReactiveUI.Primitives.Concurrency.ISequencer](https://learn.microsoft.com/en-us/dotnet/api/reactiveui.primitives.concurrency.isequencer 'ReactiveUI.Primitives.Concurrency.ISequencer')

An [ReactiveUI.Primitives.Concurrency.ISequencer](https://learn.microsoft.com/en-us/dotnet/api/reactiveui.primitives.concurrency.isequencer 'ReactiveUI.Primitives.Concurrency.ISequencer') instance to schedule work on the main (GUI)
            thread.
### Properties

<a name='Xecrets.Sdk.XfApiFactory.AnsiCodePage'></a>

## XfApiFactory.AnsiCodePage Property

Gets the ANSI code page that the command line decodes text without a byte order mark that is not UTF-8 in,
such as one chosen to test text in other code pages. By default the one of the current culture, or 0 for
Windows-1252 if the culture has none.

```csharp
public System.Func<int> AnsiCodePage { get; init; }
```

#### Property Value
[System.Func&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System.Func`1')[System.Int32](https://learn.microsoft.com/en-us/dotnet/api/system.int32 'System.Int32')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.func-1 'System.Func`1')
### Methods

<a name='Xecrets.Sdk.XfApiFactory.Create(System.Nullable_bool_,System.Threading.CancellationToken)'></a>

## XfApiFactory.Create(Nullable<bool>, CancellationToken) Method

Create an [IXfApi](Xecrets.Sdk.Abstractions.md#Xecrets.Sdk.Abstractions.IXfApi 'Xecrets.Sdk.Abstractions.IXfApi') instance with an optional cli debugging override.

```csharp
public Xecrets.Sdk.Abstractions.IXfApi Create(System.Nullable<bool> debugOverride, System.Threading.CancellationToken ct);
```
#### Parameters

<a name='Xecrets.Sdk.XfApiFactory.Create(System.Nullable_bool_,System.Threading.CancellationToken).debugOverride'></a>

`debugOverride` [System.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System.Nullable`1')[System.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System.Boolean')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System.Nullable`1')

Override the global debug cli flag if non-null.

<a name='Xecrets.Sdk.XfApiFactory.Create(System.Nullable_bool_,System.Threading.CancellationToken).ct'></a>

`ct` [System.Threading.CancellationToken](https://learn.microsoft.com/en-us/dotnet/api/system.threading.cancellationtoken 'System.Threading.CancellationToken')

A cancellation token to cancel any long running operation.

Implements [Create(Nullable&lt;bool&gt;, CancellationToken)](Xecrets.Sdk.Abstractions.md#Xecrets.Sdk.Abstractions.IXfApiFactory.Create(System.Nullable_bool_,System.Threading.CancellationToken) 'Xecrets.Sdk.Abstractions.IXfApiFactory.Create(System.Nullable<bool>, System.Threading.CancellationToken)')

#### Returns
[IXfApi](Xecrets.Sdk.Abstractions.md#Xecrets.Sdk.Abstractions.IXfApi 'Xecrets.Sdk.Abstractions.IXfApi')  
An [IXfApi](Xecrets.Sdk.Abstractions.md#Xecrets.Sdk.Abstractions.IXfApi 'Xecrets.Sdk.Abstractions.IXfApi') instance.

<a name='Xecrets.Sdk.XfApiFactory.Safe()'></a>

## XfApiFactory.Safe() Method

Create an [IXfApi](Xecrets.Sdk.Abstractions.md#Xecrets.Sdk.Abstractions.IXfApi 'Xecrets.Sdk.Abstractions.IXfApi') instance with safe defaults.

```csharp
public static Xecrets.Sdk.Abstractions.IXfApi Safe();
```

#### Returns
[IXfApi](Xecrets.Sdk.Abstractions.md#Xecrets.Sdk.Abstractions.IXfApi 'Xecrets.Sdk.Abstractions.IXfApi')  
An instance of [IXfApi](Xecrets.Sdk.Abstractions.md#Xecrets.Sdk.Abstractions.IXfApi 'Xecrets.Sdk.Abstractions.IXfApi') ready to use.

### Remarks
Should normally not be used when using Axantum ready built command line tool binaries, as no license is
provided. Another option to provide the license is to place it in a text file next to the executable.

<a name='Xecrets.Sdk.XfApiFactory.Start()'></a>

## XfApiFactory.Start() Method

Create an [IXfStart](Xecrets.Sdk.Abstractions.md#Xecrets.Sdk.Abstractions.IXfStart 'Xecrets.Sdk.Abstractions.IXfStart') instance providing startup information for the application.

```csharp
public static Xecrets.Sdk.Abstractions.IXfStart Start();
```

#### Returns
[IXfStart](Xecrets.Sdk.Abstractions.md#Xecrets.Sdk.Abstractions.IXfStart 'Xecrets.Sdk.Abstractions.IXfStart')  
An IStart instance.