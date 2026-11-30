<!-- frozen: 20261130-2035-source-scan-readers, Gate 2 -->

# C1 - RepoPaths glob source reader

Producer: T1. Consumers: T1 (`FailureIsSurfacedTests`), T2 (the `PlaceVertex` scan).

Markdown fallback: the member is a static method on an existing static class, which no C# interface form can declare. Declarations only.

## Home of the declaration

The declaration lives in the source tree at `src/DungeonMaster.Tests/App/Theme/RepoPaths.cs`, on the existing `public static class RepoPaths` in namespace `DungeonMaster.Tests.App.Theme`. Consumers call it there; nobody re-declares it.

## Operation

```csharp
public static IReadOnlyList<(string Path, string Text)> ReadAppSources(string searchPattern);
```

- `searchPattern` - non-null; a `Directory.EnumerateFiles` search pattern, for example `"*.cs"` or `"*ViewModel.cs"`.
- Return - non-null, never empty. One element per file in exactly the population and order that `RepoPaths.AppSourceFiles(searchPattern)` returns for the same pattern: every match under `RepoPaths.AppRoot`, recursively, excluding any path containing a `obj` or `bin` directory segment, ordered by `StringComparer.Ordinal` on the path.
  - `Path` - the absolute path, as `AppSourceFiles` returns it. Non-null.
  - `Text` - the file's content as `File.ReadAllText(Path)` returns it. Non-null, and never null-or-whitespace (see errors).

## Errors

All failures surface as `System.InvalidOperationException`, thrown synchronously from the call itself (the result is materialised; nothing is deferred to enumeration).

| Case | Condition | Message must contain |
|---|---|---|
| E1 empty glob | the pattern matches no file under `RepoPaths.AppRoot` (after the `obj`/`bin` exclusion) | the `searchPattern` value, and the `RepoPaths.AppRoot` path |
| E2 empty file | at least one matched file's text satisfies `string.IsNullOrWhiteSpace` (a zero-byte file, or one holding only whitespace) | the full `Path` of every such matched file |

E1 is checked before any file is read. No other exception type is part of this contract except those the file system raises on its own for an unreadable path (`IOException`, `UnauthorizedAccessException`), which propagate unchanged.

## Guarantees consumers may rely on

- A call that returns has read at least one file, and every file it returns holds non-whitespace text. A consumer therefore needs no count or non-emptiness guard of its own over the returned list.
- Calls are independent and side-effect free; the same pattern in the same tree returns the same list.
- `RepoPaths.AppSourceFiles` is unchanged by this contract: it still returns an empty list on no match and does not read files.
