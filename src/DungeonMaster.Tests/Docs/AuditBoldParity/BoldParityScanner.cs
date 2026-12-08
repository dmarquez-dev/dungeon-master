using System.Text;

namespace DungeonMaster.Tests.Docs.AuditBoldParity;

/// <summary>
///		Finds the AMENDED blocks of markdown audit files and decides, for each, whether its bold markers can render.
///		It is the one decision procedure every audit bold-parity fact shares, so the production scan and each fixture exercise the same rule.
///		The rule is BP as the contract <c>C2-bold-parity.md</c> of session <c>20261208-1755-audit-record-sweep</c> defines it in its section 1.
/// </summary>
internal static class BoldParityScanner
{
	/// <summary>
	///		The prefix of a line that opens or closes fenced code.
	/// </summary>
	private const string Fence = "```";

	/// <summary>
	///		The prefix, after leading whitespace, of an opener line.
	/// </summary>
	private const string OpenerPrefix = "**[";

	/// <summary>
	///		The text an opener line must contain.
	/// </summary>
	private const string AmendedMarker = "[AMENDED";

	/// <summary>
	///		The ending, after trailing whitespace, of a closer line that ends in bold, which the opener line itself may carry.
	/// </summary>
	private const string BoldCloser = "]**";

	/// <summary>
	///		The ending, after trailing whitespace, of a closer line on any line after the opener.
	/// </summary>
	private const string PlainCloser = "]";

	/// <summary>
	///		The bold marker whose occurrences are counted.
	/// </summary>
	private const string BoldMarker = "**";

	/// <summary>
	///		The one character that replaces each code span, chosen so that it can never form part of a bold marker.
	/// </summary>
	private const char CodeSpanPlaceholder = 'C';

	/// <summary>
	///		Returns every AMENDED block across the supplied sources, each with its verdict.
	///		A file's text is split on line feed and a trailing carriage return is removed from each line.
	///		A line beginning with three backticks toggles fenced code, and fenced lines and the fence lines themselves take no part in anything below.
	///		An opener is a line, outside an open block, whose left-trimmed text starts <c>**[</c> and contains <c>[AMENDED</c>.
	///		A block closes at the first line, from the opener on, whose right-trimmed text ends <c>]**</c>, or, from the line after the opener on, ends <c>]</c>.
	///		A block is flagged when an opener is met while it is open, when it is still open at the end of its file, or when any of its paragraphs holds an odd number of bold markers outside code spans.
	/// </summary>
	/// <param name="sources">
	///		The files to scan, each as its path and its full text.
	/// </param>
	/// <returns>
	///		One element per block, in source order and then line order, carrying the file's path, the opener's 1-based line number and the verdict.
	/// </returns>
	internal static IReadOnlyList<AmendedBlock> Scan(IReadOnlyList<(string Path, string Text)> sources)
	{
		var blocks = new List<AmendedBlock>();

		foreach (var source in sources)
		{
			blocks.AddRange(
				ScanFile(
					source.Path,
					source.Text));
		}

		return blocks;
	}

	/// <summary>
	///		Returns every AMENDED block of one file, each with its verdict, in line order.
	/// </summary>
	/// <param name="path">
	///		The path of the file, carried into each block.
	/// </param>
	/// <param name="text">
	///		The full text of the file.
	/// </param>
	private static List<AmendedBlock> ScanFile(
		string path,
		string text)
	{
		var blocks = new List<AmendedBlock>();
		var lines = text.Split('\n');
		var isFenced = false;
		int? openerLineNumber = null;
		var blockLines = new List<string>();

		for (var index = 0; index < lines.Length; index++)
		{
			var line = WithoutTrailingCarriageReturn(lines[index]);

			if (IsFence(line))
			{
				isFenced = !isFenced;

				continue;
			}

			if (isFenced)
			{
				continue;
			}

			if (IsOpener(line))
			{
				if (openerLineNumber is not null)
				{
					blocks.Add(
						new AmendedBlock(
							path,
							openerLineNumber.Value,
							true));
				}

				openerLineNumber = index + 1;
				blockLines = [line];

				if (EndsWithTrimmed(
					line,
					BoldCloser))
				{
					blocks.Add(
						ClosedBlock(
							path,
							openerLineNumber.Value,
							blockLines));

					openerLineNumber = null;
				}

				continue;
			}

			if (openerLineNumber is null)
			{
				continue;
			}

			blockLines.Add(line);

			if (IsCloserAfterOpener(line))
			{
				blocks.Add(
					ClosedBlock(
						path,
						openerLineNumber.Value,
						blockLines));

				openerLineNumber = null;
			}
		}

		if (openerLineNumber is not null)
		{
			blocks.Add(
				new AmendedBlock(
					path,
					openerLineNumber.Value,
					true));
		}

		return blocks;
	}

	/// <summary>
	///		Returns a closed block with its verdict: flagged when any of its paragraphs holds an odd number of bold markers.
	///		Bold cannot cross a paragraph break, so the paragraph is the unit whose markers must pair.
	/// </summary>
	/// <param name="path">
	///		The path of the file that holds the block.
	/// </param>
	/// <param name="openerLineNumber">
	///		The 1-based line number of the block's opener.
	/// </param>
	/// <param name="blockLines">
	///		The block's non-fenced lines, from its opener to its closer, without line terminators.
	/// </param>
	private static AmendedBlock ClosedBlock(
		string path,
		int openerLineNumber,
		IReadOnlyList<string> blockLines)
	{
		var paragraphs = Paragraphs(blockLines);

		var isFlagged = paragraphs.Any(paragraph =>
			ParagraphBoldMarkerCount(paragraph) % 2 != 0);

		return new AmendedBlock(
			path,
			openerLineNumber,
			isFlagged);
	}

	/// <summary>
	///		Returns the number of bold markers in one paragraph once its code spans are replaced.
	///		The paragraph's lines are joined with line feed first, so a code span that opens on one line and closes on a later one is resolved as one span.
	/// </summary>
	/// <param name="paragraph">
	///		The paragraph's lines, without line terminators.
	/// </param>
	private static int ParagraphBoldMarkerCount(IReadOnlyList<string> paragraph)
	{
		var joined = string.Join(
			'\n',
			paragraph);

		return CountBoldMarkers(WithCodeSpansReplaced(joined));
	}

	/// <summary>
	///		Groups a block's lines into paragraphs, split at lines that are empty or hold only whitespace.
	/// </summary>
	/// <param name="blockLines">
	///		The block's non-fenced lines, without line terminators.
	/// </param>
	private static List<List<string>> Paragraphs(IReadOnlyList<string> blockLines)
	{
		var paragraphs = new List<List<string>>();
		var current = new List<string>();

		foreach (var line in blockLines)
		{
			if (string.IsNullOrWhiteSpace(line))
			{
				if (current.Count > 0)
				{
					paragraphs.Add(current);
				}

				current = [];

				continue;
			}

			current.Add(line);
		}

		if (current.Count > 0)
		{
			paragraphs.Add(current);
		}

		return paragraphs;
	}

	/// <summary>
	///		Returns the text with each code span, its backticks included, replaced by one placeholder character that is not an asterisk.
	///		Spans pair as CommonMark pairs them: a run of backticks opens a span that the next run of exactly the same length closes, across line breaks, and a run with no closing partner is literal text.
	///		A span is replaced rather than deleted, because deleting it would fuse an asterisk on each side into a bold marker that does not render.
	/// </summary>
	/// <param name="text">
	///		One paragraph's lines joined with line feed.
	/// </param>
	private static string WithCodeSpansReplaced(string text)
	{
		var result = new StringBuilder();
		var index = 0;

		while (index < text.Length)
		{
			if (text[index] != '`')
			{
				result.Append(text[index]);
				index++;

				continue;
			}

			var runEnd = BacktickRunEnd(
				text,
				index);

			var spanEnd = ClosingRunEnd(
				text,
				runEnd,
				runEnd - index);

			if (spanEnd < 0)
			{
				result.Append(
					text,
					index,
					runEnd - index);

				index = runEnd;

				continue;
			}

			result.Append(CodeSpanPlaceholder);
			index = spanEnd;
		}

		return result.ToString();
	}

	/// <summary>
	///		Returns the index just past the run of backticks that starts at the given index.
	/// </summary>
	/// <param name="text">
	///		The text that holds the run.
	/// </param>
	/// <param name="start">
	///		The index of the run's first backtick.
	/// </param>
	private static int BacktickRunEnd(
		string text,
		int start)
	{
		var end = start;

		while (end < text.Length && text[end] == '`')
		{
			end++;
		}

		return end;
	}

	/// <summary>
	///		Returns the index just past the first run of exactly the given number of backticks at or after the given index, or -1 when there is none.
	/// </summary>
	/// <param name="text">
	///		The text to search.
	/// </param>
	/// <param name="start">
	///		The index the search starts from.
	/// </param>
	/// <param name="length">
	///		The number of backticks the closing run must hold.
	/// </param>
	private static int ClosingRunEnd(
		string text,
		int start,
		int length)
	{
		var index = start;

		while (index < text.Length)
		{
			if (text[index] != '`')
			{
				index++;

				continue;
			}

			var runEnd = BacktickRunEnd(
				text,
				index);

			if (runEnd - index == length)
			{
				return runEnd;
			}

			index = runEnd;
		}

		return -1;
	}

	/// <summary>
	///		Returns the number of non-overlapping bold markers in the text, counted left to right.
	/// </summary>
	/// <param name="text">
	///		The text to count in.
	/// </param>
	private static int CountBoldMarkers(string text)
	{
		var count = 0;

		var index = text.IndexOf(
			BoldMarker,
			StringComparison.Ordinal);

		while (index >= 0)
		{
			count++;

			index = text.IndexOf(
				BoldMarker,
				index + BoldMarker.Length,
				StringComparison.Ordinal);
		}

		return count;
	}

	/// <summary>
	///		Returns whether the line opens or closes fenced code.
	/// </summary>
	/// <param name="line">
	///		One line, without its line terminator.
	/// </param>
	private static bool IsFence(string line) =>
		line.StartsWith(
			Fence,
			StringComparison.Ordinal);

	/// <summary>
	///		Returns whether a line after a block's opener closes the block, by ending <c>]**</c> or <c>]</c> once its trailing whitespace is removed.
	/// </summary>
	/// <param name="line">
	///		One non-fenced line after the opener, without its line terminator.
	/// </param>
	private static bool IsCloserAfterOpener(string line) =>
		EndsWithTrimmed(
			line,
			BoldCloser)
		|| EndsWithTrimmed(
			line,
			PlainCloser);

	/// <summary>
	///		Returns whether the line opens an AMENDED block.
	/// </summary>
	/// <param name="line">
	///		One non-fenced line, without its line terminator.
	/// </param>
	private static bool IsOpener(string line) =>
		line
			.TrimStart()
			.StartsWith(
				OpenerPrefix,
				StringComparison.Ordinal)
		&& line.Contains(
			AmendedMarker,
			StringComparison.Ordinal);

	/// <summary>
	///		Returns whether the line, with its trailing whitespace removed, ends with the given text.
	/// </summary>
	/// <param name="line">
	///		One line, without its line terminator.
	/// </param>
	/// <param name="ending">
	///		The text the line must end with.
	/// </param>
	private static bool EndsWithTrimmed(
		string line,
		string ending) =>
			line
				.TrimEnd()
				.EndsWith(
					ending,
					StringComparison.Ordinal);

	/// <summary>
	///		Returns the line without one trailing carriage return, or the line unchanged when it has none.
	/// </summary>
	/// <param name="line">
	///		One line of a file split on line feed.
	/// </param>
	private static string WithoutTrailingCarriageReturn(string line) =>
		line.EndsWith('\r')
			? line[..^1]
			: line;
}
