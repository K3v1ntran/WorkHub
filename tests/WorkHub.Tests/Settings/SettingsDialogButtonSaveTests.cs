using System.Text.Json.Nodes;
using WorkHub.Core.Repositories;
using WorkHub.Core.Settings;
using WorkHub.Infrastructure.Persistence;
using WorkHub.Infrastructure.Settings;
using WorkHub.Presentation.ViewModels;
using WorkHub.Tests.TestSupport;

namespace WorkHub.Tests.Settings;

/// <summary>
/// Phase 27 (proposal Revision 2 §3.3, §3.5, §6.1 TB-S6/S7, §6.2 TB-UI1–UI6): the Settings → Workspace "Buttons" lists. Every case
/// runs through <see cref="SettingsViewModel.SaveCommand"/> (or Cancel) with two <see cref="SettingsService"/> instances on the
/// same test settings.json; dialog A's store records each edit it commits. Only pairs changed against the values the dialog
/// opened with are sent.
/// </summary>
public sealed class SettingsDialogButtonSaveTests : IDisposable
{
    private const string InitialFile = """
        {
          "settingsVersion": 2,
          "futureTopLevel": { "keep": [1, 2, 3] },
          "repository": {
            "svn": { "host": "http://svn.example.test/svn/", "systemPrefix": "A_", "oraclePrefix": "B_", "releasePrefix": "R_", "tortoiseProcPath": "", "futureSvnField": "keep-me" },
            "git": { "host": "http://git.example.test/root/", "systemPrefix": "G_", "oraclePrefix": "H_" }
          },
          "healthCheck": { "timeoutSeconds": 7 },
          "ui": {
            "lastPrimaryTab": "Workspace",
            "window": { "left": 10, "top": 20, "width": 900, "height": 600, "isMaximized": false },
            "workspace": { "showTreeToolbar": true, "showSelectionToolbar": true, "showContentToolbar": true, "futureWorkspaceFlag": "keep",
                           "treeButtons": { "futureTreeButton": false } },
            "notes": { "autosave": false }
          }
        }
        """;

    private readonly TempWorkHubRoot _root = new();
    private bool _initialized;

    public void Dispose() => _root.Dispose();

    private string File_ => _root.Paths.SettingsFile;

    private void WriteFile(string json)
    {
        Directory.CreateDirectory(_root.Paths.ConfigDirectory);
        File.WriteAllText(File_, json);
    }

    private JsonObject Read() => JsonNode.Parse(File.ReadAllText(File_))!.AsObject();

    private (SettingsService Service, Recorder Store) NewInstance()
    {
        var store = new Recorder(new JsonSettingsStore(File_));
        var service = new SettingsService(store, _ => true);
        service.Initialize(store.LoadOrCreate());
        return (service, store);
    }

    private SettingsViewModel NewDialog(SettingsService service, List<bool> closeRequests, SettingsPage? page = null)
    {
        if (!_initialized)
        {
            _root.CreateInitializer().Initialize();
            _initialized = true;
        }

        var dialog = new SettingsViewModel(service, new SystemService(new SqliteSystemStore(new SqliteConnectionFactory(_root.Paths.DatabaseFile))),
            _root.CreateLegacyImportService(), new FakeDialogs(), () => null, initialPage: page);
        dialog.CloseRequested += (_, saved) => closeRequests.Add(saved);
        return dialog;
    }

    private static ToolbarButtonOption Tree(SettingsViewModel dialog, string id) => dialog.TreeButtons.Single(b => b.Id == id);

    private static ToolbarButtonOption Content(SettingsViewModel dialog, string id) => dialog.ContentButtons.Single(b => b.Id == id);

    private static WorkspaceButtonKey Key(WorkspaceToolbar toolbar, string id) => new(toolbar, id);

    /// <summary>The edit carries exactly these pairs (order does not matter).</summary>
    private static void AssertPairs(SettingsEdit edit, params (WorkspaceToolbar Toolbar, string Id, bool Show)[] expected)
    {
        Assert.NotNull(edit.Buttons);
        var actual = edit.Buttons!.Changes.Select(p => $"{p.Key.Toolbar}.{p.Key.Id}={p.Value}").Order().ToList();
        Assert.Equal(expected.Select(p => $"{p.Toolbar}.{p.Id}={p.Show}").Order().ToList(), actual);
    }

    private static void AssertEqualExcept(JsonObject before, JsonObject after, params string[] changedPaths)
    {
        var expected = JsonNode.Parse(before.ToJsonString())!.AsObject();
        var actual = JsonNode.Parse(after.ToJsonString())!.AsObject();
        foreach (var path in changedPaths)
        {
            Remove(expected, path);
            Remove(actual, path);
        }

        Assert.True(JsonNode.DeepEquals(expected, actual), $"Something besides {string.Join(", ", changedPaths)} changed.\nBefore: {expected.ToJsonString()}\nAfter:  {actual.ToJsonString()}");
    }

    private static void Remove(JsonObject root, string path)
    {
        var parts = path.Split('.');
        var node = root;
        foreach (var part in parts[..^1])
        {
            if (node[part] is not JsonObject child)
                return;
            node = child;
        }
        node.Remove(parts[^1]);
    }

    private static async Task SaveNewerRepositoryAsync(SettingsService other)
    {
        var newer = other.CreateRepositoryDraft();
        newer.Svn.Host = "http://svn-new.example.test/svn/";
        var saved = await other.SaveRepositoryAsync(newer, RepositoryUsage.None);
        Assert.True(saved.Saved, saved.Error);
    }

    // ---- The lists ---------------------------------------------------------------------------------------------------------

    [Fact]
    public void Lists_HaveOneNamedDraftCheckboxPerCatalogueButton_WithTheOpenedValues()
    {
        WriteFile(InitialFile.Replace("\"futureTreeButton\": false", "\"rename\": false, \"futureTreeButton\": false"));
        var (a, _) = NewInstance();

        var dialog = NewDialog(a, []);

        Assert.Equal(WorkspaceToolbarButtons.Tree.Select(b => b.Id), dialog.TreeButtons.Select(b => b.Id));
        Assert.Equal(WorkspaceToolbarButtons.Content.Select(b => b.Id), dialog.ContentButtons.Select(b => b.Id));
        Assert.False(Tree(dialog, "rename").IsShown);
        Assert.All(dialog.TreeButtons.Where(b => b.Id != "rename").Concat(dialog.ContentButtons), b => Assert.True(b.IsShown));
        Assert.Equal("Show Rename on the tree toolbar", Tree(dialog, "rename").AutomationName);
        Assert.Equal("Show Open Trash on the content toolbar", Content(dialog, "openTrash").AutomationName);
        Assert.Equal(23, dialog.TreeButtons.Concat(dialog.ContentButtons).Select(b => b.AutomationName).Distinct().Count());
    }

    [Fact]
    public async Task GroupedLists_FollowTheToolbarGroupsAndOrder_WithTheButtonIcons_AndShareTheDraftOptions()
    {
        WriteFile(InitialFile);
        var (a, recorder) = NewInstance();
        var dialog = NewDialog(a, []);

        Assert.Equal(["Create", "Edit", "Project lifecycle", "Folder lifecycle"], dialog.TreeButtonGroups.Select(g => g.Title));
        Assert.Equal(["Navigate and create", "Item", "Check", "Trash"], dialog.ContentButtonGroups.Select(g => g.Title));
        // Toolbar order across the groups, and the very same option objects as the flat lists (one draft, one save path).
        Assert.Equal(dialog.TreeButtons, dialog.TreeButtonGroups.SelectMany(g => g.Options));
        Assert.Equal(dialog.ContentButtons, dialog.ContentButtonGroups.SelectMany(g => g.Options));
        Assert.Equal(["newFolder", "newProject"], dialog.TreeButtonGroups[0].Options.Select(o => o.Id));
        Assert.Equal(["check", "checkAll", "stopChecking"], dialog.ContentButtonGroups[2].Options.Select(o => o.Id));
        // Icons: the toolbar button's own image key; text-only buttons have none.
        Assert.Equal("Img.FolderAdd", Tree(dialog, "newFolder").Button.Icon);
        Assert.Equal("Img.FolderRemove", Tree(dialog, "removeFolder").Button.Icon);
        Assert.Equal("Img.Up", Content(dialog, "up").Button.Icon);
        Assert.Null(Content(dialog, "copyToProject").Button.Icon);
        Assert.Null(Content(dialog, "openTrash").Button.Icon);

        dialog.ContentButtonGroups[3].Options.Single().IsShown = false;          // Open Trash, through its group
        dialog.ShowContentToolbar = false;
        Assert.All(dialog.ContentButtonGroups.SelectMany(g => g.Options), o => Assert.False(o.IsEnabled));
        dialog.ShowContentToolbar = true;
        await dialog.SaveCommand.ExecuteAsync();

        AssertPairs(Assert.Single(recorder.Edits), (WorkspaceToolbar.Content, "openTrash", false));
    }

    [Fact]
    public void InitialPage_Workspace_OpensTheWorkspacePage()
    {
        WriteFile(InitialFile);
        var dialog = NewDialog(NewInstance().Service, [], SettingsPage.Workspace);

        Assert.True(dialog.IsWorkspaceSelected);
        Assert.False(dialog.IsSvnSelected);
    }

    // ---- TB-UI1: buttons only ------------------------------------------------------------------------------------------------

    [Fact]
    public async Task TB_UI1_ButtonsOnly_SendNoRepository_AndOnlyTheChangedPairs()
    {
        WriteFile(InitialFile);
        var (a, recorder) = NewInstance();
        var closed = new List<bool>();
        var dialog = NewDialog(a, closed);
        await SaveNewerRepositoryAsync(NewInstance().Service); // B, after A's dialog opened
        var before = Read();

        Tree(dialog, "rename").IsShown = false;
        Content(dialog, "checkAll").IsShown = false;
        Assert.False(dialog.IsRepositoryEdited);
        await dialog.SaveCommand.ExecuteAsync();

        Assert.Null(dialog.SaveError);
        Assert.Equal([true], closed);
        var edit = Assert.Single(recorder.Edits);
        Assert.Null(edit.Repository);
        Assert.Null(edit.Toolbars);
        Assert.Null(edit.NotesAutoSave);
        Assert.True(edit.AllowReplacingUnreadableFile);
        AssertPairs(edit, (WorkspaceToolbar.Tree, "rename", false), (WorkspaceToolbar.Content, "checkAll", false));

        var after = Read();
        Assert.Equal("http://svn-new.example.test/svn/", after["repository"]!["svn"]!["host"]!.GetValue<string>()); // B's Repository kept
        AssertEqualExcept(before, after, "ui.workspace.treeButtons.rename", "ui.workspace.contentButtons");
        Assert.False(after["ui"]!["workspace"]!["treeButtons"]!["futureTreeButton"]!.GetValue<bool>()); // unknown id kept
        Assert.False(a.Current.Ui.Workspace.IsButtonShown(WorkspaceToolbar.Tree, "rename"));
    }

    // ---- TB-UI2: buttons + switch + autosave in one commit ---------------------------------------------------------------------

    [Fact]
    public async Task TB_UI2_ButtonsSwitchAndAutosave_AreOneCommit_WithExactlyThoseKeys()
    {
        WriteFile(InitialFile);
        var (a, recorder) = NewInstance();
        var dialog = NewDialog(a, []);
        var before = Read();

        dialog.ShowContentToolbar = false;
        Tree(dialog, "newProject").IsShown = false;
        dialog.SaveNotesAutomatically = true;
        await dialog.SaveCommand.ExecuteAsync();

        var edit = Assert.Single(recorder.Edits);
        Assert.Equal(new WorkspaceToolbarChanges { Content = false }, edit.Toolbars);
        Assert.True(edit.NotesAutoSave);
        Assert.Equal([Key(WorkspaceToolbar.Tree, "newProject")], edit.Buttons!.Changes.Keys);
        AssertEqualExcept(before, Read(), "ui.workspace.showContentToolbar", "ui.workspace.treeButtons.newProject", "ui.notes.autosave");
        Assert.False(dialog.ChangesOnlyNotesAutoSave);
    }

    // ---- TB-UI3: with a Repository edit ------------------------------------------------------------------------------------------

    [Fact]
    public async Task TB_UI3_RepositoryEditWithButtons_Valid_IsOneValidatedCommit()
    {
        WriteFile(InitialFile);
        var (a, recorder) = NewInstance();
        var closed = new List<bool>();
        var dialog = NewDialog(a, closed);
        var before = Read();

        dialog.SvnHost = "http://svn-edited.example.test/svn/";
        Content(dialog, "stopChecking").IsShown = false;
        await dialog.SaveCommand.ExecuteAsync();

        Assert.Null(dialog.SaveError);
        Assert.Equal([true], closed);
        var edit = Assert.Single(recorder.Edits);
        Assert.Equal("http://svn-edited.example.test/svn/", edit.Repository!.Svn.Host);
        Assert.Equal([Key(WorkspaceToolbar.Content, "stopChecking")], edit.Buttons!.Changes.Keys);
        AssertEqualExcept(before, Read(), "repository.svn.host", "ui.workspace.contentButtons");
        Assert.False(Read()["ui"]!["workspace"]!["contentButtons"]!["stopChecking"]!.GetValue<bool>());
    }

    [Fact]
    public async Task TB_UI3_RepositoryEditWithButtons_Invalid_IsRefused_AndNoButtonKeyIsWritten()
    {
        WriteFile(InitialFile);
        var (a, recorder) = NewInstance();
        var closed = new List<bool>();
        var dialog = NewDialog(a, closed);
        var before = File.ReadAllBytes(File_);

        dialog.SvnHost = "not a url";
        Tree(dialog, "removeFolder").IsShown = false;
        await dialog.SaveCommand.ExecuteAsync();

        Assert.NotNull(dialog.SaveError);
        Assert.Empty(closed);
        Assert.Empty(recorder.Edits);
        Assert.Equal(before, File.ReadAllBytes(File_));
        Assert.False(Tree(dialog, "removeFolder").IsShown); // the draft is kept
        Assert.True(a.Current.Ui.Workspace.IsButtonShown(WorkspaceToolbar.Tree, "removeFolder"));
    }

    // ---- TB-UI4: toggled back / no change -----------------------------------------------------------------------------------------

    [Fact]
    public async Task TB_UI4_ToggledBack_SendsNothingForThatPair_AndNoChangeWritesNoButton()
    {
        WriteFile(InitialFile);
        var (a, recorder) = NewInstance();
        var dialog = NewDialog(a, []);
        var before = Read();

        Content(dialog, "open").IsShown = false;
        Content(dialog, "open").IsShown = true;
        await dialog.SaveCommand.ExecuteAsync();

        var edit = Assert.Single(recorder.Edits);
        Assert.Null(edit.Buttons);
        AssertEqualExcept(before, Read());
    }

    // ---- TB-UI5: Show all buttons ---------------------------------------------------------------------------------------------------

    [Fact]
    public async Task TB_UI5_ShowAllButtons_ChangesOnlyTheDraft_AndSaveWritesExactlyTheHiddenOnesAsTrue()
    {
        WriteFile(InitialFile.Replace("\"futureTreeButton\": false", "\"rename\": false, \"archiveFolder\": false, \"futureTreeButton\": false"));
        var (a, recorder) = NewInstance();
        var dialog = NewDialog(a, []);
        Assert.True(dialog.ShowAllTreeButtonsCommand.CanExecute(null));
        Assert.False(dialog.ShowAllContentButtonsCommand.CanExecute(null)); // nothing hidden there

        dialog.ShowAllTreeButtonsCommand.Execute(null);

        Assert.All(dialog.TreeButtons, b => Assert.True(b.IsShown));
        Assert.Empty(recorder.Edits); // draft only
        Assert.False(a.Current.Ui.Workspace.IsButtonShown(WorkspaceToolbar.Tree, "rename"));

        await dialog.SaveCommand.ExecuteAsync();

        var edit = Assert.Single(recorder.Edits);
        AssertPairs(edit, (WorkspaceToolbar.Tree, "rename", true), (WorkspaceToolbar.Tree, "archiveFolder", true));
        var tree = Read()["ui"]!["workspace"]!["treeButtons"]!;
        Assert.True(tree["rename"]!.GetValue<bool>());
        Assert.True(tree["archiveFolder"]!.GetValue<bool>());
        Assert.False(tree["futureTreeButton"]!.GetValue<bool>());
    }

    // ---- TB-UI6: switch off disables the list; Cancel ---------------------------------------------------------------------------------

    [Fact]
    public async Task TB_UI6_SwitchOff_DisablesItsListAndKeepsTheValues_AndCancelWritesNothing()
    {
        WriteFile(InitialFile);
        var (a, recorder) = NewInstance();
        var closed = new List<bool>();
        var dialog = NewDialog(a, closed);
        var before = File.ReadAllBytes(File_);
        Tree(dialog, "moveTo").IsShown = false;

        dialog.ShowTreeToolbar = false;

        Assert.All(dialog.TreeButtons, b => Assert.False(b.IsEnabled));
        Assert.All(dialog.ContentButtons, b => Assert.True(b.IsEnabled));
        Assert.False(Tree(dialog, "moveTo").IsShown); // kept
        Assert.False(dialog.ShowAllTreeButtonsCommand.CanExecute(null));
        dialog.ShowTreeToolbar = true;
        Assert.All(dialog.TreeButtons, b => Assert.True(b.IsEnabled));

        dialog.CancelCommand.Execute(null);
        await Task.Yield();

        Assert.Equal([false], closed);
        Assert.Empty(recorder.Edits);
        Assert.Equal(before, File.ReadAllBytes(File_));
    }

    [Fact]
    public void TB_UI6_ADialogOpenedWithTheSwitchOff_ShowsItsListDisabled_WithTheSavedValues()
    {
        WriteFile(InitialFile.Replace("\"showContentToolbar\": true", "\"showContentToolbar\": false, \"contentButtons\": { \"check\": false }"));
        var dialog = NewDialog(NewInstance().Service, []);

        Assert.All(dialog.ContentButtons, b => Assert.False(b.IsEnabled));
        Assert.False(Content(dialog, "check").IsShown);
    }

    // ---- TB-S6 / TB-S7: interleaved windows ---------------------------------------------------------------------------------------------

    [Fact]
    public async Task TB_S6_AnotherWindowHidesAButtonAfterTheDialogOpened_AndItStaysHidden()
    {
        WriteFile(InitialFile);
        var (a, recorder) = NewInstance();
        var dialog = NewDialog(a, []);                                             // A's dialog opens
        var (b, _) = NewInstance();
        Assert.True((await b.SaveUiPreferencesAsync(null, null, buttons: WorkspaceButtonChanges.For(WorkspaceToolbar.Content, "newNote", false))).Saved);

        Tree(dialog, "moveTo").IsShown = false;                                    // A changes only moveTo
        await dialog.SaveCommand.ExecuteAsync();

        Assert.Equal([Key(WorkspaceToolbar.Tree, "moveTo")], Assert.Single(recorder.Edits).Buttons!.Changes.Keys);
        var workspace = Read()["ui"]!["workspace"]!;
        Assert.False(workspace["contentButtons"]!["newNote"]!.GetValue<bool>());   // B's value survives
        Assert.False(workspace["treeButtons"]!["moveTo"]!.GetValue<bool>());
        Assert.False(a.Current.Ui.Workspace.IsButtonShown(WorkspaceToolbar.Content, "newNote")); // A's merged snapshot
    }

    [Fact]
    public async Task TB_S7_AnotherWindowShowsAButtonTheDialogOpenedHidden_AndAnUnrelatedSaveKeepsItShown()
    {
        WriteFile(InitialFile.Replace("\"treeButtons\": { \"futureTreeButton\": false }", "\"treeButtons\": { \"futureTreeButton\": false }, \"contentButtons\": { \"open\": false }"));
        var (a, recorder) = NewInstance();
        var dialog = NewDialog(a, []);
        Assert.False(Content(dialog, "open").IsShown);                            // opened hidden
        var (b, _) = NewInstance();
        Assert.True((await b.SaveUiPreferencesAsync(null, null, buttons: WorkspaceButtonChanges.For(WorkspaceToolbar.Content, "open", true))).Saved);

        dialog.SaveNotesAutomatically = true;                                      // an unrelated change in A
        await dialog.SaveCommand.ExecuteAsync();

        Assert.Null(Assert.Single(recorder.Edits).Buttons);                        // the unchanged pair is not sent
        Assert.True(Read()["ui"]!["workspace"]!["contentButtons"]!["open"]!.GetValue<bool>());
        Assert.True(a.Current.Ui.Workspace.IsButtonShown(WorkspaceToolbar.Content, "open"));
    }

    /// <summary>Forwards to the real store and records every edit committed through it.</summary>
    private sealed class Recorder(JsonSettingsStore inner) : ISettingsStore
    {
        public List<SettingsEdit> Edits { get; } = [];

        public SettingsLoadResult LoadOrCreate() => inner.LoadOrCreate();

        public void Save(AppSettings settings) => inner.Save(settings);

        public SettingsUpdateResult Update(SettingsEdit edit, AppSettings fallback)
        {
            Edits.Add(edit);
            return inner.Update(edit, fallback);
        }
    }
}
