<!-- frozen: 20261130-1632-test-coverage-rows, Gate 2 -->

# C1 - Handler-registration validation seam

Markdown fallback: a C# static member cannot be declared without a body, so the declarations are
given as signatures only. This is the session's only production-code change.

## Owner and home

- Declared in the source tree at `src/DungeonMaster.Application/DependencyInjection.cs`, inside the
  existing `public static class ApplicationServiceCollectionExtensions` (namespace
  `DungeonMaster.Application`). Owning task: T1.
- Consumer: T2, from `src/DungeonMaster.Tests/Application/Common/Dispatch/ApplicationServiceRegistrationTests.cs`,
  through the existing `[assembly: InternalsVisibleTo("DungeonMaster.Tests")]` at
  `src/DungeonMaster.Application/AssemblyInfo.cs:3` (6008052). No consumer re-declares the member.
  No other assembly can reach it, and none needs to.

## Declarations

```csharp
// UNCHANGED public entry point: same name, same single parameter, same return type, same
// accessibility, same XML documentation block as at 6008052 (DependencyInjection.cs:84-93).
public static void ValidateHandlerRegistrations(IServiceProvider serviceProvider);

// NEW internal overload. The scan list is a parameter instead of the private ScannedTypes.
internal static void ValidateHandlerRegistrations(
	IServiceProvider serviceProvider,
	IReadOnlyList<Type> scannedTypes);
```

- Parameter names are exactly `serviceProvider` and `scannedTypes`. Neither is nullable.
- Return type `void` on both. No new type, field, property or public/protected member is added
  anywhere in the Application assembly; the private `ScannedTypes` property keeps its declaration.

## Semantics

- **Delegation.** The public overload performs no check of its own beyond what the internal
  overload performs: it calls the internal overload with its own `serviceProvider` and the private
  `ScannedTypes` list, and nothing else. Its observable behaviour (which types are checked, the
  exception type, the message text, the order of the problems in the message) is the behaviour at
  6008052.
- **Scan population.** The internal overload checks exactly the types in `scannedTypes`, in list
  order, and no other type; it never reads `ScannedTypes`. Its loop over the request types is the
  single statement `foreach (var requestType in scannedTypes)`.
- **Checks.** For each type, in order: a type implementing no request marker is skipped; a type
  implementing more than one marker contributes the exact string `MarkerViolationFor(type)` returns
  to the problem list and gets no handler check; any other type contributes the handler-count
  message of 6008052 (`"{Name} has {n} registered handlers of type {HandlerTypeName}; exactly one
  is required."`) when its registered handler count is not 1. The problem list is added to only
  through the statement `problems.Add(markerViolation);` for the marker check, as at 6008052.

## Errors

- `ArgumentNullException` with `ParamName == "serviceProvider"` when `serviceProvider` is null, on
  both overloads (unchanged for the public one).
- `ArgumentNullException` with `ParamName == "scannedTypes"` when `scannedTypes` is null (internal
  overload only; the public one never passes null).
- `InvalidOperationException` when the problem list is non-empty, message
  `"Handler registration validation failed:" + Environment.NewLine + string.Join(Environment.NewLine, problems)`,
  exactly as at 6008052 (`DependencyInjection.cs:130-134`). Nothing is thrown when the list is empty.

## Ordering and guarantees

- The internal overload resolves handlers only from `serviceProvider` (`GetServices`), never from a
  container of its own; it neither registers nor mutates anything.
- An empty `scannedTypes` list throws nothing.
