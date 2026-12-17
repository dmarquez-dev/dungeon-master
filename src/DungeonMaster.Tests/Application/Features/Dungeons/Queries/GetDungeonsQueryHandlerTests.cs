using AwesomeAssertions;
using DungeonMaster.Application.Common.Interfaces;
using DungeonMaster.Application.Features.Dungeons.Queries.GetDungeons;
using NSubstitute;

namespace DungeonMaster.Tests.Application.Features.Dungeons.Queries;

/// <summary>
///		Unit tests for <see cref="GetDungeonsQueryHandler"/>.
/// </summary>
public class GetDungeonsQueryHandlerTests
{
	private readonly IDungeonReadRepository _readRepository;
	private readonly GetDungeonsQueryHandler _handler;

	/// <summary>
	///		Initializes the test class with a substituted repository and a real handler instance.
	/// </summary>
	public GetDungeonsQueryHandlerTests()
	{
		_readRepository = Substitute.For<IDungeonReadRepository>();
		_handler = new GetDungeonsQueryHandler(_readRepository);
	}

	/// <summary>
	///		Verifies that when the repository returns summaries, the handler passes them through.
	/// </summary>
	[Fact]
	public async Task HandleAsync_WithDungeons_ReturnsSummaries()
	{
		// Arrange
		var summaries = new List<DungeonSummaryDto>
		{
			new(
				Guid.NewGuid(),
				"Caverns of Doom",
				"A dark and dangerous place.",
				0,
				DateTime.UtcNow,
				DateTime.UtcNow),
			new(
				Guid.NewGuid(),
				"Crystal Labyrinth",
				null,
				2,
				DateTime.UtcNow,
				DateTime.UtcNow),
		};

		_readRepository
			.GetSummariesAsync(Arg.Any<CancellationToken>())
			.Returns(summaries);

		// Act
		var result = await _handler.HandleAsync(
			new GetDungeonsQuery(),
			CancellationToken.None);

		// Assert
		result.Should().HaveCount(summaries.Count);

		for (var i = 0; i < summaries.Count; i++)
		{
			result[i].Should().BeSameAs(summaries[i]);
		}

		result[0].Name.Should().Be("Caverns of Doom");
		result[1].Name.Should().Be("Crystal Labyrinth");
		result[1].Description.Should().BeNull();
	}

	/// <summary>
	///		Verifies that when the repository returns no dungeons, the handler returns an empty list.
	/// </summary>
	[Fact]
	public async Task HandleAsync_WithNoDungeons_ReturnsEmptyList()
	{
		// Arrange
		_readRepository
			.GetSummariesAsync(Arg.Any<CancellationToken>())
			.Returns(new List<DungeonSummaryDto>());

		// Act
		var result = await _handler.HandleAsync(
			new GetDungeonsQuery(),
			CancellationToken.None);

		// Assert
		result.Should().BeEmpty();
	}
	/// <summary>
	///		Verifies that the exact token handed to the handler is the token the read repository is asked for summaries with.
	/// </summary>
	[Fact]
	public async Task HandleAsync_WithACancellationToken_PassesThatSameTokenToGetSummariesAsync()
	{
		// Arrange
		using var cts = new CancellationTokenSource();
		var token = cts.Token;

		_readRepository
			.GetSummariesAsync(Arg.Any<CancellationToken>())
			.Returns(new List<DungeonSummaryDto>());

		// Act
		await _handler.HandleAsync(
			new GetDungeonsQuery(),
			token);

		// Assert
		await _readRepository
			.Received(1)
			.GetSummariesAsync(token);
	}

}
