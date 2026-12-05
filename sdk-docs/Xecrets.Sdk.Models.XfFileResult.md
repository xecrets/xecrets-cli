#### [Xecrets.Sdk](index.md 'index')
### [Xecrets.Sdk.Models](Xecrets.Sdk.Models.md 'Xecrets.Sdk.Models')

## XfFileResult Class

Instatiate a new instance of XfFileResult

```csharp
public class XfFileResult
```

Inheritance [System.Object](https://learn.microsoft.com/en-us/dotnet/api/system.object 'System.Object') → XfFileResult

### Remarks
If the operation was not successful, the reason for the failure should be implied by the context.
### Constructors

<a name='Xecrets.Sdk.Models.XfFileResult.XfFileResult(string,string,bool)'></a>

## XfFileResult(string, string, bool) Constructor

Instatiate a new instance of XfFileResult

```csharp
public XfFileResult(string? fileName, string? originalFileName, bool success);
```
#### Parameters

<a name='Xecrets.Sdk.Models.XfFileResult.XfFileResult(string,string,bool).fileName'></a>

`fileName` [System.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System.String')

The subject file name.

<a name='Xecrets.Sdk.Models.XfFileResult.XfFileResult(string,string,bool).originalFileName'></a>

`originalFileName` [System.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System.String')

The original file name, when relevant after decryption

<a name='Xecrets.Sdk.Models.XfFileResult.XfFileResult(string,string,bool).success'></a>

`success` [System.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System.Boolean')

A [System.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System.Boolean') indicating if the operation on the file was successful or not.

### Remarks
If the operation was not successful, the reason for the failure should be implied by the context.
### Properties

<a name='Xecrets.Sdk.Models.XfFileResult.ByteOrderMark'></a>

## XfFileResult.ByteOrderMark Property

[true](https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool 'https://docs.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/bool') if text in [Value](Xecrets.Sdk.Models.XfFileResult.md#Xecrets.Sdk.Models.XfFileResult.Value 'Xecrets.Sdk.Models.XfFileResult.Value') started with a byte order mark before it was converted to
            UTF-8.

```csharp
public bool ByteOrderMark { get; init; }
```

#### Property Value
[System.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System.Boolean')

<a name='Xecrets.Sdk.Models.XfFileResult.Charset'></a>

## XfFileResult.Charset Property

The charset that text in [Value](Xecrets.Sdk.Models.XfFileResult.md#Xecrets.Sdk.Models.XfFileResult.Value 'Xecrets.Sdk.Models.XfFileResult.Value') was detected to be in before it was converted to UTF-8, otherwise
"".

```csharp
public string Charset { get; init; }
```

#### Property Value
[System.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System.String')

<a name='Xecrets.Sdk.Models.XfFileResult.ContentType'></a>

## XfFileResult.ContentType Property

The MIME content type of the content in [Value](Xecrets.Sdk.Models.XfFileResult.md#Xecrets.Sdk.Models.XfFileResult.Value 'Xecrets.Sdk.Models.XfFileResult.Value'), if the file was decrypted to memory, otherwise "".

```csharp
public string ContentType { get; init; }
```

#### Property Value
[System.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System.String')

<a name='Xecrets.Sdk.Models.XfFileResult.FileName'></a>

## XfFileResult.FileName Property

The subject file name.

```csharp
public string FileName { get; }
```

#### Property Value
[System.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System.String')

<a name='Xecrets.Sdk.Models.XfFileResult.InMemoryType'></a>

## XfFileResult.InMemoryType Property

The type of the content in [Value](Xecrets.Sdk.Models.XfFileResult.md#Xecrets.Sdk.Models.XfFileResult.Value 'Xecrets.Sdk.Models.XfFileResult.Value'), if the file was decrypted to memory instead of to a file.

```csharp
public System.Nullable<Xecrets.Sdk.Models.XfInMemoryType> InMemoryType { get; init; }
```

#### Property Value
[System.Nullable&lt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System.Nullable`1')[XfInMemoryType](Xecrets.Sdk.Models.XfInMemoryType.md 'Xecrets.Sdk.Models.XfInMemoryType')[&gt;](https://learn.microsoft.com/en-us/dotnet/api/system.nullable-1 'System.Nullable`1')

<a name='Xecrets.Sdk.Models.XfFileResult.OriginalFileName'></a>

## XfFileResult.OriginalFileName Property

The original file name, when relevant after decryption

```csharp
public string OriginalFileName { get; }
```

#### Property Value
[System.String](https://learn.microsoft.com/en-us/dotnet/api/system.string 'System.String')

<a name='Xecrets.Sdk.Models.XfFileResult.Size'></a>

## XfFileResult.Size Property

The size in bytes of the content in [Value](Xecrets.Sdk.Models.XfFileResult.md#Xecrets.Sdk.Models.XfFileResult.Value 'Xecrets.Sdk.Models.XfFileResult.Value') as it was decrypted, before any conversion to UTF-8.

```csharp
public long Size { get; init; }
```

#### Property Value
[System.Int64](https://learn.microsoft.com/en-us/dotnet/api/system.int64 'System.Int64')

<a name='Xecrets.Sdk.Models.XfFileResult.Success'></a>

## XfFileResult.Success Property

A [System.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System.Boolean') indicating if the operation on the file was successful or not.

```csharp
public bool Success { get; }
```

#### Property Value
[System.Boolean](https://learn.microsoft.com/en-us/dotnet/api/system.boolean 'System.Boolean')

<a name='Xecrets.Sdk.Models.XfFileResult.Value'></a>

## XfFileResult.Value Property

The file content, if any, as a byte array.

```csharp
public byte[] Value { get; init; }
```

#### Property Value
[System.Byte](https://learn.microsoft.com/en-us/dotnet/api/system.byte 'System.Byte')[[]](https://learn.microsoft.com/en-us/dotnet/api/system.array 'System.Array')