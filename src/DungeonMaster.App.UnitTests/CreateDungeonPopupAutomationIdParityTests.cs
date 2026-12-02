using System.Text.RegularExpressions;
using System.Xml.Linq;

using FluentAssertions;

namespace DungeonMaster.App.UnitTests;

/// <summary>
///		Drift guard between the AutomationIds the create-dungeon popup declares and the literals the Appium harness finds them by.
/// </summary>
/// <remarks>
///		<para>
///		<c>DungeonMaster.App.UiTests</c> has no reference to <c>DungeonMaster.App</c>, so <c>FloorSidebarAutomationTests</c> restates the popup's name-entry and confirm-button ids as literals.
///		That project also sits outside <c>src/DungeonMaster.sln</c>, and its Appium facts run only where an Appium server is available.
///		Without this guard, an id renamed on either side would surface only as a 15-second element timeout at the next human Appium run.
///		</para>
///		<para>
///		Both sides are read from source at run time.
///		The popup's elements are found by their MAUI element name and the binding in the markup, never by their AutomationId, and the XAML is parsed so that bindings quoted inside an XML comment are not elements.
///		A fact never passes, returns early or skips when it cannot find what it compares: it fails, naming the path it read.
///		</para>
/// </remarks>
public sealed class CreateDungeonPopupAutomationIdParityTests
{
	/// <summary>
	///		The XML namespace of the MAUI controls in the popup's markup.
	/// </summary>
	private static readonly XNamespace MauiNamespace = "http://schemas.microsoft.com/dotnet/2021/maui";

	/// <summary>
	///		The harness source file, relative to the repository root.
	/// </summary>
	private static readonly string HarnessRelativePath =
		Path.Combine(
			"src",
			"DungeonMaster.App.UiTests",
			"FloorSidebarAutomationTests.cs");

	/// <summary>
	///		The popup markup file, relative to the repository root.
	/// </summary>
	private static readonly string PopupRelativePath =
		Path.Combine(
			"src",
			"DungeonMaster.App",
			"Views",
			"CreateDungeonPopup",
			"CreateDungeonPopup.xaml");

	/// <summary>
	///		Asserts that the literal of the harness's <c>CreateDungeonNameEntryId</c> const equals the AutomationId of the popup's one <c>Entry</c> whose <c>Text</c> binds <c>Name</c>, compared ordinally.
	/// </summary>
	[Fact]
	public void TheHarnessNameEntryIdLiteralEqualsTheAutomationIdOfThePopupEntryBoundToName()
	{
		AssertHarnessLiteralEqualsPopupAutomationId(
			"CreateDungeonNameEntryId",
			"Entry",
			"Text",
			"Name");
	}

	/// <summary>
	///		Asserts that the literal of the harness's <c>CreateDungeonConfirmButtonId</c> const equals the AutomationId of the popup's one <c>Button</c> whose <c>Command</c> binds <c>CreateCommand</c>, compared ordinally.
	/// </summary>
	[Fact]
	public void TheHarnessConfirmButtonIdLiteralEqualsTheAutomationIdOfThePopupButtonBoundToCreateCommand()
	{
		AssertHarnessLiteralEqualsPopupAutomationId(
			"CreateDungeonConfirmButtonId",
			"Button",
			"Command",
			"CreateCommand");
	}

	/// <summary>
	///		Asserts that the harness declares the named const exactly once, that the popup holds exactly one matching element, and that the two ids are equal.
	/// </summary>
	/// <param name="constantName">
	///		The name of the <c>const string</c> the harness declares.
	/// </param>
	/// <param name="elementName">
	///		The local name of the MAUI element in the popup's markup.
	/// </param>
	/// <param name="bindingAttribute">
	///		The attribute of that element that carries the identifying binding.
	/// </param>
	/// <param name="bindingPath">
	///		The binding path that identifies the element.
	/// </param>
	private static void AssertHarnessLiteralEqualsPopupAutomationId(
		string constantName,
		string elementName,
		string bindingAttribute,
		string bindingPath)
	{
		var repositoryRoot = RepositoryRoot();

		var harnessPath = Path.Combine(
			repositoryRoot,
			HarnessRelativePath);

		var popupPath = Path.Combine(
			repositoryRoot,
			PopupRelativePath);

		File.Exists(harnessPath)
			.Should()
			.BeTrue(
				$"the harness declares {constantName} in '{harnessPath}', and a missing file "
				+ "cannot be shown to agree with the popup");

		File.Exists(popupPath)
			.Should()
			.BeTrue(
				$"the popup declares the AutomationId the harness's {constantName} restates in '{popupPath}', "
				+ "and a missing file cannot be shown to agree with the harness");

		var declarations = Regex.Matches(
			File.ReadAllText(harnessPath),
			$@"\bconst\s+string\s+{constantName}\s*=\s*""(?<value>[^""]*)""\s*;");

		declarations
			.Should()
			.ContainSingle(
				$"'{harnessPath}' must declare exactly one 'const string {constantName}' assigned a "
				+ "string literal; without it there is nothing to compare with the popup's AutomationId");

		var harnessId = declarations[0].Groups["value"].Value;

		var matches = XDocument
			.Load(popupPath)
			.Descendants(MauiNamespace + elementName)
			.Where(element =>
				string.Equals(
					BindingPathOf((string?)element.Attribute(bindingAttribute)),
					bindingPath,
					StringComparison.Ordinal))
			.ToList();

		matches
			.Should()
			.ContainSingle(
				$"'{popupPath}' must hold exactly one MAUI {elementName} whose {bindingAttribute} binds "
				+ $"{bindingPath}; without it there is nothing to compare with the harness's {constantName}");

		var popupId = (string?)matches[0].Attribute("AutomationId");

		string.Equals(
				harnessId,
				popupId,
				StringComparison.Ordinal)
			.Should()
			.BeTrue(
				$"'{harnessPath}' declares {constantName} as '{harnessId}', and the {elementName} whose "
				+ $"{bindingAttribute} binds {bindingPath} in '{popupPath}' has the AutomationId "
				+ $"'{popupId ?? "(none)"}'; the Appium harness would no longer find that element");
	}

	/// <summary>
	///		Returns the path of a <c>Binding</c> markup extension, or null when the value is not one.
	/// </summary>
	/// <param name="attributeValue">
	///		The raw attribute value, which may be null when the element does not carry the attribute.
	/// </param>
	private static string? BindingPathOf(string? attributeValue)
	{
		if (attributeValue is null)
		{
			return null;
		}

		var binding = Regex.Match(
			attributeValue,
			@"^\s*\{\s*Binding\s+(?:Path\s*=\s*)?(?<path>[^,\s}]+)");

		return binding.Success ? binding.Groups["path"].Value : null;
	}

	/// <summary>
	///		Returns the repository root: the first ancestor of <see cref="AppContext.BaseDirectory"/> holding both a <c>.git</c> entry, a directory in a clone or a file in a linked worktree, and a <c>src/DungeonMaster.App</c> directory.
	/// </summary>
	private static string RepositoryRoot()
	{
		for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
		{
			var gitEntry = Path.Combine(
				directory.FullName,
				".git");

			var appProject = Path.Combine(
				directory.FullName,
				"src",
				"DungeonMaster.App");

			if ((Directory.Exists(gitEntry) || File.Exists(gitEntry)) && Directory.Exists(appProject))
			{
				return directory.FullName;
			}
		}

		throw new InvalidOperationException(
			$"No ancestor of '{AppContext.BaseDirectory}' holds both a '.git' entry and a "
			+ "'src/DungeonMaster.App' directory, so the harness and popup sources cannot be read.");
	}
}
