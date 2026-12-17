using System.Text;
using AwesomeAssertions;
using DungeonMaster.Tests.App.Theme;

namespace DungeonMaster.Tests.App.XamlIndentation;

/// <summary>
///		Guards the repository's XAML against lines that begin with a space, since the project indents with tabs.
///		The production fact scans every XAML file under <c>src</c> outside build output, and the fixture facts show the shared rule reporting a space-led line and allowing the tab-led cases.
///		Every fact reads its files through <see cref="RepoPaths.ReadAppSources(string, string)"/> and decides through <see cref="SpaceLedLineScanner.Find"/>, so each fixture exercises the production read path.
/// </summary>
public sealed class XamlIndentationTests : IDisposable
{
	/// <summary>
	///		The temporary directories this instance created, removed when it is disposed.
	/// </summary>
	private readonly List<DirectoryInfo> _temporaryRoots = [];

	[Fact]
	public void XamlFilesUnderSrcOutsideBuildOutputHaveNoLineBeginningWithASpace()
	{
		var sources = RepoPaths.ReadAppSources(
			Path.Combine(
				RepoPaths.Root,
				"src"),
			"*.xaml");

		var offenders = SpaceLedLineScanner.Find(sources);

		offenders
			.Should()
			.BeEmpty(
				"XAML is indented with tabs, and these lines begin with a space (path:line): {0}",
				string.Join(
					"; ",
					offenders.Select(offender =>
						$"{offender.Path}:{offender.LineNumber}")));
	}

	[Fact]
	public void FindReportsTheOnlySpaceLedLineByPathAndLineNumberInACrlfTabIndentedFile()
	{
		var path = WriteFixture(
			NewTemporaryRoot().FullName,
			Encoding.UTF8.GetBytes(
				"\t<ContentPage>\r\n"
				+ "\t\t<Grid>\r\n"
				+ " \t\t<Label />\r\n"
				+ "\t\t</Grid>\r\n"
				+ "\t</ContentPage>\r\n"));

		var offenders = SpaceLedLineScanner.Find(ReadFixtures(path));

		offenders
			.Should()
			.Equal(
				[
					new SpaceLedLine(
						path,
						3),
				],
				"the third line is the only one whose first character is a space");
	}

	[Fact]
	public void FindReportsNothingWhenASpaceFollowsALeadingTab()
	{
		var path = WriteFixture(
			NewTemporaryRoot().FullName,
			Encoding.UTF8.GetBytes(
				"\t<ContentPage>\r\n"
				+ "\t <Label />\r\n"
				+ "\t</ContentPage>\r\n"));

		var offenders = SpaceLedLineScanner.Find(ReadFixtures(path));

		offenders
			.Should()
			.BeEmpty("a space after a leading tab is not the line's first character");
	}

	[Fact]
	public void FindReportsLineOneWhenTheFileStartsWithAByteOrderMarkThenASpace()
	{
		byte[] bytes =
		[
			0xEF,
			0xBB,
			0xBF,
			0x20,
			.. Encoding.UTF8.GetBytes(
				"<ContentPage>\r\n"
				+ "\t<Label />\r\n"
				+ "\t</ContentPage>\r\n"),
		];

		var path = WriteFixture(
			NewTemporaryRoot().FullName,
			bytes);

		var offenders = SpaceLedLineScanner.Find(ReadFixtures(path));

		offenders
			.Should()
			.Equal(
				[
					new SpaceLedLine(
						path,
						1),
				],
				"the byte order mark is not the first line's first character, so the space after it is");
	}

	[Fact]
	public void FindReportsNothingWhenTheFileStartsWithAByteOrderMarkThenATab()
	{
		byte[] bytes =
		[
			0xEF,
			0xBB,
			0xBF,
			0x09,
			.. Encoding.UTF8.GetBytes(
				"<ContentPage>\r\n"
				+ "\t<Label />\r\n"
				+ "\t</ContentPage>\r\n"),
		];

		var path = WriteFixture(
			NewTemporaryRoot().FullName,
			bytes);

		var offenders = SpaceLedLineScanner.Find(ReadFixtures(path));

		offenders
			.Should()
			.BeEmpty("the byte order mark is not the first line's first character, and the tab after it is not a space");
	}

	/// <summary>
	///		Removes every temporary directory this instance created.
	/// </summary>
	public void Dispose()
	{
		foreach (var root in _temporaryRoots)
		{
			try
			{
				root.Delete(recursive: true);
			}
			catch (IOException)
			{
				// A leftover temporary directory is not worth failing a test run over.
			}
			catch (UnauthorizedAccessException)
			{
				// As above.
			}
		}
	}

	/// <summary>
	///		Reads the fixture's directory through the same reader the production fact uses.
	/// </summary>
	/// <param name="path">
	///		The path of the fixture file, which is the only XAML file in its directory.
	/// </param>
	private static IReadOnlyList<(string Path, string Text)> ReadFixtures(string path) =>
		RepoPaths.ReadAppSources(
			Path.GetDirectoryName(path)!,
			"*.xaml");

	/// <summary>
	///		Writes the supplied bytes, unchanged, to a file named <c>Fixture.xaml</c> in the directory and returns its path.
	/// </summary>
	/// <param name="directory">
	///		The temporary directory to write into.
	/// </param>
	/// <param name="bytes">
	///		The exact bytes of the file.
	/// </param>
	private static string WriteFixture(
		string directory,
		byte[] bytes)
	{
		var path = Path.Combine(
			directory,
			"Fixture.xaml");

		File.WriteAllBytes(
			path,
			bytes);

		return path;
	}

	/// <summary>
	///		Creates a fresh temporary directory for one fact and records it for removal.
	/// </summary>
	private DirectoryInfo NewTemporaryRoot()
	{
		var root = Directory.CreateTempSubdirectory("dm-xamlindent-");

		_temporaryRoots.Add(root);

		return root;
	}
}
