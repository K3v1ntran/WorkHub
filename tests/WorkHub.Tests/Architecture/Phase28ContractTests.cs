using System.Xml.Linq;

namespace WorkHub.Tests.Architecture;

/// <summary>
/// Phase 28 structural contracts, read from the shipped files as DATA (nothing is launched). The tag list of Manage tags is
/// disabled exactly while a Delete everywhere… Apply writes: its <c>IsEnabled</c> is bound to the view model's
/// <c>IsRowSelectionEnabled</c>, and nothing else in the dialog's XAML or code-behind changes its selection or enabled state.
/// Whether a real mouse click and the arrow keys are refused on a disabled WPF list is GUI behaviour (pending), not provable here.
/// </summary>
public sealed class Phase28ContractTests
{
    private static readonly XNamespace P = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";
    private static readonly XNamespace X = "http://schemas.microsoft.com/winfx/2006/xaml";

    [Fact]
    public void TG28_C3_TheTagList_IsEnabledOnlyByTheDeleteWriteLock_AndKeepsItsSelectionBinding()
    {
        var dialog = XDocument.Load(RepoFile("src", "WorkHub.App", "Views", "ManageTagsWindow.xaml"));
        var list = Assert.Single(dialog.Descendants(P + "ListBox"), e => (string?)e.Attribute(X + "Name") == "TagList");

        Assert.Equal("{Binding IsRowSelectionEnabled}", (string?)list.Attribute("IsEnabled"));
        Assert.Equal("{Binding SelectedRow}", (string?)list.Attribute("SelectedItem"));
        Assert.Equal("{Binding FilteredRows}", (string?)list.Attribute("ItemsSource"));
        Assert.Equal("Single", (string?)list.Attribute("SelectionMode"));
        Assert.Equal("ManageTagsList", (string?)list.Attribute("AutomationProperties.AutomationId"));
        Assert.Null(list.Attribute("IsHitTestVisible"));
        Assert.Null(list.Attribute("Focusable"));

        var codeBehind = File.ReadAllText(RepoFile("src", "WorkHub.App", "Views", "ManageTagsWindow.xaml.cs"));
        Assert.DoesNotContain("TagList.IsEnabled", codeBehind);
        Assert.DoesNotContain("TagList.SelectedItem", codeBehind);

        var vm = File.ReadAllText(RepoFile("src", "WorkHub.Presentation", "ViewModels", "ManageTagsViewModel.cs"));
        Assert.Contains("public bool IsRowSelectionEnabled => !_isDeleteWriting;", vm);
        Assert.Equal(3, Count(vm, "SetDeleteWriting("));            // its definition, exactly one lock and one unlock
        Assert.Contains("SetDeleteWriting(true);", vm);
        Assert.Contains("SetDeleteWriting(false);", vm);
    }

    private static int Count(string text, string value) => (text.Length - text.Replace(value, string.Empty).Length) / value.Length;

    private static string RepoFile(params string[] parts) => Path.Combine([FindRepoRoot(), .. parts]);

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "WorkHub.sln")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("WorkHub.sln not found above the test output folder.");
    }
}
