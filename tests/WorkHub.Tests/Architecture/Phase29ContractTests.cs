using System.Xml.Linq;
using WorkHub.Core.Workspace.Content;
using WorkHub.Infrastructure.Persistence.Migrations;

namespace WorkHub.Tests.Architecture;

/// <summary>
/// Phase 29 structural contracts (proposal Revision 2 + R2a + R2b §6.2: TG29-C1–C5), read from the shipped files and types as DATA (nothing
/// is launched): the content list and breadcrumb wire the drag / drop handlers and the tree's stay as they were; no migration, schema
/// version, package or store method; Move to… is guarded by the slot; the Drop handler reports the view model's synchronous decision; the
/// re-read after a drop is not a navigation and one finally releases the slot. Behaviour: ProjectContentDragDropTests; real mouse: GUI
/// GT29-1–6 (not run here).
/// </summary>
public sealed class Phase29ContractTests
{
    private static readonly XNamespace P = "http://schemas.microsoft.com/winfx/2006/xaml/presentation";
    private static readonly XNamespace X = "http://schemas.microsoft.com/winfx/2006/xaml";

    private static string RepoFile(params string[] parts) => Path.Combine([FindRepoRoot(), .. parts]);

    /// <summary>The file's text with "\n" line endings (the checkout may use CRLF).</summary>
    private static string ViewModel(string file) =>
        File.ReadAllText(RepoFile("src", "WorkHub.Presentation", "ViewModels", file)).Replace("\r\n", "\n", StringComparison.Ordinal);

    private static string CodeBehind() =>
        File.ReadAllText(RepoFile("src", "WorkHub.App", "Views", "MainWindow.xaml.cs")).Replace("\r\n", "\n", StringComparison.Ordinal);

    private static XElement Named(XDocument document, string name) => document.Descendants().Single(e => (string?)e.Attribute(X + "Name") == name);

    private static string Between(string text, string start, string end)
    {
        var s = text.IndexOf(start, StringComparison.Ordinal);
        Assert.True(s >= 0, start);
        var e = text.IndexOf(end, s + start.Length, StringComparison.Ordinal);
        Assert.True(e > s, end);
        return text[s..e];
    }

    /// <summary>
    /// The source with every comment removed — whole-line and end-of-line <c>//</c> comments (XML doc comments included) and
    /// <c>/* … */</c> blocks — while string and char literals are kept as they are, so a comment never satisfies or breaks a code
    /// assertion (for example "before the first await" after <c>BeginWrite();</c>).
    /// </summary>
    private static string Code(string source)
    {
        var code = new System.Text.StringBuilder(source.Length);
        for (var i = 0; i < source.Length; i++)
        {
            var c = source[i];
            var next = i + 1 < source.Length ? source[i + 1] : '\0';
            if (c == '/' && next == '/')
            {
                while (i < source.Length && source[i] != '\n')
                    i++;
                if (i < source.Length)
                    code.Append('\n');
            }
            else if (c == '/' && next == '*')
            {
                var close = source.IndexOf("*/", i + 2, StringComparison.Ordinal);
                i = close < 0 ? source.Length : close + 1;
            }
            else if (c is '"' or '\'')
            {
                var verbatim = c == '"' && i > 0 && source[i - 1] == '@';
                code.Append(c);
                for (i++; i < source.Length; i++)
                {
                    code.Append(source[i]);
                    if (!verbatim && source[i] == '\\' && i + 1 < source.Length)
                        code.Append(source[++i]);
                    else if (source[i] == c)
                        break;
                }
            }
            else
            {
                code.Append(c);
            }
        }

        return code.ToString();
    }

    [Fact]
    public void TG29_C1_ContentListAndBreadcrumbWireTheHandlers_TheTreeIsUnchanged()
    {
        var main = XDocument.Load(RepoFile("src", "WorkHub.App", "Views", "MainWindow.xaml"));
        foreach (var name in new[] { "ContentList", "ContentBreadcrumb" })
        {
            var element = Named(main, name);
            Assert.Equal("True", (string?)element.Attribute("AllowDrop"));
            Assert.Equal("Content_DragOver", (string?)element.Attribute("DragEnter"));
            Assert.Equal("Content_DragOver", (string?)element.Attribute("DragOver"));
            Assert.Equal("Content_Drop", (string?)element.Attribute("Drop"));
        }

        var list = Named(main, "ContentList");
        Assert.Equal("ContentList_PreviewMouseLeftButtonDown", (string?)list.Attribute("PreviewMouseLeftButtonDown"));
        Assert.Equal("ContentList_PreviewMouseLeftButtonUp", (string?)list.Attribute("PreviewMouseLeftButtonUp"));
        Assert.Equal("ContentList_PreviewMouseMove", (string?)list.Attribute("PreviewMouseMove"));
        Assert.Equal("Recycling", (string?)list.Attribute("VirtualizingPanel.VirtualizationMode"));          // targets come from data, not containers

        var tree = Named(main, "WorkspaceTree");
        Assert.Equal("WorkspaceTree_DragOver", (string?)tree.Attribute("DragEnter"));
        Assert.Equal("WorkspaceTree_DragOver", (string?)tree.Attribute("DragOver"));
        Assert.Equal("WorkspaceTree_DragLeave", (string?)tree.Attribute("DragLeave"));
        Assert.Equal("WorkspaceTree_Drop", (string?)tree.Attribute("Drop"));
        Assert.Equal("WorkspaceTree_PreviewMouseMove", (string?)tree.Attribute("PreviewMouseMove"));
        Assert.Equal("RootDropStrip_Drop", (string?)Named(main, "RootDropStrip").Attribute("Drop"));

        var code = CodeBehind();
        Assert.Contains("new DataObject(ContentDragFormat, session.SessionId)", code, StringComparison.Ordinal);    // the session number only
        Assert.Contains("SystemParameters.MinimumVerticalDragDistance", Between(code, "private void ContentList_PreviewMouseMove(", "\n    }"), StringComparison.Ordinal);
        Assert.Contains("content.EndDrag(session);", Between(code, "private void ContentList_PreviewMouseMove(", "\n    }"), StringComparison.Ordinal);
        Assert.Equal(2, CountOf(code, "e.Effects = ToWpf(workspace.Drop("));                                 // Phase 25 handlers unchanged
    }

    [Fact]
    public void TG29_C2_NoMigration_SchemaVersion_PackageOrStoreMethod()
    {
        Assert.Equal(10, SchemaMigrations.LatestVersion);
        Assert.Equal(Enumerable.Range(1, 10), SchemaMigrations.All.Select(m => m.Version));
        Assert.Equal(["Microsoft.Data.Sqlite@10.0.13"],
            XDocument.Load(RepoFile("src", "WorkHub.Infrastructure", "WorkHub.Infrastructure.csproj")).Descendants("PackageReference")
                .Select(e => $"{(string?)e.Attribute("Include")}@{(string?)e.Attribute("Version")}"));
        Assert.DoesNotContain(typeof(IProjectContentStore).GetMethods(), m => m.Name.Contains("Drop", StringComparison.Ordinal) || m.Name.Contains("Drag", StringComparison.Ordinal));
        foreach (var method in new[] { nameof(IProjectContentStore.MoveFolderAsync), nameof(IProjectContentStore.MoveLinkAsync), nameof(IProjectContentStore.MoveNoteAsync) })
        {
            Assert.Equal([typeof(long), typeof(long?), typeof(long?), typeof(CancellationToken)],
                typeof(IProjectContentStore).GetMethod(method)!.GetParameters().Select(p => p.ParameterType));
        }

        // No settings key: the drag-and-drop code reads no setting.
        Assert.DoesNotContain("Settings", Code(ViewModel("ProjectContentViewModel.DragDrop.cs")), StringComparison.Ordinal);
    }

    [Fact]
    public void TG29_C3_MoveToIsGuardedByTheSlot_AndReEvaluatedWhenItChanges()
    {
        var source = ViewModel("ProjectContentViewModel.cs");
        Assert.Contains("MoveCommand = new AsyncRelayCommand(MoveAsync, () => HasSelection() && !IsWriteBusy, onError);", source, StringComparison.Ordinal);
        var busy = Between(source, "public bool IsWriteBusy", "/// <summary>\"Moved “Drafts”");
        Assert.Contains("MoveCommand.RaiseCanExecuteChanged();", busy, StringComparison.Ordinal);

        var move = Between(source, "private async Task MoveAsync()", "var editor = new ProjectContentMoveViewModel(");
        var entry = move.IndexOf("if (IsWriteBusy || !HasSelection() || SelectedItem is not { } item)", StringComparison.Ordinal);
        var read = move.IndexOf("await _content.ListFolderMoveTargetsAsync(", StringComparison.Ordinal);
        var after = move.LastIndexOf("if (IsWriteBusy)", StringComparison.Ordinal);
        Assert.True(entry >= 0 && read > entry && after > read, "Move to… checks the slot at entry and again after its target read");
        Assert.DoesNotContain("IsWriteBusy = true", move, StringComparison.Ordinal);                         // the dialog path takes no slot
    }

    [Fact]
    public void TG29_C4_TheDropHandlerReportsTheSynchronousDecision_NoAwaitBeforeTheEffect()
    {
        // Both entry points are synchronous by signature (no async, no Task) and contain no await in their code (comments ignored).
        var code = Code(CodeBehind());
        Assert.Contains("private void Content_Drop(object sender, DragEventArgs e)", code, StringComparison.Ordinal);
        Assert.DoesNotContain("async void Content_Drop(", code, StringComparison.Ordinal);
        var drop = Between(code, "private void Content_Drop(", "\n    }");
        Assert.DoesNotContain("await", drop, StringComparison.Ordinal);
        Assert.Equal(1, CountOf(drop, "e.Effects = ToWpf(content.Drop(drag, ContentDropTarget(e)));"));
        Assert.DoesNotContain("e.Effects = DragDropEffects.Move;", drop, StringComparison.Ordinal);
        var over = Between(code, "private void Content_DragOver(", "\n    }");
        Assert.Contains("content.CanDrop(drag, ContentDropTarget(e))", over, StringComparison.Ordinal);

        var source = Code(ViewModel("ProjectContentViewModel.DragDrop.cs"));
        Assert.Contains("public WorkspaceDropEffect Drop(ContentDragSession? session, object? target)", source, StringComparison.Ordinal);
        Assert.DoesNotContain("async WorkspaceDropEffect Drop(", source, StringComparison.Ordinal);
        Assert.DoesNotContain("Task<WorkspaceDropEffect> Drop(", source, StringComparison.Ordinal);
        var entry = Between(source, "public WorkspaceDropEffect Drop(", "internal Task<ContentDropOutcome> DropAsync(");
        Assert.DoesNotContain("await", entry, StringComparison.Ordinal);
        var check = entry.IndexOf("TryResolveDrop(session, target,", StringComparison.Ordinal);
        var slot = entry.IndexOf("BeginWrite();", StringComparison.Ordinal);
        var start = entry.IndexOf("CurrentDrop = DropCoreAsync(", StringComparison.Ordinal);
        var move = entry.IndexOf("return WorkspaceDropEffect.Move;", StringComparison.Ordinal);
        Assert.True(check >= 0 && slot > check && start > slot && move > start);                              // re-check → slot → write → Move
        Assert.Contains("if (IsWriteBusy || !TryResolveDrop(", entry, StringComparison.Ordinal);
        Assert.Equal(1, CountOf(entry, "return WorkspaceDropEffect.Move;"));
    }

    [Fact]
    public void TG29_C5_TheReReadIsNotANavigation_OneFinallyReleasesTheSlot()
    {
        var source = ViewModel("ProjectContentViewModel.DragDrop.cs");
        var code = Code(source);
        Assert.DoesNotContain("NavigateAsync", code, StringComparison.Ordinal);
        Assert.DoesNotContain("_loadVersion++", code, StringComparison.Ordinal);
        Assert.DoesNotContain("++_loadVersion", code, StringComparison.Ordinal);
        Assert.DoesNotContain("_loadVersion =", code, StringComparison.Ordinal);

        var core = Between(source, "private async Task<ContentDropOutcome> DropCoreAsync(", "/// R2a/R2b §5.5 step 3");
        var lastFinally = core.LastIndexOf("finally", StringComparison.Ordinal);
        Assert.True(lastFinally > core.IndexOf("await RefreshAfterDropAsync(", StringComparison.Ordinal));
        Assert.True(lastFinally > core.IndexOf("await ReconcileSourceAsync(", StringComparison.Ordinal));
        Assert.True(lastFinally > core.IndexOf("_content.MoveNoteAsync(", StringComparison.Ordinal));
        Assert.Contains("EndWrite();", core[lastFinally..], StringComparison.Ordinal);
        Assert.Equal(1, CountOf(code, "EndWrite();"));
        Assert.Equal(1, CountOf(code, "BeginWrite();"));
        Assert.Equal(3, CountOf(core, "await _content.Move"));                                              // one store call per kind, never a second

        var refresh = Between(source, "private async Task<ContentDropOutcome> RefreshAfterDropAsync(", "/// R2b: the state");
        Assert.Contains("var cancellation = _loadCts?.Token ?? CancellationToken.None;", refresh, StringComparison.Ordinal);
        Assert.True(CountOf(refresh, "if (!IsEligible(token))") >= 3);                                      // before the read, after a failure, after a result
        Assert.DoesNotContain("Items.Clear()", refresh, StringComparison.Ordinal);
        var unavailable = refresh.IndexOf("ApplyContainerUnavailable(result.Problem);", StringComparison.Ordinal);
        var observe = refresh.IndexOf("ObserveProjectTrashed();", StringComparison.Ordinal);
        Assert.True(unavailable >= 0 && observe > unavailable, "ObserveProjectTrashed is the last action on the source visit");
        Assert.Equal(1, CountOf(Code(refresh), "BannerKind.AutoDismiss"));                                  // only the full success result auto-hides

        // "Nothing was changed" only on the write-failure branch.
        Assert.Equal(1, CountOf(core, "CouldNotMoveText(name)"));
        Assert.Contains("CouldNotMoveText(name)", Between(core, "catch (Exception ex)", "return ContentDropOutcome.WriteFailed;"), StringComparison.Ordinal);
        Assert.DoesNotContain("Nothing was changed", Code(core), StringComparison.Ordinal);                 // no literal of its own in the core
    }

    /// <summary>
    /// GT29-2 regression (the crumb's text was "no drop", its padding "Move"). The test project has no WPF, so this proves the resolver's
    /// shape and the template it relies on; the real hit behaviour (text and padding of one crumb both Move, the drop lands) is GT29-2.
    /// </summary>
    [Fact]
    public void TG29_C6_ABreadcrumbTargetIsTheCrumbButtonContainingTheElement_TextAndPaddingAlike()
    {
        // The template: the name is the Button's string Content, so the text is a TextBlock whose DataContext is that string, not the
        // crumb — only the Button carries the crumb. The separator is a sibling of the Button, outside it.
        var main = XDocument.Load(RepoFile("src", "WorkHub.App", "Views", "MainWindow.xaml"));
        var template = Named(main, "ContentBreadcrumb").Descendants(P + "DataTemplate").Single();
        var button = template.Descendants(P + "Button").Single();
        Assert.Equal("{Binding Name}", (string?)button.Attribute("Content"));
        Assert.Empty(button.Elements());
        var separator = template.Descendants(P + "TextBlock").Single(e => (string?)e.Attribute(X + "Name") == "Separator");
        Assert.Same(button.Parent, separator.Parent);

        var code = Code(CodeBehind());

        // One resolver for both events, dispatching breadcrumb events to the crumb-button path.
        Assert.Contains("content.CanDrop(drag, ContentDropTarget(e))", Between(code, "private void Content_DragOver(", "\n    }"), StringComparison.Ordinal);
        Assert.Contains("content.Drop(drag, ContentDropTarget(e))", Between(code, "private void Content_Drop(", "\n    }"), StringComparison.Ordinal);
        var resolver = Between(code, "private object? ContentDropTarget(DragEventArgs e)", "\n    }");
        Assert.Contains("IsWithin(source, ContentBreadcrumb) ? BreadcrumbDropTarget(source, ContentBreadcrumb) : RowDropTarget(source)", resolver, StringComparison.Ordinal);

        // The crumb path: walk up from the element under the pointer (a TextBlock of the text, the Border of the padding) to the first
        // Button, never past ContentBreadcrumb, and take ONLY that Button's DataContext. No other element's DataContext is read, so the
        // text's string DataContext cannot end the walk; the separator / gaps / panel reach the scope without a Button and give null.
        var crumb = Between(code, "private static ContentCrumbViewModel? BreadcrumbDropTarget(DependencyObject? source, DependencyObject breadcrumb)", "\n    }");
        Assert.Contains("d is not null && !ReferenceEquals(d, breadcrumb); d = DropTreeParent(d)", crumb, StringComparison.Ordinal);
        Assert.Contains("if (d is Button button)", crumb, StringComparison.Ordinal);
        Assert.Contains("return button.DataContext as ContentCrumbViewModel;", crumb, StringComparison.Ordinal);
        Assert.Equal(1, CountOf(crumb, "DataContext"));
        Assert.Equal(2, CountOf(crumb, "return "));                                                        // the Button's crumb, or null
        Assert.Contains("return null;", crumb, StringComparison.Ordinal);

        // The scope check reaches ContentBreadcrumb through the same parent walk (visual, then logical).
        var within = Between(code, "private static bool IsWithin(DependencyObject? element, DependencyObject scope)", "\n    }");
        Assert.Contains("if (ReferenceEquals(d, scope))", within, StringComparison.Ordinal);
        Assert.Contains("d = DropTreeParent(d)", within, StringComparison.Ordinal);

        // The row path is unchanged in kind (first element decides) and no longer yields a crumb.
        var row = Between(code, "private static object? RowDropTarget(DependencyObject? source)", "\n    }");
        Assert.Contains("return context as ProjectContentItemViewModel;", row, StringComparison.Ordinal);
        Assert.DoesNotContain("ContentCrumbViewModel", row, StringComparison.Ordinal);
    }

    private static int CountOf(string text, string value)
    {
        var count = 0;
        for (var i = text.IndexOf(value, StringComparison.Ordinal); i >= 0; i = text.IndexOf(value, i + value.Length, StringComparison.Ordinal))
            count++;
        return count;
    }

    private static string FindRepoRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null && !File.Exists(Path.Combine(dir.FullName, "WorkHub.sln")))
            dir = dir.Parent;
        return dir?.FullName ?? throw new InvalidOperationException("WorkHub.sln not found above the test output folder.");
    }
}
