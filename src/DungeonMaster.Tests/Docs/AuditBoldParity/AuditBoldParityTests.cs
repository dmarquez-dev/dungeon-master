using System.Text;
using DungeonMaster.Tests.App.Theme;
using FluentAssertions;

namespace DungeonMaster.Tests.Docs.AuditBoldParity;

/// <summary>
///		Guards the AMENDED blocks of the audit record in <c>docs/audit</c> against a bold marker that does not pair, which renders as literal asterisks.
///		The production fact scans every markdown file in <c>docs/audit</c>, and the fixture facts show the shared rule flagging the defective shapes and allowing the shapes that render.
///		Every fact reads its files through <see cref="RepoPaths.ReadAppSources(string, string)"/> and decides through <see cref="BoldParityScanner.Scan"/>, so each fixture exercises the production read path.
/// </summary>
public sealed class AuditBoldParityTests : IDisposable
{
	/// <summary>
	///		The line every fixture puts before its first opener, so that an opener's reported line number is not trivially 1.
	/// </summary>
	private const string Preamble = "# Fixture\r\n\r\n";

	/// <summary>
	///		The opener line every fixture's first block starts with: one even paragraph's worth of bold markers.
	/// </summary>
	private const string Opener = "**[AMENDED x -- h.**";

	/// <summary>
	///		The temporary directories this instance created, removed when it is disposed.
	/// </summary>
	private readonly List<DirectoryInfo> _temporaryRoots = [];

	[Fact]
	public void NoAmendedBlockInTheAuditRecordHasAParagraphWithAnUnpairedBoldMarker()
	{
		var sources = RepoPaths.ReadAppSources(
			Path.Combine(
				RepoPaths.Root,
				"docs",
				"audit"),
			"*.md");

		var blocks = BoldParityScanner.Scan(sources);

		blocks
			.Should()
			.NotBeEmpty("the audit record holds AMENDED blocks, so a scan that finds none has not scanned it");

		var flagged = blocks
			.Where(block =>
				block.IsFlagged)
			.ToList();

		flagged
			.Should()
			.BeEmpty(
				"a bold marker that does not pair within its paragraph renders as literal asterisks, and these blocks hold one (path:opener line): {0}",
				string.Join(
					"; ",
					flagged.Select(block =>
						$"{block.Path}:{block.OpenerLineNumber}")));
	}

	[Fact]
	public void ScanFlagsABlockWhoseCloserEndsWithAnUnpairedBoldMarkerAfterAClosedBold()
	{
		var path = WriteFixture(
			Preamble
			+ Opener + "\r\n"
			+ "body **b.**]**\r\n");

		BoldParityScanner
			.Scan(ReadFixtures(path))
			.Should()
			.Equal(
				[
					new AmendedBlock(
						path,
						3,
						true),
				],
				"the bold after body closes at b., so the final marker of the closer is unpaired");
	}

	[Fact]
	public void ScanDoesNotFlagABlockWhoseCodeSpanHoldsBoldMarkers()
	{
		var path = WriteFixture(
			Preamble
			+ Opener + "\r\n"
			+ "body **b** `**c**`.**]**\r\n");

		BoldParityScanner
			.Scan(ReadFixtures(path))
			.Should()
			.Equal(
				[
					new AmendedBlock(
						path,
						3,
						false),
				],
				"the markers inside the code span render as code, and every marker outside it pairs");
	}

	[Fact]
	public void ScanDoesNotFlagABlockWhoseCodeSpanHoldsAnOddNumberOfBoldMarkers()
	{
		var path = WriteFixture(
			Preamble
			+ Opener + "\r\n"
			+ "body **b** `**c`.**]**\r\n");

		BoldParityScanner
			.Scan(ReadFixtures(path))
			.Should()
			.Equal(
				[
					new AmendedBlock(
						path,
						3,
						false),
				],
				"the one marker inside the code span renders as code, and every marker outside it pairs");
	}

	[Fact]
	public void ScanDoesNotFlagABlockWhoseCodeSpanOpensOnOneLineAndClosesOnTheNext()
	{
		var path = WriteFixture(
			Preamble
			+ Opener + "\r\n"
			+ "note **5**. **true count `:12,\r\n"
			+ ":55`**, with `<p>` at `:81`.]\r\n");

		BoldParityScanner
			.Scan(ReadFixtures(path))
			.Should()
			.Equal(
				[
					new AmendedBlock(
						path,
						3,
						false),
				],
				"the code span runs from the backtick before :12, to the one after :55 across the line break, and the marker after it closes the bold opened before it");
	}

	[Fact]
	public void ScanFlagsABlockWhoseFinalParagraphOpensNoBoldButEndsWithABoldMarker()
	{
		var path = WriteFixture(
			Preamble
			+ Opener + " **Was:** a.\r\n"
			+ "\r\n"
			+ "Now b, unchanged.]**\r\n");

		BoldParityScanner
			.Scan(ReadFixtures(path))
			.Should()
			.Equal(
				[
					new AmendedBlock(
						path,
						3,
						true),
				],
				"the opener's paragraph pairs its markers, and the final paragraph holds one marker that nothing opened");
	}

	[Fact]
	public void ScanFlagsABlockWithTwoOddParagraphsWhoseMarkerCountsSumToAnEvenNumber()
	{
		var path = WriteFixture(
			Preamble
			+ Opener + " **a\r\n"
			+ "\r\n"
			+ "b** c.]\r\n");

		BoldParityScanner
			.Scan(ReadFixtures(path))
			.Should()
			.Equal(
				[
					new AmendedBlock(
						path,
						3,
						true),
				],
				"bold cannot cross the blank line, so each paragraph holds an unpaired marker although the block's total is even");
	}

	[Fact]
	public void ScanDoesNotFlagABlockWhoseOnlyUnpairedBoldMarkerIsInsideFencedCode()
	{
		var path = WriteFixture(
			Preamble
			+ Opener + "\r\n"
			+ "```\r\n"
			+ "x ** y]\r\n"
			+ "```\r\n"
			+ "body.]\r\n");

		BoldParityScanner
			.Scan(ReadFixtures(path))
			.Should()
			.Equal(
				[
					new AmendedBlock(
						path,
						3,
						false),
				],
				"fenced lines render as code, so neither their marker nor their closing bracket takes part");
	}

	[Fact]
	public void ScanFlagsABlockThatIsStillOpenAtTheEndOfTheFile()
	{
		var path = WriteFixture(
			Preamble
			+ Opener + "\r\n"
			+ "body **b.**\r\n");

		BoldParityScanner
			.Scan(ReadFixtures(path))
			.Should()
			.Equal(
				[
					new AmendedBlock(
						path,
						3,
						true),
				],
				"the block has no closer before the end of the file");
	}

	[Fact]
	public void ScanFlagsABlockThatIsStillOpenWhenTheNextOpenerIsMet()
	{
		var path = WriteFixture(
			Preamble
			+ Opener + "\r\n"
			+ "body **b.**\r\n"
			+ Opener + "\r\n"
			+ "body.]\r\n");

		BoldParityScanner
			.Scan(ReadFixtures(path))
			.Should()
			.Equal(
				[
					new AmendedBlock(
						path,
						3,
						true),
					new AmendedBlock(
						path,
						5,
						false),
				],
				"the first block has no closer before the second opener, and the second block closes and pairs its markers");
	}

	[Fact]
	public void ScanDoesNotFlagABlockWithAnItalicMarkerOnEachSideOfACodeSpan()
	{
		var path = WriteFixture(
			Preamble
			+ Opener + "\r\n"
			+ "body *`a`*.]\r\n");

		BoldParityScanner
			.Scan(ReadFixtures(path))
			.Should()
			.Equal(
				[
					new AmendedBlock(
						path,
						3,
						false),
				],
				"the single asterisks either side of the code span render as italic, and are not one bold marker");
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
	///		The path of the fixture file, which is the only markdown file in its directory.
	/// </param>
	private static IReadOnlyList<(string Path, string Text)> ReadFixtures(string path) =>
		RepoPaths.ReadAppSources(
			Path.GetDirectoryName(path)!,
			"*.md");

	/// <summary>
	///		Writes the supplied text, encoded as UTF-8 without a byte order mark and otherwise unchanged, to a file named <c>Fixture.md</c> in a fresh temporary directory and returns its path.
	/// </summary>
	/// <param name="text">
	///		The exact text of the file, its CRLF line terminators included.
	/// </param>
	private string WriteFixture(string text)
	{
		var path = Path.Combine(
			NewTemporaryRoot().FullName,
			"Fixture.md");

		File.WriteAllBytes(
			path,
			Encoding.UTF8.GetBytes(text));

		return path;
	}

	/// <summary>
	///		Creates a fresh temporary directory for one fact and records it for removal.
	/// </summary>
	private DirectoryInfo NewTemporaryRoot()
	{
		var root = Directory.CreateTempSubdirectory("dm-auditbold-");

		_temporaryRoots.Add(root);

		return root;
	}
}
