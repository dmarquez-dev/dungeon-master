<!-- source: sir-sdlc disciplines/backend.md -->

---
name: backend
description: Language-agnostic server-side conventions - layering, error handling, dependency injection, logging, async discipline, configuration
---

# Backend discipline

Rules are binding. Where one conflicts with a frozen contract, the contract wins.

## Layering and boundaries

- A layer may depend inward only. Nothing in the domain layer imports from transport, persistence, or presentation.
- Types that cross a boundary are declared at that boundary. A persistence type must not appear in a transport signature.
- A module exposes behavior, not its internal state. Public mutable fields are not an interface.

## Error handling

- Distinguish expected failure from defect. Expected failure is a value the caller must handle; a defect terminates the operation.
- Never swallow an error to keep a code path quiet. If it is genuinely ignorable, say why in a comment at the catch site.
- An error crossing a boundary is translated to that boundary's vocabulary. Internal failure detail does not leak outward.
- Include the operation and its inputs in the failure, never a secret or a credential.

## Dependency injection

- Dependencies are declared in the constructor and are immutable thereafter.
- A type resolves nothing at runtime from a global container. Service location hides the dependency graph the constructor would have shown.
- Lifetime is declared where the dependency is registered, not inferred at the call site.

## Logging

- Log at boundaries and at decisions, not at every step. A log line per statement is noise that hides the one line that mattered.
- A log message states what happened and the identifiers needed to find it again. It does not restate the code.
- Never log a secret, a credential, or an entire request body.

## Async discipline

- Async is contagious at the boundary it starts from. Do not block on an asynchronous call to satisfy a synchronous signature; change the signature.
- Every asynchronous operation crossing a process boundary carries a cancellation mechanism and a timeout.
- Concurrent work whose results are all required is awaited together, not sequentially in a loop.

## Configuration

- Configuration is read once, at startup, into a typed shape, and validated there. A missing or malformed value fails startup, not the first request that needs it.
- No secret is committed. A default that works locally must not be a working default anywhere else.
- Behavior differing by environment is a declared configuration value, never a branch on an environment name.

<!-- source: ../dm-conventions/backend/dotnet-format.md -->

# .NET Format

> C# code style, naming, and formatting rules.
> For ASP.NET Core best practices, see [dotnet-guidelines.md](dotnet-guidelines.md).
> For domain-level patterns, see [backend-conventions.md](backend-conventions.md).

---

## Table of Contents

1. [Naming](#1-naming)
2. [File Organization](#2-file-organization)
3. [Parameter Formatting](#3-parameter-formatting)
4. [Control Flow Braces](#4-control-flow-braces)
5. [Blank Lines Within Method Bodies](#5-blank-lines-within-method-bodies)
6. [Inheritance, Interfaces, and Generic Constraints](#6-inheritance-interfaces-and-generic-constraints)
7. [Lambda Expressions](#7-lambda-expressions)
8. [Method Chaining](#8-method-chaining)
9. [XML Documentation Comments](#9-xml-documentation-comments)
10. [CQRS in C#](#10-cqrs-in-c)
11. [Domain Building Blocks in C#](#11-domain-building-blocks-in-c)
12. [Testing in C#](#12-testing-in-c)

---

## 1. Naming

| Element | Convention | Example |
|---------|-----------|---------|
| Namespace | PascalCase, matches folder structure | `{Project}.Application.Features.Users.Commands.RegisterUser` |
| Class / Record | PascalCase | `RegisterUserCommand` |
| Interface | `I` prefix + PascalCase | `IUserRepository` |
| Method | PascalCase | `FindByEmail()` |
| Property | PascalCase | `CreatedAt` |
| Private field | `_camelCase` | `_userRepository` |
| Parameter | camelCase | `cancellationToken` |
| Constant | PascalCase | `MaxLoginAttempts` |
| Enum member | PascalCase | `ClientType.Confidential` |

### Lambda Variable Names

Use descriptive names in lambda expressions — never single-letter variables.

```csharp
// Incorrect
users.Where(u => u.IsActive)

// Correct
users.Where(user => user.IsActive)
```

---

## 2. File Organization

- One type per file (class, record, interface, enum)
- File name matches the type name exactly: `RegisterUserCommand.cs`
- Folder structure mirrors the namespace hierarchy

---

## 3. Parameter Formatting

### Primary Constructors

Use primary constructors where supported. They are preferred for classes, records, and any type where they apply.

**Primary constructor parameters**: always one per line, regardless of count. Primary constructors are structural type declarations and benefit from vertical clarity at any arity.

**Regular (body) constructor and method parameters**: one per line when there are 2 or more; inline when exactly 1. Regular constructors and methods are implementation — the 2+ threshold avoids noise for simple single-argument signatures.

```csharp
// Primary constructor — always wrap, even with 1 param
public class DomainException(
	string message)
		: Exception(message);

// Primary constructor — always wrap
public sealed class RegisterUserCommandHandler(
	IUserRepository userRepository,
	IPasswordHasher passwordHasher)
		: ICommandHandler<RegisterUserCommand, Guid>
{
}

// Regular constructor, 1 param — inline
public Email(string value)
{
	Value = value.ToLowerInvariant();
}

// Regular constructor, 2+ params — wrap
public User(
	Email email,
	string username,
	HashedPassword password,
	string displayName)
{
	Email = email;
	Username = username;
}

// Method, 1 parameter — inline
public async Task InvokeAsync(HttpContext context)
{
}

// Method, 2+ parameters — wrap
public async Task<Result<Guid>> HandleAsync(
	RegisterUserCommand command,
	CancellationToken cancellationToken)
{
}

// Expression-body, 1 parameter — inline
public static Result<T> Failure(Error error) =>
	Failure([error]);

// Expression-body, 2+ parameters — wrap (and the 2+ argument call in the body wraps too)
private static Error Conflict(
	string code,
	string description) =>
		new(
			code,
			description,
			ErrorType.Conflict);
```

### Method Call Arguments

The 2+ parameter wrapping rule applies at call sites as well — not just method and constructor declarations. Any method call or object construction invoked with 2 or more arguments wraps each argument onto its own line.

```csharp
// 1 argument — inline
var wrapper = Activator.CreateInstance(wrapperType);

// 2+ arguments — wrap, at any call site
var wrapperType = typeof(CommandHandlerWrapper<,>)
	.MakeGenericType(
		commandType,
		typeof(TResult));

var error = new Error(
	failure.PropertyName,
	failure.ErrorMessage,
	ErrorType.Validation);

var user = new User(
	email,
	username,
	password);
```

---

## 4. Control Flow Braces

All control flow statements (`if`, `else`, `for`, `foreach`, `while`, `do`, `using`, `lock`) must use full brace notation `{ }`, even when the body is a single statement. Never omit braces.

```csharp
// Incorrect
if (errors.Count > 0)
	return Result<TResult>.Failure(errors);

foreach (var item in items)
	Process(item);

// Correct
if (errors.Count > 0)
{
	return Result<TResult>.Failure(errors);
}

foreach (var item in items)
{
	Process(item);
}
```

---

## 5. Blank Lines Within Method Bodies

Blank lines separate logical groups within a method body. The rule is based on complexity and relatedness of consecutive statements.

**No blank line** between consecutive statements when both are single-line and the second directly uses or immediately follows from the first.

**Add a blank line** before a statement when any of the following is true:
- The preceding statement spans multiple lines due to method chaining or 2+ wrapped arguments
- The current statement is not directly related to the preceding one

The examples below are the body of the strongly typed command wrapper from [§ 10](#dispatcher).

```csharp
// Correct — related single-line statements stay together; no blank between them
var next = pipeline;
pipeline = () =>
	behavior.HandleAsync(
		typedCommand,
		next,
		cancellationToken);

// Correct — blank line after every multi-line statement; blank line between unrelated steps
var typedCommand = (TCommand)command;

var handler = serviceProvider.GetRequiredService<ICommandHandler<TCommand, TResult>>();

var behaviors = serviceProvider
	.GetServices<IPipelineBehavior<TCommand, Result<TResult>>>()
	.Reverse()
	.ToList();

Func<Task<Result<TResult>>> pipeline = () =>
	handler.HandleAsync(
		typedCommand,
		cancellationToken);

foreach (var behavior in behaviors)
{
	var next = pipeline;
	pipeline = () =>
		behavior.HandleAsync(
			typedCommand,
			next,
			cancellationToken);
}

return pipeline();
```

---

## 6. Inheritance, Interfaces, and Generic Constraints

Base classes, interface implementations, and `where` clauses each go on their own line. Each successive element type gets **+1 tab** of indentation from the previous element type that is present. Indentation is cumulative and relative — absent element types do not consume a level.

**Element types in declaration order:**

1. **Declaration** (type name) — base indentation (0 tabs)
2. **Parameters** — +1 tab from declaration
3. **Inheritance / interfaces** (`: BaseClass, IFoo`) — +1 tab from previous element
4. **`where` clauses** — +1 tab from previous element

```csharp
// All elements present: params(+1), inheritance(+2), where(+3)
public class TestClass(
	IService service,
	IOtherService otherService)
		: BaseClass, ITestClass<T>
			where T : class
{
}

// Params(+1) + inheritance(+2), no where clause
public record TestCommand(
	string Param1,
	ICollection<int> Param2)
		: ICommand<Guid>;

// Params(+1) only
public record TestRecord(
	int Param1,
	string Param2);

// No params — where(+1) directly after declaration
public class OtherClass<T>
	where T : class
{
}

// Params(+1), no inheritance, where(+2)
public class AnotherClass<T>(
	IService service)
		where T : class
{
}
```

**Summary:**

| Element | Indentation | Rule |
|---------|-------------|------|
| Primary constructor parameters | +1 tab from declaration | Always one per line |
| Regular constructor / method parameters | +1 tab from declaration | One per line when 2+; inline when exactly 1 |
| Base class / interfaces | +1 tab from previous element | New line |
| `where` clauses | +1 tab from previous element | New line |

---

## 7. Lambda Expressions

Everything after `=>` goes on a new line, indented one level.

```csharp
// Single-line body
var activeUsers = users
	.Where(user =>
		user.IsActive)
	.ToList();

// Multi-line body
var result = items
	.Select(item =>
		new ItemDto
		{
			Id = item.Id,
			Name = item.Name
		})
	.ToList();

// Expression-bodied members
public string FullName =>
	$"{FirstName} {LastName}";

public bool IsExpired =>
	ExpiresAt < DateTimeOffset.UtcNow;
```

---

## 8. Method Chaining

Each chained call goes on its own line, indented one level from the initial target.

```csharp
// LINQ chains
var results = dbContext.Users
	.Where(user =>
		user.IsActive)
	.OrderBy(user =>
		user.CreatedAt)
	.Select(user =>
		new UserDto
		{
			Id = user.Id,
			Email = user.Email
		})
	.ToListAsync(cancellationToken);

// Builder / fluent API chains
services
	.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
	.AddCookie(options =>
	{
		options.HttpOnly = true;
		options.SecurePolicy = CookieSecurePolicy.Always;
	});

// FluentValidation chains
RuleFor(command =>
	command.Email)
	.NotEmpty()
	.EmailAddress()
	.MaximumLength(256);

// String / general chains
var normalized = input
	.Trim()
	.ToLowerInvariant()
	.Replace(" ", "-");
```

---

## 9. XML Documentation Comments

All public types, members, and parameters must have XML documentation comments.

**Rules:**
- Tag descriptions go on a **new line**, indented with **two tabs** from the `///` marker
- All descriptions are complete sentences ending with a period
- Multi-sentence descriptions are allowed; each sentence ends with a period
- **Line breaks occur only at sentence boundaries.** Never break a sentence across multiple `///` lines. Each new `///` continuation line begins a new sentence.

```csharp
/// <summary>
///		Represents a user account in the system.
/// </summary>
public class User
	: AuditableEntity
{
}

/// <summary>
///		Base exception for domain rule violations.
/// </summary>
/// <param name="message">
///		Description of the domain rule that was violated.
/// </param>
public class DomainException(
	string message)
		: Exception(message);

/// <summary>
///		Handles the <see cref="RegisterUserCommand"/> by creating a new user account.
///		Returns a conflict result if the email or username is already in use.
/// </summary>
/// <param name="command">
///		The command containing the registration details.
/// </param>
/// <param name="cancellationToken">
///		Token used to cancel the operation.
/// </param>
public async Task<Result<RegisterUserResponse>> HandleAsync(
	RegisterUserCommand command,
	CancellationToken cancellationToken)
{
}
```

---

## 10. CQRS in C#

### Command

Commands are records with positional properties. A command implements `ICommand<TResult>`, and its handler always returns `Result<TResult>`.

```csharp
public record RegisterUserCommand(
	string Email,
	string Username,
	string Password,
	string DisplayName)
		: ICommand<Guid>;
```

### Query

Queries are records with positional properties. A query implements `IQuery<TResult>`, and its handler returns the DTO directly — no result wrapper. A single-record query declares a nullable DTO and returns `null` when the record does not exist; the endpoint maps `null` to a 404 ProblemDetails response (see [dotnet-guidelines.md § 9.4](dotnet-guidelines.md#94-map-errors-to-problemdetails)).

```csharp
public record GetUserProfileQuery(
	Guid UserId)
		: IQuery<UserProfileDto?>;
```

### Handler

Handlers are sealed classes with a primary constructor. Command handlers return `Result<T>`; query handlers return the DTO directly.

```csharp
// Command handler
public sealed class RegisterUserCommandHandler(
	IUserRepository userRepository,
	IPasswordHasher passwordHasher)
		: ICommandHandler<RegisterUserCommand, Guid>
{
	/// <summary>
	///		Handles the <see cref="RegisterUserCommand"/> by creating a new user account.
	/// </summary>
	/// <param name="command">
	///		The command containing the registration details.
	/// </param>
	/// <param name="cancellationToken">
	///		Token used to cancel the operation.
	/// </param>
	public async Task<Result<Guid>> HandleAsync(
		RegisterUserCommand command,
		CancellationToken cancellationToken)
	{
		// ...
	}
}

// Query handler
public sealed class GetUserProfileQueryHandler(
	IUserRepository userRepository)
		: IQueryHandler<GetUserProfileQuery, UserProfileDto?>
{
	/// <summary>
	///		Handles the <see cref="GetUserProfileQuery"/> by returning the user's profile, or null when the user does not exist.
	/// </summary>
	/// <param name="query">
	///		The query identifying the user to retrieve.
	/// </param>
	/// <param name="cancellationToken">
	///		Token used to cancel the operation.
	/// </param>
	public async Task<UserProfileDto?> HandleAsync(
		GetUserProfileQuery query,
		CancellationToken cancellationToken)
	{
		// ...
	}
}
```

### Validator

Validators are sealed classes that extend `AbstractValidator<TCommand>`. Rules use method chaining. Lambda variable names are descriptive (matches the field name, lowercased).

```csharp
public sealed class RegisterUserCommandValidator
	: AbstractValidator<RegisterUserCommand>
{
	/// <summary>
	///		Initializes a new instance of <see cref="RegisterUserCommandValidator"/> with rules for all command fields.
	/// </summary>
	public RegisterUserCommandValidator()
	{
		RuleFor(command =>
			command.Email)
			.NotEmpty()
			.EmailAddress()
			.MaximumLength(256);

		RuleFor(command =>
			command.Password)
			.NotEmpty()
			.MinimumLength(8);
	}
}
```

### Result Type

The result type is hand-rolled in `Application/Common/Results/`. A failure carries one or more `Error` values, each with a `Code`, a `Description`, and an `ErrorType`. `ErrorType` is the only error-category enum; no other name (`ResultError`, `ErrorCategory`, `ResultErrorType`) is used. For validation errors, `Code` is the name of the failing property.

```csharp
public enum ErrorType
{
	Validation,
	NotFound,
	Conflict,
	Unauthorized,
	Forbidden,
	Failure
}

public sealed record Error(
	string Code,
	string Description,
	ErrorType Type);

public sealed class Result<T>
{
	private Result(
		bool isSuccess,
		T? value,
		IReadOnlyList<Error> errors)
	{
		IsSuccess = isSuccess;
		Value = value;
		Errors = errors;
	}

	public bool IsSuccess { get; }
	public T? Value { get; }
	public IReadOnlyList<Error> Errors { get; }

	public static Result<T> Success(T value) =>
		new(
			true,
			value,
			[]);

	public static Result<T> Failure(Error error) =>
		Failure([error]);

	public static Result<T> Failure(IReadOnlyList<Error> errors)
	{
		ArgumentNullException.ThrowIfNull(errors);
		ArgumentOutOfRangeException.ThrowIfZero(errors.Count);

		return new(
			false,
			default,
			errors);
	}
}
```

### Dispatcher

Commands and queries are dispatched through a hand-rolled `IDispatcher`. No mediator package is used, and the dispatcher uses no `dynamic`.

- `ICommandHandler<TCommand, TResult>` returns `Task<Result<TResult>>`; `IQueryHandler<TQuery, TResult>` returns `Task<TResult>`
- `IPipelineBehavior<TRequest, TResponse>` wraps a handler; `next` invokes the rest of the pipeline
- The dispatcher resolves one closed generic wrapper type per request type, once, and caches the wrapper instance in a `ConcurrentDictionary<Type, object>`
- The wrapper is strongly typed: it resolves the handler and `IEnumerable<IPipelineBehavior<TRequest, TResponse>>` from the container and composes them, so no reflection runs per call after the first

```csharp
public interface ICommand<TResult>
{
}

public interface IQuery<TResult>
{
}

public interface ICommandHandler<TCommand, TResult>
	where TCommand : ICommand<TResult>
{
	Task<Result<TResult>> HandleAsync(
		TCommand command,
		CancellationToken cancellationToken);
}

public interface IQueryHandler<TQuery, TResult>
	where TQuery : IQuery<TResult>
{
	Task<TResult> HandleAsync(
		TQuery query,
		CancellationToken cancellationToken);
}

public interface IPipelineBehavior<TRequest, TResponse>
{
	Task<TResponse> HandleAsync(
		TRequest request,
		Func<Task<TResponse>> next,
		CancellationToken cancellationToken);
}

public interface IDispatcher
{
	Task<Result<TResult>> SendAsync<TResult>(
		ICommand<TResult> command,
		CancellationToken cancellationToken);

	Task<TResult> QueryAsync<TResult>(
		IQuery<TResult> query,
		CancellationToken cancellationToken);
}
```

The implementation. The query side (`QueryHandlerWrapperBase<TResult>`, `QueryHandlerWrapper<TQuery, TResult>`) has the same shape, resolving `IQueryHandler<TQuery, TResult>` and `IEnumerable<IPipelineBehavior<TQuery, TResult>>`.

```csharp
public sealed class Dispatcher(
	IServiceProvider serviceProvider)
		: IDispatcher
{
	private static readonly ConcurrentDictionary<Type, object> _wrappers = new();

	public Task<Result<TResult>> SendAsync<TResult>(
		ICommand<TResult> command,
		CancellationToken cancellationToken)
	{
		var wrapper = (CommandHandlerWrapperBase<TResult>)_wrappers.GetOrAdd(
			command.GetType(),
			static commandType =>
				Activator.CreateInstance(
					typeof(CommandHandlerWrapper<,>)
						.MakeGenericType(
							commandType,
							typeof(TResult)))!);

		return wrapper.HandleAsync(
			command,
			serviceProvider,
			cancellationToken);
	}

	public Task<TResult> QueryAsync<TResult>(
		IQuery<TResult> query,
		CancellationToken cancellationToken)
	{
		var wrapper = (QueryHandlerWrapperBase<TResult>)_wrappers.GetOrAdd(
			query.GetType(),
			static queryType =>
				Activator.CreateInstance(
					typeof(QueryHandlerWrapper<,>)
						.MakeGenericType(
							queryType,
							typeof(TResult)))!);

		return wrapper.HandleAsync(
			query,
			serviceProvider,
			cancellationToken);
	}
}

internal abstract class CommandHandlerWrapperBase<TResult>
{
	public abstract Task<Result<TResult>> HandleAsync(
		ICommand<TResult> command,
		IServiceProvider serviceProvider,
		CancellationToken cancellationToken);
}

internal sealed class CommandHandlerWrapper<TCommand, TResult>
	: CommandHandlerWrapperBase<TResult>
		where TCommand : ICommand<TResult>
{
	public override Task<Result<TResult>> HandleAsync(
		ICommand<TResult> command,
		IServiceProvider serviceProvider,
		CancellationToken cancellationToken)
	{
		var typedCommand = (TCommand)command;

		var handler = serviceProvider.GetRequiredService<ICommandHandler<TCommand, TResult>>();

		var behaviors = serviceProvider
			.GetServices<IPipelineBehavior<TCommand, Result<TResult>>>()
			.Reverse()
			.ToList();

		Func<Task<Result<TResult>>> pipeline = () =>
			handler.HandleAsync(
				typedCommand,
				cancellationToken);

		foreach (var behavior in behaviors)
		{
			var next = pipeline;
			pipeline = () =>
				behavior.HandleAsync(
					typedCommand,
					next,
					cancellationToken);
		}

		return pipeline();
	}
}
```

### Validation Behavior

The validation behavior runs every validator for the command and returns **all** failures, not only the first. The handler runs only when there are none.

```csharp
public sealed class ValidationBehavior<TCommand, TResult>(
	IEnumerable<IValidator<TCommand>> validators)
		: IPipelineBehavior<TCommand, Result<TResult>>
			where TCommand : ICommand<TResult>
{
	public async Task<Result<TResult>> HandleAsync(
		TCommand request,
		Func<Task<Result<TResult>>> next,
		CancellationToken cancellationToken)
	{
		var errors = new List<Error>();

		foreach (var validator in validators)
		{
			var validationResult = await validator.ValidateAsync(
				request,
				cancellationToken);

			errors.AddRange(
				validationResult.Errors
					.Select(failure =>
						new Error(
							failure.PropertyName,
							failure.ErrorMessage,
							ErrorType.Validation)));
		}

		if (errors.Count > 0)
		{
			return Result<TResult>.Failure(errors);
		}

		return await next();
	}
}
```

### Registration

Handlers and validators are registered by assembly scanning in the Application layer's `AddApplication(this IServiceCollection services)` extension. Each command also gets a closed `ValidationBehavior<TCommand, TResult>` registration, because the behavior's service type (`IPipelineBehavior<TCommand, Result<TResult>>`) cannot be closed from an open generic registration.

```csharp
public static class DependencyInjection
{
	public static IServiceCollection AddApplication(this IServiceCollection services)
	{
		var assembly = typeof(DependencyInjection).Assembly;

		services.AddScoped<IDispatcher, Dispatcher>();
		services.AddValidatorsFromAssembly(assembly);

		var handlerTypes = assembly
			.GetTypes()
			.Where(type =>
				type is { IsClass: true, IsAbstract: false });

		foreach (var handlerType in handlerTypes)
		{
			foreach (var handlerInterface in handlerType.GetInterfaces())
			{
				if (!handlerInterface.IsGenericType)
				{
					continue;
				}

				var definition = handlerInterface.GetGenericTypeDefinition();

				if (definition == typeof(IQueryHandler<,>))
				{
					services.AddScoped(
						handlerInterface,
						handlerType);
				}

				if (definition == typeof(ICommandHandler<,>))
				{
					services.AddScoped(
						handlerInterface,
						handlerType);

					var arguments = handlerInterface.GetGenericArguments();

					var resultType = typeof(Result<>)
						.MakeGenericType(arguments[1]);

					services.AddScoped(
						typeof(IPipelineBehavior<,>)
							.MakeGenericType(
								arguments[0],
								resultType),
						typeof(ValidationBehavior<,>)
							.MakeGenericType(arguments));
				}
			}
		}

		return services;
	}
}
```

Scrutor (MIT) is an allowed alternative for the scanning and for decorator registration (`Scan`, `Decorate`).

---

## 11. Domain Building Blocks in C#

### Entity File Split

Entities are split across two files in the same `Entities/{Entity}/` directory using `partial class`:

| File | Contains |
|------|----------|
| `{Entity}.cs` | Properties and constructors only |
| `{Entity}Methods.cs` | Domain behavior methods |

Both files declare `public [sealed] partial class {Entity}`. This keeps the data shape readable at a glance and isolates domain behavior so it can grow independently.

```csharp
// Dungeon.cs — properties and constructors
namespace DmProject.Domain.Entities.Dungeon;

/// <summary>
///		Represents a dungeon in the campaign world.
/// </summary>
public sealed partial class Dungeon
	: Entity
{
	public Dungeon(string name)
	{
		Name = name;
	}

	/// <summary>
	///		Gets the display name of the dungeon.
	/// </summary>
	public string Name { get; private set; }
}

// DungeonMethods.cs — domain behavior
namespace DmProject.Domain.Entities.Dungeon;

public sealed partial class Dungeon
{
	/// <summary>
	///		Renames the dungeon and records the modification time.
	/// </summary>
	/// <param name="name">
	///		The new display name. Must not be null or whitespace.
	/// </param>
	public void Rename(string name)
	{
		ArgumentException.ThrowIfNullOrWhiteSpace(name);
		Name = name;

		Touch();
	}
}
```

### Nullable Initialisers

- Never silence a non-nullable property with `= default!` (or `= null!`)
- Where the intent is "the caller must set this when creating the object" (DTOs, options, request models with public setters), declare the member `required`
- An entity property with a `private set` cannot be `required` (a required member's setter must be as visible as its type). Assign it in a constructor instead, and let EF Core bind that constructor: its parameter names match the property names, so no private parameterless constructor is needed
  Source: https://learn.microsoft.com/ef/core/modeling/constructors

### Entity Identity

The `Entity` base exposes `Guid Id` with a protected setter. The domain leaves it as `Guid.Empty`; EF Core generates a sequential GUID when the entity is added, which is the SQL Server provider's default for `Guid` keys. Do not assign `Guid.NewGuid()` or `Guid.CreateVersion7()` to a SQL Server clustered primary key: SQL Server sorts `uniqueidentifier` by its last bytes first, so both fragment the index.

Source: https://learn.microsoft.com/ef/core/providers/sql-server/value-generation

```csharp
/// <summary>
///		Base type for all entities.
/// </summary>
public abstract class Entity
{
	/// <summary>
	///		Gets the identifier of the entity.
	///		It is generated by EF Core as a sequential GUID when the entity is added.
	/// </summary>
	public Guid Id { get; protected set; }
}
```

Domain code that must know the identifier before saving is the exception. It assigns the id explicitly and states in a comment why it cannot wait for the save.

### Value Object

Value objects are records with get-only properties — never `init` setters and never positional parameters (which generate `init` setters). A `with` expression can set any `init` property and would bypass the policy check. Construct a value object only through a constructor or static factory that validates: the constructor calls the policy and throws on failure. Normalization is applied after the policy check.

```csharp
/// <summary>
///		Represents a validated, normalized email address.
/// </summary>
public record Email
{
	/// <summary>
	///		The normalized email address value.
	/// </summary>
	public string Value { get; }

	/// <summary>
	///		Initializes a new <see cref="Email"/> by validating and normalizing the input.
	/// </summary>
	/// <param name="value">
	///		The raw email address string to validate.
	/// </param>
	/// <exception cref="DomainException">
	///		Thrown when the provided value fails policy validation.
	/// </exception>
	public Email(string value)
	{
		var result = EmailPolicy.Validate(value);

		if (!result.IsValid)
		{
			throw new DomainException(result.Error);
		}

		Value = value.Trim().ToLowerInvariant();
	}
}
```

### Policy

Policies are static classes with a single `Validate` method that returns a `PolicyResult`. They never throw.

```csharp
/// <summary>
///		Defines and enforces the validation rules for an email address.
/// </summary>
public static class EmailPolicy
{
	/// <summary>
	///		Validates the provided email address string against all rules.
	/// </summary>
	/// <param name="value">
	///		The raw email address string to validate.
	/// </param>
	public static PolicyResult Validate(string value)
	{
		if (string.IsNullOrWhiteSpace(value))
		{
			return PolicyResult.Invalid("Email is required.");
		}

		if (!value.Contains('@'))
		{
			return PolicyResult.Invalid("Email must be a valid address.");
		}

		if (value.Length > 256)
		{
			return PolicyResult.Invalid("Email must not exceed 256 characters.");
		}

		return PolicyResult.Valid();
	}
}
```

---

## 12. Testing in C#

### Tools

- **xUnit v3** — test framework
- **AwesomeAssertions** — assertions (Apache-2.0 fork of FluentAssertions; namespace `AwesomeAssertions`). FluentAssertions is not used: from v8 it is commercially licensed (Xceed), which fails the licence rule
  Source: https://www.infoq.com/news/2025/01/fluent-assertions-v8-license
  Source: https://www.nuget.org/packages/AwesomeAssertions
- **NSubstitute** — mocking
- **`WebApplicationFactory<TEntryPoint>`** — HTTP-level integration tests
- **SQL Server via Testcontainers, or a dedicated local test database** — integration tests that need a database. The EF Core in-memory provider is not used
  Source: https://learn.microsoft.com/ef/core/testing/choosing-a-testing-strategy
- **Microsoft.Testing.Platform (opt-in)** — with the .NET 10 SDK or later, a repository may run `dotnet test` in its Microsoft.Testing.Platform mode by adding the following to `global.json`. Every test project in the solution must then support Microsoft.Testing.Platform (version 1.7 or later)
  Source: https://learn.microsoft.com/dotnet/core/tools/dotnet-test

```json
{
	"test": {
		"runner": "Microsoft.Testing.Platform"
	}
}
```

### Test Class Structure

Each test class creates its own mocks and system under test in the constructor. No shared state between test classes.

```csharp
public class RegisterUserCommandHandlerTests
{
	private readonly IUserRepository _userRepository;
	private readonly IPasswordHasher _passwordHasher;
	private readonly RegisterUserCommandHandler _handler;

	public RegisterUserCommandHandlerTests()
	{
		_userRepository = Substitute.For<IUserRepository>();
		_passwordHasher = Substitute.For<IPasswordHasher>();

		_handler = new RegisterUserCommandHandler(
			_userRepository,
			_passwordHasher);
	}

	[Fact]
	public async Task HandleAsync_WithValidCommand_ReturnsSuccessWithUserId()
	{
		// Arrange
		var command = new RegisterUserCommand(
			"test@example.com",
			"testuser",
			"Password123!",
			"Test User");

		_userRepository
			.FindByEmailAsync(
				Arg.Any<string>(),
				Arg.Any<CancellationToken>())
			.Returns((User?)null);

		// Act
		var result = await _handler.HandleAsync(
			command,
			CancellationToken.None);

		// Assert
		result.IsSuccess.Should().BeTrue();
		result.Value.Should().NotBeEmpty();
	}

	[Fact]
	public async Task HandleAsync_WithDuplicateEmail_ReturnsConflictError()
	{
		// Arrange
		var command = new RegisterUserCommand(
			"existing@example.com",
			"newuser",
			"Password123!",
			"New User");

		_userRepository
			.FindByEmailAsync(
				Arg.Any<string>(),
				Arg.Any<CancellationToken>())
			.Returns(new User(...));

		// Act
		var result = await _handler.HandleAsync(
			command,
			CancellationToken.None);

		// Assert
		result.IsSuccess.Should().BeFalse();
		result.Errors.Should().ContainSingle(error =>
			error.Type == ErrorType.Conflict);
	}
}
```

### Assertions

Use AwesomeAssertions for all assertions. Chain `.Should()` directly off the subject.

```csharp
// Success / failure
result.IsSuccess.Should().BeTrue();
result.IsSuccess.Should().BeFalse();

// Value assertions
result.Value.Should().NotBeEmpty();
result.Value.Should().Be(expectedId);

// Error assertions
result.Errors.Should().ContainSingle(error =>
	error.Type == ErrorType.Conflict);

result.Errors.Should().Contain(error =>
	error.Description.Contains("already in use"));

// Collection assertions
users.Should().HaveCount(3);
users.Should().ContainSingle(user => user.Email == "test@example.com");
```

### Mock Setup (NSubstitute)

```csharp
// Return a value
_userRepository
	.FindByEmailAsync(
		Arg.Any<string>(),
		Arg.Any<CancellationToken>())
	.Returns(existingUser);

// Return null
_userRepository
	.FindByEmailAsync(
		Arg.Any<string>(),
		Arg.Any<CancellationToken>())
	.Returns((User?)null);

// Verify a call was made
await _userRepository
	.Received(1)
	.AddAsync(
		Arg.Any<User>(),
		Arg.Any<CancellationToken>());

// Verify no calls
_userRepository
	.DidNotReceive()
	.AddAsync(
		Arg.Any<User>(),
		Arg.Any<CancellationToken>());
```
