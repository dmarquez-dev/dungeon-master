using AwesomeAssertions;

namespace DungeonMaster.Tests.App.Theme;

/// <summary>
///		Covers the two source readers on <see cref="RepoPaths"/> that guard a source-scanning fact against vacuity: the glob reader <see cref="RepoPaths.ReadAppSources(string)"/> and the named-file reader <see cref="RepoPaths.ReadAppSourceFile(string)"/>.
/// </summary>
/// <remarks>
///		<para>
///		The vacuity cases use layouts CONSTRUCTED in a temporary directory and handed to the internal overloads that take the directory in place of <see cref="RepoPaths.AppRoot"/>, so the empty glob, the empty file and the missing file can be built at all; the real checkout holds none of them.
///		</para>
///		<para>
///		The one equality Theory reads the REAL application tree instead, through the public <see cref="RepoPaths.ReadAppSources(string)"/>, and holds its paths to the ones <see cref="RepoPaths.AppSourceFiles(string)"/> returns for the same pattern, in the same order.
///		</para>
/// </remarks>
public sealed class RepoPathsSourceReaderTests : IDisposable
{
	private readonly List<DirectoryInfo> _temporaryRoots = [];

	[Fact]
	public void ReadAppSourcesThrowsNamingThePatternAndTheRootWhenThePatternMatchesNoFile()
	{
		var root = NewTemporaryRoot().FullName;

		// A file is present, so it is the pattern that misses, not the directory that is empty.
		WriteFile(
			root,
			"Present.xaml",
			"<ContentPage />");

		const string pattern = "*.dm-no-such-extension";

		var act = () =>
			RepoPaths.ReadAppSources(
				root,
				pattern);

		var message = act
			.Should()
			.Throw<InvalidOperationException>(
				"a glob that matches nothing would hand the fact built on it an empty scan, which passes vacuously")
			.Which
			.Message;

		message
			.Should()
			.Contain(
				pattern,
				"the message must name the pattern that matched nothing");

		message
			.Should()
			.Contain(
				root,
				"the message must name the directory that was scanned");
	}

	[Fact]
	public void ReadAppSourcesThrowsNamingTheFileWhenAMatchedFileIsZeroBytes()
	{
		var root = NewTemporaryRoot().FullName;

		WriteFile(
			root,
			"Populated.cs",
			"class Populated\r\n{\r\n}\r\n");

		var empty = WriteFile(
			root,
			"Empty.cs",
			string.Empty);

		var act = () =>
			RepoPaths.ReadAppSources(
				root,
				"*.cs");

		act
			.Should()
			.Throw<InvalidOperationException>(
				"a zero-byte source would be scanned as holding nothing, and a fact over it passes vacuously")
			.Which
			.Message
			.Should()
			.Contain(
				empty,
				"the message must name the full path of the empty file");
	}

	[Fact]
	public void ReadAppSourcesThrowsNamingTheFileWhenAMatchedFileHoldsOnlyWhitespace()
	{
		var root = NewTemporaryRoot().FullName;

		WriteFile(
			root,
			"Populated.cs",
			"class Populated\r\n{\r\n}\r\n");

		var blank = WriteFile(
			root,
			"Blank.cs",
			"\r\n\t \n\r\n ");

		var act = () =>
			RepoPaths.ReadAppSources(
				root,
				"*.cs");

		act
			.Should()
			.Throw<InvalidOperationException>(
				"a whitespace-only source holds no code, and a fact over it passes vacuously")
			.Which
			.Message
			.Should()
			.Contain(
				blank,
				"the message must name the full path of the whitespace-only file");
	}

	[Fact]
	public void ReadAppSourcesReturnsEveryNonEmptyMatchOutsideObjAndBinWithItsFullTextInOrdinalPathOrder()
	{
		var root = NewTemporaryRoot().FullName;

		// Created out of order, and named so that ordinal order ("Z" sorts before "a") differs from a
		// case-insensitive one.
		const string nestedText = "class Beta\r\n{\r\n\tint _value;\r\n}\r\n";
		const string topText = "class Zeta\r\n{\r\n}\r\n";

		var nested = WriteFile(
			Directory
				.CreateDirectory(
					Path.Combine(
						root,
						"alpha"))
				.FullName,
			"Beta.cs",
			nestedText);

		var top = WriteFile(
			root,
			"Zeta.cs",
			topText);

		WriteFile(
			Directory
				.CreateDirectory(
					Path.Combine(
						root,
						"obj",
						"Debug"))
				.FullName,
			"Generated.cs",
			"class Generated\r\n{\r\n}\r\n");

		WriteFile(
			Directory
				.CreateDirectory(
					Path.Combine(
						root,
						"bin",
						"Debug"))
				.FullName,
			"Copied.cs",
			"class Copied\r\n{\r\n}\r\n");

		var sources = RepoPaths.ReadAppSources(
			root,
			"*.cs");

		sources
			.Should()
			.Equal(
				[
					(top, topText),
					(nested, nestedText),
				],
				"the reader returns exactly the non-empty matches outside obj and bin, each with its "
				+ "absolute path and its full text, in ordinal path order");
	}

	[Theory]
	[InlineData("*.cs")]
	[InlineData("*ViewModel.cs")]
	public void ReadAppSourcesReturnsThePathsAppSourceFilesReturnsInTheSameOrder(string searchPattern)
	{
		var paths = RepoPaths
			.ReadAppSources(searchPattern)
			.Select(source =>
				source.Path);

		paths
			.Should()
			.Equal(
				RepoPaths.AppSourceFiles(searchPattern),
				"the glob reader documents that it reads the same population, in the same order, that "
				+ "AppSourceFiles returns for the same pattern");
	}

	[Fact]
	public void ReadAppSourceFileThrowsNamingTheFileWhenItDoesNotExist()
	{
		var root = NewTemporaryRoot().FullName;

		Directory.CreateDirectory(
			Path.Combine(
				root,
				"ViewModels"));

		var relativePath = Path.Combine(
			"ViewModels",
			"MissingViewModel.cs");

		var act = () =>
			RepoPaths.ReadAppSourceFile(
				root,
				relativePath);

		act
			.Should()
			.Throw<InvalidOperationException>(
				"a fact that names a file must fail when that file is renamed or removed")
			.Which
			.Message
			.Should()
			.Contain(
				Path.Combine(
					root,
					relativePath),
				"the message must name the file that is missing");
	}

	[Fact]
	public void ReadAppSourceFileThrowsNamingTheFileWhenItIsZeroBytes()
	{
		var root = NewTemporaryRoot().FullName;

		var directory = Directory
			.CreateDirectory(
				Path.Combine(
					root,
					"ViewModels"))
			.FullName;

		var empty = WriteFile(
			directory,
			"EmptyViewModel.cs",
			string.Empty);

		var act = () =>
			RepoPaths.ReadAppSourceFile(
				root,
				Path.Combine(
					"ViewModels",
					"EmptyViewModel.cs"));

		act
			.Should()
			.Throw<InvalidOperationException>(
				"a zero-byte named file would be scanned as holding nothing, and a fact over it passes vacuously")
			.Which
			.Message
			.Should()
			.Contain(
				empty,
				"the message must name the empty file");
	}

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

	private static string WriteFile(
		string directory,
		string name,
		string text)
	{
		var path = Path.Combine(
			directory,
			name);

		File.WriteAllText(
			path,
			text);

		return path;
	}

	private DirectoryInfo NewTemporaryRoot()
	{
		var root = Directory.CreateTempSubdirectory("dm-sourcereader-");

		_temporaryRoots.Add(root);

		return root;
	}
}
