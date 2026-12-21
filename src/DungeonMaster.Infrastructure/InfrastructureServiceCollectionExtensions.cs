using DungeonMaster.Application.Common.Interfaces;
using DungeonMaster.Infrastructure.Persistence;
using DungeonMaster.Infrastructure.Persistence.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace DungeonMaster.Infrastructure;

/// <summary>
///		Provides extension methods for registering Infrastructure layer services with the DI container.
/// </summary>
public static class InfrastructureServiceCollectionExtensions
{
	/// <summary>
	///		Registers all Infrastructure services including the database context and repository implementations.
	/// </summary>
	/// <param name="services">
	///		The service collection to add registrations to.
	/// </param>
	/// <param name="connectionString">
	///		The database connection string used to configure the SQLite context.
	/// </param>
	/// <returns>
	///		The same <see cref="IServiceCollection"/> instance for chaining.
	/// </returns>
	public static IServiceCollection AddInfrastructureServices(
		this IServiceCollection services,
		string connectionString)
	{
		services.AddDbContextFactory<AppDbContext>(options =>
			options.UseSqlite(connectionString));

		services.AddSingleton<IUnitOfWorkFactory, UnitOfWorkFactory>();
		services.AddSingleton<IDungeonReadRepository, DungeonReadRepository>();

		return services;
	}

	/// <summary>
	///		Applies any pending EF Core migrations to the database.
	/// </summary>
	/// <param name="services">
	///		The application service provider used to resolve the database context factory.
	/// </param>
	/// <param name="cancellationToken">
	///		Token used to cancel the migration.
	/// </param>
	/// <returns>
	///		A task that completes when every pending migration has been applied.
	/// </returns>
	public static async Task MigrateDatabaseAsync(
		this IServiceProvider services,
		CancellationToken cancellationToken)
	{
		var dbContextFactory = services.GetRequiredService<IDbContextFactory<AppDbContext>>();
		var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
		await using var dbContextScope = dbContext.ConfigureAwait(false);

		await dbContext.Database.MigrateAsync(cancellationToken).ConfigureAwait(false);
	}

	/// <summary>
	///		Finds the migration IDs the database's migration history lists and this assembly does not ship.
	///		The database is only read: no migration is applied, no row is written, and a missing database file is not created.
	/// </summary>
	/// <param name="services">
	///		The application service provider used to resolve the database context factory.
	/// </param>
	/// <param name="cancellationToken">
	///		Token used to cancel the check.
	/// </param>
	/// <returns>
	///		The unknown migration IDs, compared ordinally, each once and in the order the history lists them.
	///		The list is empty when every applied migration is shipped, when the history table does not exist, and when no database file exists.
	/// </returns>
	/// <exception cref="ArgumentNullException">
	///		Thrown when <paramref name="services"/> is <see langword="null"/>.
	/// </exception>
	/// <exception cref="OperationCanceledException">
	///		Thrown when <paramref name="cancellationToken"/> is cancelled.
	/// </exception>
	/// <exception cref="Microsoft.Data.Sqlite.SqliteException">
	///		Thrown when the database file exists and is not a readable SQLite database.
	/// </exception>
	public static async Task<IReadOnlyList<string>> FindUnknownAppliedMigrationsAsync(
		this IServiceProvider services,
		CancellationToken cancellationToken)
	{
		ArgumentNullException.ThrowIfNull(services);

		var dbContextFactory = services.GetRequiredService<IDbContextFactory<AppDbContext>>();
		var dbContext = await dbContextFactory.CreateDbContextAsync(cancellationToken).ConfigureAwait(false);
		await using var dbContextScope = dbContext.ConfigureAwait(false);

		// The history is read without migrating: for a missing database file it is empty and no file is created,
		// and UnknownAppliedMigrationsTests fails if an EF Core upgrade changes either.
		var appliedMigrations = await dbContext.Database.GetAppliedMigrationsAsync(cancellationToken).ConfigureAwait(false);

		var shippedMigrations = dbContext.Database
			.GetMigrations()
			.ToHashSet(StringComparer.Ordinal);

		var reportedMigrations = new HashSet<string>(StringComparer.Ordinal);
		var unknownMigrations = new List<string>();

		foreach (var appliedMigration in appliedMigrations)
		{
			if (!shippedMigrations.Contains(appliedMigration) && reportedMigrations.Add(appliedMigration))
			{
				unknownMigrations.Add(appliedMigration);
			}
		}

		return unknownMigrations;
	}
}
