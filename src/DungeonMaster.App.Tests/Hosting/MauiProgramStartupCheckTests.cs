#if DEBUG
using AwesomeAssertions;
using DungeonMaster.Application.Common.Dispatch;
using DungeonMaster.Application.Features.Dungeons.Commands.UpdateArea;
using Microsoft.Extensions.DependencyInjection;

namespace DungeonMaster.App.Tests.Hosting;

/// <summary>
///		Proves that a Debug build of the application fails to start when a command handler is missing or registered twice.
///		Each test builds the application a second time on the host's UI thread, with a hook that breaks one registration.
/// </summary>
[Collection(MauiHostCollection.Name)]
public sealed class MauiProgramStartupCheckTests(
	MauiHostFixture host)
{
	/// <summary>
	///		Verifies that removing the one handler of <see cref="UpdateAreaCommand"/> makes the build throw an exception that names the command.
	/// </summary>
	[Fact]
	public void BuildMauiApp_WithAMissingCommandHandler_ThrowsNamingTheCommand()
	{
		// Arrange
		Action<IServiceCollection> removeHandler = services =>
			services.Remove(
				services.Single(descriptor =>
					descriptor.ServiceType == typeof(ICommandHandler<UpdateAreaCommand>)));

		// Act
		var act = () =>
			host.Invoke(() =>
				MauiProgram.BuildMauiApp(removeHandler));

		// Assert
		act
			.Should()
			.Throw<InvalidOperationException>()
			.WithMessage($"*{nameof(UpdateAreaCommand)} has 0 registered handlers*");
	}

	/// <summary>
	///		Verifies that registering a second handler of <see cref="UpdateAreaCommand"/> makes the build throw an exception that names the command.
	/// </summary>
	[Fact]
	public void BuildMauiApp_WithADuplicatedCommandHandler_ThrowsNamingTheCommand()
	{
		// Arrange
		Action<IServiceCollection> addSecondHandler = services =>
			services.AddScoped<ICommandHandler<UpdateAreaCommand>, UpdateAreaCommandHandler>();

		// Act
		var act = () =>
			host.Invoke(() =>
				MauiProgram.BuildMauiApp(addSecondHandler));

		// Assert
		act
			.Should()
			.Throw<InvalidOperationException>()
			.WithMessage($"*{nameof(UpdateAreaCommand)} has 2 registered handlers*");
	}
}
#endif
