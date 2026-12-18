using AwesomeAssertions;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Metadata;
using Microsoft.EntityFrameworkCore.Migrations;

namespace DungeonMaster.Tests.Infrastructure.Persistence;

/// <summary>
///		Proves the last migration's target model names the same CLR types as the live model.
///		A consistent namespace rename of an entity leaves every table and column as it was, so the migrations differ, which pairs entity types by table, reports no pending change; only the type names in the migration's target model go stale.
///		The last migration is found as the greatest ID the context's migrations assembly holds, so a later migration is checked with no edit here.
/// </summary>
public sealed class MigrationTargetModelTypeNamesTests : SqliteInMemoryTestBase
{
	/// <summary>
	///		The separator in an owned type's name between its <c>owner.navigation</c> path and the CLR full name it is built from.
	/// </summary>
	private const char OwnedTypeNameSeparator = '#';

	/// <summary>
	///		Verifies that the CLR names the last migration's target model designates equal the live model's entity CLR full names, as multisets.
	/// </summary>
	[Fact]
	public void LastMigrationTargetModel_ComparedWithTheLiveModel_DesignatesTheSameClrTypeNames()
	{
		// Arrange
		using var context = CreateContext();
		var migrationsAssembly = context.GetService<IMigrationsAssembly>();
		var lastMigrationId = migrationsAssembly.Migrations.Keys.Max(StringComparer.Ordinal);
		var lastMigration = migrationsAssembly.CreateMigration(
			migrationsAssembly.Migrations[lastMigrationId!],
			context.Database.ProviderName!);

		// Act
		var targetModelNames = lastMigration.TargetModel!
			.GetEntityTypes()
			.Select(entityType =>
				DesignatedClrName(entityType))
			.Order(StringComparer.Ordinal)
			.ToList();

		var liveModelNames = context.Model
			.GetEntityTypes()
			.Select(entityType =>
				entityType.ClrType.FullName!)
			.Order(StringComparer.Ordinal)
			.ToList();

		// Assert
		var because = $"migration {lastMigrationId} designates [{string.Join(", ", targetModelNames)}] and the live model has [{string.Join(", ", liveModelNames)}]";
		targetModelNames.Should().NotBeEmpty(because);
		liveModelNames.Should().NotBeEmpty(because);
		targetModelNames.Should().Equal(
			liveModelNames,
			because);
	}

	/// <summary>
	///		Reads the CLR full name a target-model entity type designates.
	///		Target-model entity types are property bags with no CLR type of their own, so the name carries it; an owned type's name is <c>owner.navigation#clrFullName</c> and designates the part after the last separator.
	/// </summary>
	/// <param name="entityType">
	///		An entity type from a migration's target model.
	/// </param>
	/// <returns>
	///		The CLR full name the entity type stands for.
	/// </returns>
	private static string DesignatedClrName(IReadOnlyEntityType entityType)
	{
		var name = entityType.Name;
		var separatorIndex = name.LastIndexOf(OwnedTypeNameSeparator);

		return separatorIndex < 0
			? name
			: name[(separatorIndex + 1)..];
	}
}
