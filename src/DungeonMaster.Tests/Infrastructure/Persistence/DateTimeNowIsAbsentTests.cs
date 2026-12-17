using AwesomeAssertions;
using DungeonMaster.Tests.App.Theme;

namespace DungeonMaster.Tests.Infrastructure.Persistence;

/// <summary>
///		Enforces the persistence rule in docs/persistence-contract.md (section 2) that nothing may introduce the local-time clock read named by <see cref="RuleToken"/>.
///		The "these are UTC" invariant lives in <c>Entity</c>, and a single local-time read anywhere in src would write a timestamp the store cannot tell apart from a UTC one.
///		The scan is ordinal and line-based, and comment lines count, because the rule forbids the token itself rather than only its use as an expression.
/// </summary>
public sealed class DateTimeNowIsAbsentTests
{
	/// <summary>
	///		The token the rule forbids.
	///		Declared once; every scan for the rule reads it from here.
	/// </summary>
	private const string RuleToken = "DateTime.Now";

	/// <summary>
	///		The positive control's token, which src is known to contain, so a scan that reads no file content cannot pass as a clean result.
	/// </summary>
	private const string ControlToken = "DateTime.UtcNow";

	/// <summary>
	///		The extension that selects the scanned population.
	///		The only place the population's file type is chosen.
	/// </summary>
	private const string SourceExtension = ".cs";

	/// <summary>
	///		The 1-based line of <see cref="MustFailFixture"/> that holds the forbidden token, and the only line of it that holds any <c>DateTime.</c> member access.
	/// </summary>
	private const int MustFailFixtureLine = 6;

	/// <summary>
	///		A source fixture holding the forbidden token on exactly one line, <see cref="MustFailFixtureLine"/>.
	/// </summary>
	private const string MustFailFixture =
		"""
		namespace Fixture;

		public static class Clock
		{
			public static object Read() =>
				DateTime.Now;
		}
		""";

	/// <summary>
	///		A near-miss fixture holding the UTC clock read, which shares the forbidden token's type name and ends in the same member suffix but never contains the forbidden token.
	/// </summary>
	private const string NearMissFixture =
		"""
		namespace Fixture;

		public static class Clock
		{
			public static object Read() =>
				DateTime.UtcNow;
		}
		""";

	/// <summary>
	///		Verifies that scanning a fixture holding the forbidden token on one line reports exactly one finding, at that line.
	/// </summary>
	[Fact]
	public void Scan_WhenTheFixtureHoldsTheForbiddenTokenOnOneLine_ReportsExactlyThatLine()
	{
		// Act
		var findings = FindLinesContaining(
			SplitLines(MustFailFixture),
			nameof(MustFailFixture),
			RuleToken);

		// Assert
		findings
			.Should()
			.Equal(new Finding(
				nameof(MustFailFixture),
				MustFailFixtureLine));
	}

	/// <summary>
	///		Verifies that scanning a fixture holding only the UTC clock read reports nothing.
	/// </summary>
	[Fact]
	public void Scan_WhenTheFixtureHoldsOnlyTheUtcClockRead_ReportsNothing()
	{
		// Act
		var findings = FindLinesContaining(
			SplitLines(NearMissFixture),
			nameof(NearMissFixture),
			RuleToken);

		// Assert
		findings
			.Should()
			.BeEmpty();
	}

	/// <summary>
	///		Verifies that no C# source file under src, outside build output and other than this file, contains the forbidden token.
	///		Guards first that exactly this file was excluded, that the population is non-empty and that a control token known to be in <c>Entity.cs</c> is found, so a vacuous scan cannot pass.
	/// </summary>
	[Fact]
	public void SourceTree_WhenEveryCSharpFileUnderSrcIsScanned_ContainsTheForbiddenTokenNowhere()
	{
		// Arrange
		var sourceRoot = Path.Combine(
			RepoPaths.Root,
			"src");

		var thisFile = Path.Combine(
			sourceRoot,
			"DungeonMaster.Tests",
			"Infrastructure",
			"Persistence",
			"DateTimeNowIsAbsentTests.cs");

		var entityFile = Path.Combine(
			sourceRoot,
			"DungeonMaster.Domain",
			"Entities",
			"Entity.cs");

		var everySourceFile = SourceFilesUnder(sourceRoot);
		var population = everySourceFile
			.Where(path =>
				!string.Equals(
					path,
					thisFile,
					StringComparison.Ordinal))
			.ToList();

		// Act
		var controlFindings = ScanFiles(
			population,
			ControlToken);

		var findings = ScanFiles(
			population,
			RuleToken);

		// Assert
		(everySourceFile.Count - population.Count)
			.Should()
			.Be(
				1,
				$"exactly one path, this test's own source file '{thisFile}', is excluded because it holds the must-fail fixture; "
				+ "any other count means the file moved or was renamed, and the scan would either read nothing or read itself");

		population
			.Should()
			.NotBeEmpty(
				$"a scan over no '{SourceExtension}' files under '{sourceRoot}' would report a clean result while checking nothing");

		controlFindings
			.Select(finding =>
				finding.Origin)
			.Should()
			.Contain(
				entityFile,
				$"the control token '{ControlToken}' is written in '{entityFile}', so finding it proves the population's contents were read");

		findings
			.Select(finding =>
				$"{finding.Origin}:{finding.LineNumber}")
			.Should()
			.BeEmpty(
				$"docs/persistence-contract.md forbids '{RuleToken}' anywhere in src; each finding is a file path and the 1-based line holding the token");
	}

	/// <summary>
	///		Reports each line that contains the token, by ordinal comparison.
	/// </summary>
	/// <param name="lines">
	///		The source lines, in order.
	/// </param>
	/// <param name="origin">
	///		The name each finding reports as its source, a file path or a fixture name.
	/// </param>
	/// <param name="token">
	///		The text to search each line for.
	/// </param>
	/// <returns>
	///		One finding per line containing <paramref name="token"/>, carrying <paramref name="origin"/> and the 1-based line number.
	/// </returns>
	private static IReadOnlyList<Finding> FindLinesContaining(
		IEnumerable<string> lines,
		string origin,
		string token) =>
			lines
				.Select((line, index) =>
					(Line: line, LineNumber: index + 1))
				.Where(numbered =>
					numbered.Line.Contains(
						token,
						StringComparison.Ordinal))
				.Select(numbered =>
					new Finding(
						origin,
						numbered.LineNumber))
				.ToList();

	/// <summary>
	///		Scans every file for the token, each file's path serving as its findings' origin.
	/// </summary>
	/// <param name="paths">
	///		The files to scan.
	/// </param>
	/// <param name="token">
	///		The text to search each line for.
	/// </param>
	/// <returns>
	///		Every finding across all of the files.
	/// </returns>
	private static IReadOnlyList<Finding> ScanFiles(
		IEnumerable<string> paths,
		string token) =>
			paths
				.SelectMany(path =>
					FindLinesContaining(
						File.ReadLines(path),
						path,
						token))
				.ToList();

	/// <summary>
	///		Returns every file under the root whose extension is <see cref="SourceExtension"/>, excluding any path with an <c>obj</c> or <c>bin</c> directory segment.
	/// </summary>
	/// <param name="root">
	///		The directory to enumerate recursively.
	/// </param>
	/// <returns>
	///		The matching paths in ordinal order.
	///		Empty when nothing matches; the caller guards against that.
	/// </returns>
	private static IReadOnlyList<string> SourceFilesUnder(string root) =>
		Directory
			.EnumerateFiles(
				root,
				"*",
				SearchOption.AllDirectories)
			.Where(path =>
				string.Equals(
					Path.GetExtension(path),
					SourceExtension,
					StringComparison.Ordinal))
			.Where(path =>
				!IsUnderBuildOutput(
					root,
					path))
			.OrderBy(
				path =>
					path,
				StringComparer.Ordinal)
			.ToList();

	/// <summary>
	///		Determines whether any directory segment between the root and the file is <c>obj</c> or <c>bin</c>.
	/// </summary>
	/// <param name="root">
	///		The directory the path was enumerated from.
	/// </param>
	/// <param name="path">
	///		The file path to test.
	/// </param>
	/// <returns>
	///		<see langword="true"/> when the path lies under an <c>obj</c> or <c>bin</c> directory; otherwise <see langword="false"/>.
	/// </returns>
	private static bool IsUnderBuildOutput(
		string root,
		string path)
	{
		var segments = Path
			.GetRelativePath(
				root,
				path)
			.Split(
				Path.DirectorySeparatorChar,
				Path.AltDirectorySeparatorChar);

		return segments
			.Take(segments.Length - 1)
			.Any(segment =>
				segment is "obj" or "bin");
	}

	/// <summary>
	///		Splits a fixture into its lines, whatever line endings the source file gave the literal.
	/// </summary>
	/// <param name="fixture">
	///		The fixture text.
	/// </param>
	/// <returns>
	///		The fixture's lines, in order.
	/// </returns>
	private static string[] SplitLines(string fixture) =>
		fixture
			.ReplaceLineEndings("\n")
			.Split('\n');

	/// <summary>
	///		A line that contains the searched token.
	/// </summary>
	/// <param name="Origin">
	///		The file path or fixture name the line came from.
	/// </param>
	/// <param name="LineNumber">
	///		The 1-based line number.
	/// </param>
	private sealed record Finding(
		string Origin,
		int LineNumber);
}
