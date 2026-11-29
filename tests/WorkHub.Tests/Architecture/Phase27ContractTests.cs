using System.Text.RegularExpressions;
using System.Xml.Linq;
using WorkHub.Core.Settings;

namespace WorkHub.Tests.Architecture;

/// <summary>
/// Phase 27 structural contracts (proposal Revision 2 §6.4, TG27-C1–C5), read from the shipped XAML and sources as DATA. Nothing
/// is launched or rendered; the GUI cases GT27-1–10 stay a separate Windows run on a test profile.
/// </summary>
public sealed class Phase27ContractTests
{
    private static readonly XNamespace P = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";
    private static readonly XNamespace X = "http://schemas.microsoft.com/winfx/2006/xaml";
    private static readonly string RepoRoot = FindRepoRoot();

    private static string SrcFile(string relative) => Path.Combine(RepoRoot, "src", relative);

    private static XDocument Xaml(string relative) => XDocument.Load(SrcFile(Path.Combine("WorkHub.App", relative)));

    private static XElement Named(XDocument doc, string name) => doc.Descendants().Single(e => (string?)e.Attribute(X + "Name") == name);

    private static XElement Keyed(XDocument doc, string key) => doc.Descendants().Single(e => (string?)e.Attribute(X + "Key") == key);

    private static readonly Regex TreeFlag = new(@"^\{Binding TreeButtonVisible\[(\w+)\], Converter=\{StaticResource BoolToVisibility\}\}$");
    private static readonly Regex ContentFlag = new(@"^\{Binding DataContext\.ContentButtonVisible\[(\w+)\], ElementName=WorkspaceTree, Converter=\{StaticResource BoolToVisibility\}\}$");

    private static string? FlagId(XElement button, Regex pattern)
    {
        var match = pattern.Match((string?)button.Attribute("Visibility") ?? string.Empty);
        return match.Success ? match.Groups[1].Value : null;
    }

    private static HashSet<string?> Commands(IEnumerable<XElement> elements) =>
        elements.Select(e => (string?)e.Attribute("Command")).Where(c => c is not null).ToHashSet();

    // ---- TG27-C1: every button carries a catalogue id ------------------------------------------------------------------------------

    [Fact]
    public void TG27_C1_EveryToolbarButton_BindsItsVisibilityToItsCatalogueId_InCatalogueOrder()
    {
        var window = Xaml(@"Views\MainWindow.xaml");
        foreach (var (toolbarName, pattern, catalogue) in new[]
                 {
                     ("TreeToolbar", TreeFlag, WorkspaceToolbarButtons.Tree),
                     ("ContentToolbar", ContentFlag, WorkspaceToolbarButtons.Content),
                 })
        {
            var buttons = Named(window, toolbarName).Elements(P + "Button").ToList();
            Assert.Equal(catalogue.Select(b => b.Id), buttons.Select(b => FlagId(b, pattern)));           // no id missing, none extra
            Assert.Equal(catalogue.Select(b => b.Label), buttons.Select(b => (string?)b.Attribute("AutomationProperties.Name")));
        }
    }

    // ---- TG27-C2: every command stays reachable without its button -------------------------------------------------------------------

    [Fact]
    public void TG27_C2_EveryCatalogueCommand_IsReachableThroughThatToolbarsMore_IncludingUpAndOpenTrash()
    {
        var window = Xaml(@"Views\MainWindow.xaml");

        var treeCommands = Commands(Named(window, "TreeToolbar").Elements(P + "Button"));
        Assert.Equal(9, treeCommands.Count);
        Assert.Equal("{StaticResource WorkspaceSelectionMenu}", (string?)Named(window, "TreeMoreButton").Attribute("ContextMenu"));
        Assert.Subset(Commands(Keyed(window, "WorkspaceSelectionMenu").Descendants(P + "MenuItem")), treeCommands);

        var contentMore = Named(window, "ContentMoreButton");
        var contentCommands = Commands(Named(window, "ContentToolbar").Elements(P + "Button"));
        Assert.Equal(14, contentCommands.Count);
        var moreMenu = Commands(contentMore.Descendants(P + "MenuItem"));
        Assert.Subset(moreMenu, contentCommands);
        Assert.Contains("{Binding GoUpCommand}", moreMenu);      // not in the list menu (Q8(b))
        Assert.Contains("{Binding OpenTrashCommand}", moreMenu); // not in the list menu (Q8(b))

        // The keys do not depend on any button (F2, Del, Enter, Backspace in the content list; F2 / Del on the tree).
        var codeBehind = File.ReadAllText(SrcFile(@"WorkHub.App\Views\MainWindow.xaml.cs"));
        Assert.Contains("Key.Back when Keyboard.Modifiers == ModifierKeys.None => content.GoUpCommand", codeBehind);
        Assert.DoesNotContain("ButtonVisible", codeBehind);
        Assert.DoesNotContain("IsButtonShown", codeBehind);
    }

    // ---- TG27-C3: the Settings page ------------------------------------------------------------------------------------------------

    [Fact]
    public void TG27_C3_SettingsWorkspacePage_HasANamedCheckboxPerButton_AndShowAllPerToolbar()
    {
        var settings = Xaml(@"Views\SettingsWindow.xaml");
        foreach (var (list, showAll, name) in new[]
                 {
                     ("{Binding TreeButtons}", "{Binding ShowAllTreeButtonsCommand}", "Tree toolbar buttons"),
                     ("{Binding ContentButtons}", "{Binding ShowAllContentButtonsCommand}", "Content toolbar buttons"),
                 })
        {
            var items = settings.Descendants(P + "ItemsControl").Single(i => (string?)i.Attribute("ItemsSource") == list);
            var expander = items.Ancestors(P + "Expander").Single();
            Assert.Equal(name, (string?)expander.Attribute("AutomationProperties.Name"));
            var box = items.Descendants(P + "CheckBox").Single();
            Assert.Equal("{Binding IsShown}", (string?)box.Attribute("IsChecked"));
            Assert.Equal("{Binding IsEnabled}", (string?)box.Attribute("IsEnabled"));
            Assert.Equal("{Binding AutomationName}", (string?)box.Attribute("AutomationProperties.Name"));
            var button = expander.Descendants(P + "Button").Single(b => (string?)b.Attribute("Command") == showAll);
            Assert.Equal("Show all buttons", (string?)button.Attribute("Content"));
        }

        // The three switches stay (Phase 13A).
        var switches = settings.Descendants(P + "CheckBox").Select(c => (string?)c.Attribute("AutomationProperties.Name")).ToList();
        Assert.Contains("Show the tree toolbar", switches);
        Assert.Contains("Show the selection toolbar", switches);
        Assert.Contains("Show the content toolbar", switches);
    }

    // ---- TG27-C4: the store writes the button objects only from SettingsEdit.Buttons ----------------------------------------------------

    [Fact]
    public void TG27_C4_ButtonKeys_AreWrittenOnlyFromSettingsEditButtons_AndNeverByAFullSave()
    {
        var store = File.ReadAllText(SrcFile(@"WorkHub.Infrastructure\Settings\JsonSettingsStore.cs"));
        Assert.Single(Regex.Matches(store, "\"treeButtons\""));
        Assert.Single(Regex.Matches(store, "\"contentButtons\""));
        var block = store[store.IndexOf("if (edit.Buttons is { IsEmpty: false } buttons)", StringComparison.Ordinal)..];
        Assert.True(block.IndexOf("\"treeButtons\"", StringComparison.Ordinal) < block.IndexOf("if (edit.Ui is", StringComparison.Ordinal));

        foreach (var file in new[]
                 {
                     @"WorkHub.Core\Settings\WorkspaceToolbarButtons.cs", @"WorkHub.Presentation\ViewModels\ToolbarButtonOption.cs",
                     @"WorkHub.Presentation\ViewModels\ToolbarFlags.cs", @"WorkHub.Presentation\ViewModels\WorkspacePreferencesViewModel.cs",
                     @"WorkHub.Presentation\ViewModels\SettingsViewModel.cs",
                 })
            Assert.DoesNotMatch(@"\.Save\(", File.ReadAllText(SrcFile(file)));

        // A new profile never gets the objects: they are skipped when null.
        var model = File.ReadAllText(SrcFile(@"WorkHub.Core\Settings\AppSettings.cs"));
        Assert.Equal(2, Regex.Matches(model, @"JsonIgnoreCondition\.WhenWritingNull").Count);
    }

    // ---- TG27-C5: the matrix in XAML, separators and Customize buttons… -------------------------------------------------------------------

    [Fact]
    public void TG27_C5_ToolbarsAndMore_BindToTheMatrixFlags_AndTheContentRulesStay()
    {
        var window = Xaml(@"Views\MainWindow.xaml");
        Assert.Equal("{Binding IsTreeToolbarVisible, Converter={StaticResource BoolToVisibility}}", (string?)Named(window, "TreeToolbar").Attribute("Visibility"));
        Assert.Equal("{Binding IsTreeMoreVisible, Converter={StaticResource BoolToVisibility}}", (string?)Named(window, "TreeMoreButton").Attribute("Visibility"));

        foreach (var (name, flag) in new[] { ("ContentToolbar", "IsContentToolbarVisible"), ("ContentMoreButton", "IsContentMoreVisible") })
        {
            var conditions = Named(window, name).Descendants(P + "Condition")
                .Select(c => ((string?)c.Attribute("Binding"), (string?)c.Attribute("Value"))).ToList();
            Assert.Equal(2, conditions.Count);
            Assert.Contains(("{Binding IsTrashOpen}", "False"), conditions);                      // never while the project Trash is open
            Assert.Contains(($"{{Binding DataContext.{flag}, ElementName=WorkspaceTree}}", "True"), conditions);
        }

        // Only the toolbars and their More bind to the flags.
        var flagUsers = window.Descendants()
            .Where(e => e.Attributes().Any(a => Regex.IsMatch(a.Value, @"\b(IsTreeToolbarVisible|IsTreeMoreVisible|IsContentToolbarVisible|IsContentMoreVisible)\b")))
            .Select(e => (string?)e.Attribute(X + "Name") ?? e.Ancestors().Select(a => (string?)a.Attribute(X + "Name")).FirstOrDefault(n => n is not null))
            .Distinct().Order().ToList();
        Assert.Equal(["ContentMoreButton", "ContentToolbar", "TreeMoreButton", "TreeToolbar"], flagUsers);
    }

    [Fact]
    public void TG27_C5_ContentSeparators_StandBeforeTheirGroup_AndFollowThePerGapFlag_TheTreeHasNone()
    {
        var window = Xaml(@"Views\MainWindow.xaml");
        var children = Named(window, "ContentToolbar").Elements().Where(e => !e.Name.LocalName.Contains('.')).ToList();
        var separators = children.Where(e => e.Name.LocalName == "Border").ToList();
        Assert.Equal(["ContentSeparatorBeforeItem", "ContentSeparatorBeforeCheck", "ContentSeparatorBeforeTrash"], separators.Select(s => (string?)s.Attribute(X + "Name")));

        foreach (var (separator, group) in separators.Zip(new[] { "item", "check", "trash" }))
        {
            Assert.Equal($"{{Binding DataContext.ContentSeparatorBefore[{group}], ElementName=WorkspaceTree, Converter={{StaticResource BoolToVisibility}}}}",
                (string?)separator.Attribute("Visibility"));
            var next = children[children.IndexOf(separator) + 1];                                  // the group's first button follows it
            Assert.Equal(WorkspaceToolbarButtons.Content.First(b => b.Group == group).Id, FlagId(next, ContentFlag));
        }

        var tree = Named(window, "TreeToolbar").Elements().Where(e => !e.Name.LocalName.Contains('.')).ToList();
        Assert.All(tree, e => Assert.Equal("Button", e.Name.LocalName));                          // the tree keeps its design: no separators
    }

    [Fact]
    public void TG27_C5_CustomizeButtons_IsInTheApprovedMenus_AndIsNotTakenForAToolbarSwitch()
    {
        var window = Xaml(@"Views\MainWindow.xaml");
        var items = window.Descendants(P + "MenuItem").Where(m => (string?)m.Attribute("Header") == "Customize buttons…").ToList();
        Assert.Equal(3, items.Count);
        Assert.Single(items, m => m.Ancestors().Contains(Named(window, "TreeToolbar")));
        Assert.Single(items, m => m.Ancestors().Contains(Named(window, "ContentMoreButton")));
        Assert.Single(items, m => m.Ancestors().Any(a => a.Name.LocalName == "Border.ContextMenu")); // the content header
        Assert.All(items, m => Assert.Contains("Preferences.CustomizeButtonsCommand", (string?)m.Attribute("Command")));
        Assert.All(items, m => Assert.DoesNotContain("toolbar", (string?)m.Attribute("Header"), StringComparison.OrdinalIgnoreCase));
        Assert.DoesNotContain(Keyed(window, "WorkspaceSelectionMenu").Descendants(P + "MenuItem"), m => (string?)m.Attribute("Header") == "Customize buttons…");

        var app = File.ReadAllText(SrcFile(@"WorkHub.App\App.xaml.cs"));
        Assert.Contains("preferences.OpenWorkspaceSettings = repository.OpenWorkspaceSettingsAsync", app);
    }

    private static string FindRepoRoot()
    {
        for (var directory = new DirectoryInfo(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "WorkHub.sln")))
                return directory.FullName;
        }
        throw new InvalidOperationException("WorkHub.sln not found above the test output.");
    }
}
