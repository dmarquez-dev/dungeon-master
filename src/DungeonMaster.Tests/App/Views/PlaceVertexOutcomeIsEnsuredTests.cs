using AwesomeAssertions;
using DungeonMaster.Tests.App.Theme;

namespace DungeonMaster.Tests.App.Views;

/// <summary>
///		Source-scanning fact that pins every <c>PlaceVertex(</c> call in the application sources to an immediately following <c>.EnsurePlacementOutcome()</c>, so that a placement outcome the caller does not handle is surfaced rather than silently dropped.
/// </summary>
/// <remarks>
///		<para>
///		The test project targets <c>net10.0</c> and cannot reference the multi-targeted application project, so this reads the application sources from disk through <see cref="RepoPaths.ReadAppSources(string)"/>.
///		The detector itself is a predicate over source text, reachable without the file system, so the fixtures below exercise it on constructed input and show that the scan can fail rather than merely observing it pass.
///		</para>
/// </remarks>
public class PlaceVertexOutcomeIsEnsuredTests
{
	private const string CallToken = "PlaceVertex(";

	private const string GuardToken = ".EnsurePlacementOutcome()";

	// F1. A call whose result is used without the guard.
	private const string UnguardedCall = "var result = session.PlaceVertex(snapped);";

	// F2. Nested parentheses in the argument, followed by something other than the guard.
	private const string NestedUnguardedCall = "var result = session.PlaceVertex(Snap(point.X, point.Y)).ToString();";

	// F3. Nested parentheses in the argument, followed by the guard. A detector that closed the
	// call at the first ")" would see ")" after it and report this line.
	private const string NestedGuardedCall = "var result = session.PlaceVertex(Snap(point.X, point.Y)).EnsurePlacementOutcome();";

	// F4. The guard on the line after the call, the shape a formatter produces for a long chain.
	private const string GuardOnTheNextLine = "\t\t\tsession.PlaceVertex(snapped)\r\n\t\t\t\t.EnsurePlacementOutcome();";

	// F5. A comment that mentions the call. It is not code, so it is not a call site.
	private const string CommentMentioningTheCall = "\t\t\t// PlaceVertex(snapped) is guarded below";

	/// <summary>
	///		Asserts that the application sources hold at least one <c>PlaceVertex(</c> call, and that every one of them is followed by <c>.EnsurePlacementOutcome()</c>.
	/// </summary>
	/// <remarks>
	///		The containment check keeps the fact from passing vacuously: a rename of the call would leave the scan with nothing to judge, and that is reported as a failure, not a pass.
	/// </remarks>
	[Fact]
	public void TheAppSourcesHoldAPlaceVertexCallAndEveryOneIsFollowedByEnsurePlacementOutcome()
	{
		var calls = RepoPaths.ReadAppSources("*.cs")
			.SelectMany(source =>
				PlaceVertexCalls(
					Path.GetRelativePath(
						RepoPaths.AppRoot,
						source.Path),
					source.Text))
			.ToList();

		calls
			.Should()
			.NotBeEmpty(
				"the application calls {0} at least once; finding none means the call was renamed or moved and this scan no longer guards anything",
				CallToken);

		var unensured = calls
			.Where(call =>
				!call.IsEnsured)
			.Select(call =>
				call.Location)
			.ToList();

		unensured
			.Should()
			.BeEmpty(
				"every {0} call must be followed by {1}, but {2} call(s) are not, at {3}",
				CallToken,
				GuardToken,
				unensured.Count,
				string.Join(
					", ",
					unensured));
	}

	/// <summary>
	///		F1: an unguarded call is reported once, as file:line plus the trimmed line.
	/// </summary>
	[Fact]
	public void TheDetectorReportsACallWhoseResultIsNotEnsured()
	{
		UnensuredFindings(
			"fixture.cs",
			$"\t\t\t{UnguardedCall}")
			.Should()
			.ContainSingle()
			.Which
			.Should()
			.Be($"fixture.cs:1: {UnguardedCall}");
	}

	/// <summary>
	///		F2: a call with a nested argument, followed by something other than the guard, is reported once.
	/// </summary>
	[Fact]
	public void TheDetectorReportsANestedArgumentCallFollowedBySomethingOtherThanTheGuard()
	{
		UnensuredFindings(
			"fixture.cs",
			$"\t\t\t{NestedUnguardedCall}")
			.Should()
			.ContainSingle()
			.Which
			.Should()
			.Be($"fixture.cs:1: {NestedUnguardedCall}");
	}

	/// <summary>
	///		F3: a call with a nested argument, followed by the guard, is not reported.
	///		The call is closed at its balanced parenthesis, not at the first one.
	/// </summary>
	[Fact]
	public void TheDetectorDoesNotReportANestedArgumentCallFollowedByTheGuard()
	{
		UnensuredFindings(
			"fixture.cs",
			$"\t\t\t{NestedGuardedCall}")
			.Should()
			.BeEmpty(
				"'{0}' is followed by {1} once its balanced closing parenthesis is found",
				NestedGuardedCall,
				GuardToken);
	}

	/// <summary>
	///		F4: a call whose guard sits on the next line, after a line break and tabs, is not reported.
	/// </summary>
	[Fact]
	public void TheDetectorDoesNotReportACallWhoseGuardIsOnTheNextLine()
	{
		UnensuredFindings(
			"fixture.cs",
			GuardOnTheNextLine)
			.Should()
			.BeEmpty(
				"only whitespace separates the call from {0}",
				GuardToken);
	}

	/// <summary>
	///		F5: a comment line that mentions the call is not reported.
	/// </summary>
	[Fact]
	public void TheDetectorDoesNotReportACallMentionedInACommentLine()
	{
		UnensuredFindings(
			"fixture.cs",
			CommentMentioningTheCall)
			.Should()
			.BeEmpty(
				"'{0}' is a comment, not a call site",
				CommentMentioningTheCall.Trim());
	}

	/// <summary>
	///		The locations of every call the detector reports as not followed by the guard.
	/// </summary>
	internal static IReadOnlyList<string> UnensuredFindings(
		string fileName,
		string text) =>
			PlaceVertexCalls(
				fileName,
				text)
				.Where(call =>
					!call.IsEnsured)
				.Select(call =>
					call.Location)
				.ToList();

	/// <summary>
	///		The detector: a predicate over text, reachable without touching the file system so that it can be exercised against constructed input as well as against the real checkout.
	/// </summary>
	/// <remarks>
	///		<para>
	///		Every <c>PlaceVertex(</c> on a line whose trimmed form does not start with <c>//</c>, <c>/*</c> or <c>*</c> is a call.
	///		Its closing parenthesis is found by balancing nested parentheses, possibly across lines, and the call is ensured when the next non-whitespace text after that parenthesis is <c>.EnsurePlacementOutcome()</c>.
	///		</para>
	/// </remarks>
	/// <param name="fileName">
	///		The name reported alongside each call.
	/// </param>
	/// <param name="text">
	///		The source text to scan.
	/// </param>
	internal static IReadOnlyList<(string Location, bool IsEnsured)> PlaceVertexCalls(
		string fileName,
		string text)
	{
		var calls = new List<(string Location, bool IsEnsured)>();
		var lines = text.Split('\n');
		var lineStart = 0;

		for (var lineIndex = 0; lineIndex < lines.Length; lineIndex++)
		{
			var line = lines[lineIndex];

			if (!IsCommentLine(line))
			{
				var tokenIndex = line.IndexOf(
					CallToken,
					StringComparison.Ordinal);

				while (tokenIndex >= 0)
				{
					var openIndex = lineStart + tokenIndex + CallToken.Length - 1;
					var closeIndex = MatchingCloseParenthesis(
						text,
						openIndex);

					calls.Add(
						(
							Location: $"{fileName}:{lineIndex + 1}: {line.Trim()}",
							IsEnsured: closeIndex >= 0 && IsFollowedByGuard(
								text,
								closeIndex + 1)));

					tokenIndex = line.IndexOf(
						CallToken,
						tokenIndex + CallToken.Length,
						StringComparison.Ordinal);
				}
			}

			lineStart += line.Length + 1;
		}

		return calls;
	}

	/// <summary>
	///		Whether a line is a comment line: its trimmed form starts with <c>//</c>, <c>/*</c> or <c>*</c>.
	/// </summary>
	internal static bool IsCommentLine(string line)
	{
		var trimmed = line.TrimStart();

		return trimmed.StartsWith(
			"//",
			StringComparison.Ordinal)
			|| trimmed.StartsWith(
				"/*",
				StringComparison.Ordinal)
			|| trimmed.StartsWith('*');
	}

	/// <summary>
	///		The index of the parenthesis that closes the one at <paramref name="openIndex"/>, or <c>-1</c> when the text ends first.
	/// </summary>
	private static int MatchingCloseParenthesis(
		string text,
		int openIndex)
	{
		var depth = 0;

		for (var index = openIndex; index < text.Length; index++)
		{
			if (text[index] == '(')
			{
				depth++;
			}
			else if (text[index] == ')')
			{
				depth--;

				if (depth == 0)
				{
					return index;
				}
			}
		}

		return -1;
	}

	/// <summary>
	///		Whether the next non-whitespace text from <paramref name="startIndex"/> is the guard.
	/// </summary>
	private static bool IsFollowedByGuard(
		string text,
		int startIndex)
	{
		var index = startIndex;

		while (index < text.Length && char.IsWhiteSpace(text[index]))
		{
			index++;
		}

		return text.AsSpan(index).StartsWith(
			GuardToken,
			StringComparison.Ordinal);
	}
}
