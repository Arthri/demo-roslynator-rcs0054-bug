# demo-roslynator-rcs0054-bug

Minimal reproduction of Roslynator [RCS0054](https://josefpihrt.github.io/docs/roslynator/analyzers/RCS0054) (Fix formatting of a call chain) on raw string literals.

[`Program.cs`](Program.cs) calls `ReplaceLineEndings` directly after the closing quotes of:

1. a raw string literal delimited by 3 quotes
2. a raw string literal delimited by 4 quotes

## Reproduce

Requires the .NET 10 SDK.

```sh
dotnet build --no-incremental
```

The build reports RCS0054 for both literals:

```
Program.cs(2,5): warning RCS0054: Fix formatting of a call chain
Program.cs(8,5): warning RCS0054: Fix formatting of a call chain
```

To run the program:

```sh
dotnet run
```
