using System.Text.Json.Nodes;
using WorkHub.Core.Settings;
using WorkHub.Infrastructure.Settings;
using WorkHub.Tests.TestSupport;

namespace WorkHub.Tests.Settings;

/// <summary>
/// Phase 27 (proposal Revision 2 §3.1–§3.5, §6.1): per-button preferences <c>ui.workspace.treeButtons.&lt;id&gt;</c> /
/// <c>contentButtons.&lt;id&gt;</c>. Missing = shown; a new profile has neither object; only the changed pairs are written, on
/// the file as it is under the lock; ids unknown to this build are kept; wrong types follow the unreadable-file rule.
/// </summary>
public sealed class WorkspaceButtonSettingsTests : IDisposable
{
    private const string FileWithUnknownMembers = """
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
            "window": { "left": 10, "top": 20, "width": 900, "height": 600, "isMaximized": false, "futureWindowFlag": 1 },
            "workspace": {
              "showTreeToolbar": true, "showSelectionToolbar": false, "showContentToolbar": true, "futureWorkspaceFlag": "keep",
              "treeButtons": { "futureTreeButton": false },
              "contentButtons": { "futureContentButton": true }
            },
            "notes": { "autosave": true, "x-notes": "keep" },
            "futureUiSection": 42
          }
        }
        """;

    private readonly TempWorkHubRoot _root = new();

    public void Dispose() => _root.Dispose();

    private string File_ => _root.Paths.SettingsFile;

    private (SettingsService Service, JsonSettingsStore Store) NewInstance(TimeSpan? lockTimeout = null)
    {
        var store = new JsonSettingsStore(File_, lockTimeout: lockTimeout);
        var service = new SettingsService(store, _ => true);
        service.Initialize(store.LoadOrCreate());
        return (service, store);
    }

    private void WriteFile(string json)
    {
        Directory.CreateDirectory(_root.Paths.ConfigDirectory);
        File.WriteAllText(File_, json);
    }

    private JsonObject Read() => JsonNode.Parse(File.ReadAllText(File_))!.AsObject();

    private JsonObject Workspace() => Read()["ui"]!["workspace"]!.AsObject();

    private WorkspaceUiSettings Loaded() => new JsonSettingsStore(File_).LoadOrCreate().Settings.Ui.Workspace;

    private static Task<SettingsSaveResult> SaveButtons(SettingsService service, params (WorkspaceToolbar Toolbar, string Id, bool Show)[] pairs) =>
        service.SaveUiPreferencesAsync(toolbars: null, notesAutoSave: null, allowReplacingUnreadableFile: false,
            buttons: new WorkspaceButtonChanges(pairs.Select(p => new KeyValuePair<WorkspaceButtonKey, bool>(new WorkspaceButtonKey(p.Toolbar, p.Id), p.Show))));

    private static void AssertEqualExcept(JsonObject before, JsonObject after, params string[] changedPaths)
    {
        var expected = JsonNode.Parse(before.ToJsonString())!.AsObject();
        var actual = JsonNode.Parse(after.ToJsonString())!.AsObject();
        foreach (var path in changedPaths)
        {
            Remove(expected, path);
            Remove(actual, path);
        }

        Assert.True(JsonNode.DeepEquals(expected, actual), $"Unrelated settings changed.\nBefore: {expected.ToJsonString()}\nAfter:  {actual.ToJsonString()}");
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

    private static string ObjectOf(WorkspaceToolbar toolbar) => toolbar == WorkspaceToolbar.Tree ? "treeButtons" : "contentButtons";

    public static TheoryData<WorkspaceToolbar, string> EveryButton()
    {
        var data = new TheoryData<WorkspaceToolbar, string>();
        foreach (var button in WorkspaceToolbarButtons.Tree.Concat(WorkspaceToolbarButtons.Content))
            data.Add(button.Toolbar, button.Id);
        return data;
    }

    // ---- Catalogue (§2.2) -------------------------------------------------------------------------------------------------

    [Fact]
    public void Catalogue_HasTheNineTreeAndFourteenContentButtons_InToolbarOrder()
    {
        Assert.Equal(["newFolder", "newProject", "rename", "moveTo", "archiveProject", "trashProject", "archiveFolder", "trashFolder", "removeFolder"],
            WorkspaceToolbarButtons.Tree.Select(b => b.Id));
        Assert.Equal(["up", "newFolder", "newLink", "newNote", "open", "edit", "move", "copyToProject", "moveToProject", "moveToTrash",
                "check", "checkAll", "stopChecking", "openTrash"],
            WorkspaceToolbarButtons.Content.Select(b => b.Id));
        Assert.Equal(["navigate", "item", "check", "trash"], WorkspaceToolbarButtons.ContentGroups);
        Assert.Throws<ArgumentOutOfRangeException>(() => WorkspaceToolbarButtons.For(WorkspaceToolbar.Selection)); // Q1(a)
    }

    // ---- TB-D1 / TB-D2: defaults ------------------------------------------------------------------------------------------

    [Fact]
    public void TB_D1_NewProfile_ShowsEveryButton_AndTheCreatedFileHasNoButtonObjects()
    {
        var (service, _) = NewInstance(); // no file: defaults are written

        Assert.All(WorkspaceToolbarButtons.Tree.Concat(WorkspaceToolbarButtons.Content),
            b => Assert.True(service.Current.Ui.Workspace.IsButtonShown(b.Toolbar, b.Id)));
        var workspace = Read()["ui"]?["workspace"] as JsonObject;
        Assert.False(workspace?.ContainsKey("treeButtons") ?? false);
        Assert.False(workspace?.ContainsKey("contentButtons") ?? false);
        Assert.Equal(AppSettings.CurrentSettingsVersion, Read()["settingsVersion"]!.GetValue<int>()); // no version bump
    }

    [Theory]
    [InlineData("""{ "settingsVersion": 2, "ui": { "workspace": { } } }""")]
    [InlineData("""{ "settingsVersion": 2, "ui": { "workspace": { "treeButtons": { }, "contentButtons": { } } } }""")]
    [InlineData("""{ "settingsVersion": 2, "ui": { "workspace": { "treeButtons": { "futureTreeButton": false }, "contentButtons": { "x": false } } } }""")]
    [InlineData("""{ "settingsVersion": 2, "ui": { "workspace": { "treeButtons": null } } }""")]
    public void TB_D2_MissingEmptyOrUnknownOnly_ShowsEveryKnownButton(string json)
    {
        WriteFile(json);

        var workspace = NewInstance().Service.Current.Ui.Workspace;

        Assert.All(WorkspaceToolbarButtons.Tree.Concat(WorkspaceToolbarButtons.Content), b => Assert.True(workspace.IsButtonShown(b.Toolbar, b.Id)));
    }

    [Fact]
    public async Task TB_D2_UnknownIds_AreKeptInMemoryAndOnTheNextSave()
    {
        WriteFile(FileWithUnknownMembers);
        var (service, _) = NewInstance();
        Assert.False(service.Current.Ui.Workspace.TreeButtons!["futureTreeButton"]);

        Assert.True((await SaveButtons(service, (WorkspaceToolbar.Tree, "rename", false))).Saved);

        Assert.False(Workspace()["treeButtons"]!["futureTreeButton"]!.GetValue<bool>());
        Assert.True(Workspace()["contentButtons"]!["futureContentButton"]!.GetValue<bool>());
        Assert.False(service.Current.Ui.Workspace.TreeButtons!["futureTreeButton"]);
    }

    // ---- TB-M1 – TB-M4: old profiles ---------------------------------------------------------------------------------------

    [Fact]
    public async Task TB_M1_OldTreeSwitchOff_StaysHidden_AndNoButtonKeyIsCreatedByLoadingOrAnUnrelatedSave()
    {
        WriteFile("""{ "settingsVersion": 2, "ui": { "workspace": { "showTreeToolbar": false } } }""");
        var (service, _) = NewInstance();

        var workspace = service.Current.Ui.Workspace;
        Assert.False(WorkspaceToolbarLayout.IsToolbarVisible(workspace, WorkspaceToolbar.Tree));
        Assert.True(WorkspaceToolbarLayout.IsMoreVisible(workspace, WorkspaceToolbar.Tree));
        Assert.Null(workspace.TreeButtons);

        Assert.True((await service.SaveNotesAutoSaveAsync(true)).Saved); // unrelated saves
        Assert.True((await service.SaveWorkspaceToolbarAsync(WorkspaceToolbar.Selection, false)).Saved);
        var draft = service.CreateRepositoryDraft();
        draft.Git.Host = "http://git.example.test/";
        Assert.True((await service.SaveRepositoryAsync(draft, WorkHub.Core.Repositories.RepositoryUsage.None)).Saved);

        Assert.False(Workspace().ContainsKey("treeButtons"));
        Assert.False(Workspace().ContainsKey("contentButtons"));
        Assert.False(Workspace()["showTreeToolbar"]!.GetValue<bool>());
    }

    [Fact]
    public async Task TB_M2_OldContentSwitchOffWithAHiddenButton_TurningTheSwitchOnShowsAllButThatButton()
    {
        WriteFile("""{ "settingsVersion": 2, "ui": { "workspace": { "showContentToolbar": false, "contentButtons": { "check": false } } } }""");
        var (service, _) = NewInstance();
        Assert.False(WorkspaceToolbarLayout.IsToolbarVisible(service.Current.Ui.Workspace, WorkspaceToolbar.Content));

        Assert.True((await service.SaveWorkspaceToolbarAsync(WorkspaceToolbar.Content, true)).Saved);

        var workspace = service.Current.Ui.Workspace;
        Assert.True(WorkspaceToolbarLayout.IsToolbarVisible(workspace, WorkspaceToolbar.Content));
        Assert.All(WorkspaceToolbarButtons.Content, b => Assert.Equal(b.Id != "check", workspace.IsButtonShown(WorkspaceToolbar.Content, b.Id)));
        Assert.False(Workspace()["contentButtons"]!["check"]!.GetValue<bool>()); // the switch never rewrites per-button keys
    }

    [Fact]
    public void TB_M3_OldSelectionSwitchOff_KeepsItsMeaning()
    {
        WriteFile("""{ "settingsVersion": 2, "ui": { "workspace": { "showSelectionToolbar": false } } }""");

        var workspace = NewInstance().Service.Current.Ui.Workspace;

        Assert.False(workspace.ShowSelectionToolbar);
        Assert.True(WorkspaceToolbarLayout.IsToolbarVisible(workspace, WorkspaceToolbar.Tree));
        Assert.True(WorkspaceToolbarLayout.IsToolbarVisible(workspace, WorkspaceToolbar.Content));
    }

    [Fact]
    public async Task TB_M4_TheUnchangedToolbarQuickSave_KeepsTheButtonObjectsUntouched()
    {
        // The Phase 13A–26 save paths (toolbar switch, autosave, window state) name only their own members, so a build that
        // does not know the button objects keeps them when it saves. Here the same unchanged paths run against a Phase 27 file.
        WriteFile(FileWithUnknownMembers.Replace("\"futureTreeButton\": false", "\"rename\": false, \"futureTreeButton\": false"));
        var (service, _) = NewInstance();
        var before = Read();

        Assert.True((await service.SaveWorkspaceToolbarAsync(WorkspaceToolbar.Tree, false)).Saved);
        Assert.True((await service.SaveNotesAutoSaveAsync(false)).Saved);

        AssertEqualExcept(before, Read(), "ui.workspace.showTreeToolbar", "ui.notes.autosave");
        Assert.False(Workspace()["treeButtons"]!["rename"]!.GetValue<bool>());
    }

    // ---- TB-S1 – TB-S4: only the named pair ---------------------------------------------------------------------------------

    [Theory]
    [MemberData(nameof(EveryButton))]
    public async Task TB_S1_HidingOneButton_WritesExactlyThatKey(WorkspaceToolbar toolbar, string id)
    {
        WriteFile(FileWithUnknownMembers);
        var (service, _) = NewInstance();
        var before = Read();

        var result = await SaveButtons(service, (toolbar, id, false));

        Assert.True(result.Saved, result.Error);
        var after = Read();
        Assert.False(after["ui"]!["workspace"]![ObjectOf(toolbar)]![id]!.GetValue<bool>());
        AssertEqualExcept(before, after, $"ui.workspace.{ObjectOf(toolbar)}.{id}");
        Assert.False(service.Current.Ui.Workspace.IsButtonShown(toolbar, id));
        Assert.All(WorkspaceToolbarButtons.Tree.Concat(WorkspaceToolbarButtons.Content).Where(b => b.Toolbar != toolbar || b.Id != id),
            b => Assert.True(service.Current.Ui.Workspace.IsButtonShown(b.Toolbar, b.Id)));
    }

    [Fact]
    public async Task TB_S1_TheFirstHiddenButton_CreatesOnlyItsObject()
    {
        WriteFile("""{ "settingsVersion": 2, "ui": { "workspace": { "futureWorkspaceFlag": "keep" } } }""");
        var (service, _) = NewInstance();

        Assert.True((await SaveButtons(service, (WorkspaceToolbar.Content, "checkAll", false))).Saved);

        Assert.Equal(["contentButtons", "futureWorkspaceFlag"], Workspace().Select(p => p.Key).Order());
        Assert.Equal(["checkAll"], Workspace()["contentButtons"]!.AsObject().Select(p => p.Key));
    }

    [Fact]
    public async Task TB_S2_ShowingItAgain_WritesTrue_AndNothingElse()
    {
        WriteFile(FileWithUnknownMembers);
        var (service, _) = NewInstance();
        Assert.True((await SaveButtons(service, (WorkspaceToolbar.Tree, "archiveFolder", false))).Saved);
        var before = Read();

        Assert.True((await SaveButtons(service, (WorkspaceToolbar.Tree, "archiveFolder", true))).Saved);

        var after = Read();
        Assert.True(after["ui"]!["workspace"]!["treeButtons"]!["archiveFolder"]!.GetValue<bool>()); // written as true, not removed
        AssertEqualExcept(before, after, "ui.workspace.treeButtons.archiveFolder");
    }

    [Fact]
    public async Task TB_S3_IdsAreReadCaseInsensitively_AndTheWriteUpdatesThatMember()
    {
        WriteFile("""{ "settingsVersion": 2, "ui": { "workspace": { "contentButtons": { "CheckAll": false } } } }""");
        var (service, _) = NewInstance();
        Assert.False(service.Current.Ui.Workspace.IsButtonShown(WorkspaceToolbar.Content, "checkAll"));
        Assert.False(service.Current.Ui.Workspace.IsButtonShown(WorkspaceToolbar.Content, "CHECKALL"));

        Assert.True((await SaveButtons(service, (WorkspaceToolbar.Content, "checkAll", true))).Saved);

        var buttons = Workspace()["contentButtons"]!.AsObject();
        var member = Assert.Single(buttons); // no second member with another casing
        Assert.True(member.Value!.GetValue<bool>());
        Assert.True(Loaded().IsButtonShown(WorkspaceToolbar.Content, "checkAll"));
    }

    [Fact]
    public async Task TB_S4_AnUnknownId_IsRefusedBeforeTheLock_AndNothingIsWritten()
    {
        WriteFile(FileWithUnknownMembers);
        var (service, store) = NewInstance(TimeSpan.FromMilliseconds(200));
        var before = File.ReadAllBytes(File_);

        Assert.Throws<ArgumentException>(() => WorkspaceButtonChanges.For(WorkspaceToolbar.Tree, "futureTreeButton", false));
        Assert.Throws<ArgumentException>(() => WorkspaceButtonChanges.For(WorkspaceToolbar.Content, "rename", false)); // a tree id
        Assert.Throws<ArgumentException>(() => WorkspaceButtonChanges.For(WorkspaceToolbar.Selection, "edit", false)); // Q1(a)
        using (new FileStream(store.LockFile, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None))
            Assert.Throws<ArgumentException>(() => WorkspaceButtonChanges.For(WorkspaceToolbar.Tree, "bogus", false)); // no wait for the lock

        Assert.Equal(before, File.ReadAllBytes(File_));
        Assert.Equal("checkAll", WorkspaceButtonChanges.For(WorkspaceToolbar.Content, "CHECKALL", false).Changes.Keys.Single().Id); // catalogue spelling
        Assert.True(service.Current.Ui.Workspace.IsButtonShown(WorkspaceToolbar.Tree, "rename"));
    }

    // ---- TB-S5 – TB-S8: two instances (§3.5) ---------------------------------------------------------------------------------

    [Fact]
    public async Task TB_S5_StaleInstance_FileHasBoth_SaverSeesBoth_OtherSeesBothOnlyAfterReload()
    {
        var (a, store) = NewInstance();
        var (b, _) = NewInstance(); // loaded before A's save: its Current is stale below

        Assert.True((await SaveButtons(a, (WorkspaceToolbar.Tree, "rename", false))).Saved);
        Assert.True((await SaveButtons(b, (WorkspaceToolbar.Content, "checkAll", false))).Saved); // B sends only checkAll

        // 1. File: both pairs.
        Assert.False(Workspace()["treeButtons"]!["rename"]!.GetValue<bool>());
        Assert.False(Workspace()["contentButtons"]!["checkAll"]!.GetValue<bool>());
        // 2. B.Current: the merged snapshot B's save wrote.
        Assert.False(b.Current.Ui.Workspace.IsButtonShown(WorkspaceToolbar.Tree, "rename"));
        Assert.False(b.Current.Ui.Workspace.IsButtonShown(WorkspaceToolbar.Content, "checkAll"));
        // 3. A.Current: only A's own save; A has not seen B's.
        Assert.False(a.Current.Ui.Workspace.IsButtonShown(WorkspaceToolbar.Tree, "rename"));
        Assert.True(a.Current.Ui.Workspace.IsButtonShown(WorkspaceToolbar.Content, "checkAll"));

        // Variant (a): A re-reads the settings.
        a.Initialize(store.LoadOrCreate());
        Assert.False(a.Current.Ui.Workspace.IsButtonShown(WorkspaceToolbar.Tree, "rename"));
        Assert.False(a.Current.Ui.Workspace.IsButtonShown(WorkspaceToolbar.Content, "checkAll"));
    }

    [Fact]
    public async Task TB_S5_StaleInstance_SeesBothAfterItsNextSave_WhichSendsOnlyItsOwnPair()
    {
        var a = new RecordingService(File_);
        var (b, _) = NewInstance();

        Assert.True((await SaveButtons(a.Service, (WorkspaceToolbar.Tree, "rename", false))).Saved);
        Assert.True((await SaveButtons(b, (WorkspaceToolbar.Content, "checkAll", false))).Saved);
        Assert.True(a.Service.Current.Ui.Workspace.IsButtonShown(WorkspaceToolbar.Content, "checkAll")); // not yet known

        // Variant (b): A completes another save (hiding newNote).
        Assert.True((await SaveButtons(a.Service, (WorkspaceToolbar.Content, "newNote", false))).Saved);

        var last = a.Edits[^1].Buttons!.Changes;
        Assert.Equal([new WorkspaceButtonKey(WorkspaceToolbar.Content, "newNote")], last.Keys); // only the changed pair is sent
        var current = a.Service.Current.Ui.Workspace;
        Assert.False(current.IsButtonShown(WorkspaceToolbar.Tree, "rename"));
        Assert.False(current.IsButtonShown(WorkspaceToolbar.Content, "checkAll"));
        Assert.False(current.IsButtonShown(WorkspaceToolbar.Content, "newNote"));
    }

    [Fact]
    public async Task TB_S8_RepositoryAutosaveAndWindowStateSavedMeanwhile_AreKeptByAButtonSave()
    {
        WriteFile(FileWithUnknownMembers);
        var (a, _) = NewInstance();
        var (b, _) = NewInstance();
        var draft = b.CreateRepositoryDraft();
        draft.Svn.Host = "http://svn-new.example.test/svn/";
        Assert.True((await b.SaveRepositoryAsync(draft, WorkHub.Core.Repositories.RepositoryUsage.None)).Saved);
        Assert.True((await b.SaveNotesAutoSaveAsync(false)).Saved);
        Assert.True(b.SaveWindowState(new UiStateChanges { Left = 1, Top = 2, Width = 1000, Height = 700, IsMaximized = true, LastPrimaryTab = "Repository" },
            SaveBudget.Unlimited).Saved);
        var before = Read();

        Assert.True((await SaveButtons(a, (WorkspaceToolbar.Tree, "moveTo", false))).Saved);

        AssertEqualExcept(before, Read(), "ui.workspace.treeButtons.moveTo");
        Assert.Equal("http://svn-new.example.test/svn/", a.Current.Repository.Svn.Host);
    }

    // ---- TB-S9 – TB-S11: failures --------------------------------------------------------------------------------------------

    [Fact]
    public async Task TB_S9_UnreadableFile_IsNotReplacedWithoutTheDialog_AndTheDialogSaveKeepsACopy()
    {
        WriteFile("{ not json");
        var (service, _) = NewInstance();

        var quick = await SaveButtons(service, (WorkspaceToolbar.Tree, "rename", false)); // allowReplacingUnreadableFile: false
        Assert.False(quick.Saved);
        Assert.Equal("{ not json", File.ReadAllText(File_));

        var dialog = await service.SaveUiPreferencesAsync(null, null, allowReplacingUnreadableFile: true,
            buttons: WorkspaceButtonChanges.For(WorkspaceToolbar.Tree, "rename", false));
        Assert.True(dialog.Saved, dialog.Error);
        Assert.False(Loaded().IsButtonShown(WorkspaceToolbar.Tree, "rename"));
        var copy = Assert.Single(Directory.GetFiles(_root.Paths.ConfigDirectory, "settings.json.invalid-*"));
        Assert.Equal("{ not json", File.ReadAllText(copy));
    }

    [Fact]
    public async Task TB_S10_LockHeldByAnotherProcess_TimesOut_AndChangesNothing()
    {
        var (service, store) = NewInstance(TimeSpan.FromMilliseconds(300));
        var before = File.ReadAllBytes(File_);
        using (new FileStream(store.LockFile, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None))
        {
            var result = await SaveButtons(service, (WorkspaceToolbar.Content, "open", false));
            Assert.False(result.Saved);
            Assert.Contains("another WorkHub window", result.Error);
        }

        Assert.Equal(before, File.ReadAllBytes(File_));
        Assert.True(service.Current.Ui.Workspace.IsButtonShown(WorkspaceToolbar.Content, "open"));
    }

    [Fact]
    public async Task TB_S10_WriteFailure_IsReported_AndCurrentIsUnchanged()
    {
        var (service, _) = NewInstance();
        var before = File.ReadAllBytes(File_);
        File.SetAttributes(File_, FileAttributes.ReadOnly); // the replace step fails
        try
        {
            var result = await SaveButtons(service, (WorkspaceToolbar.Content, "open", false));
            Assert.False(result.Saved);
            Assert.StartsWith("Settings could not be saved", result.Error);
        }
        finally
        {
            File.SetAttributes(File_, FileAttributes.Normal);
        }

        Assert.Equal(before, File.ReadAllBytes(File_));
        Assert.True(service.Current.Ui.Workspace.IsButtonShown(WorkspaceToolbar.Content, "open"));
    }

    [Theory]
    [InlineData("""{ "settingsVersion": 2, "ui": { "workspace": { "treeButtons": 5 } } }""")]
    [InlineData("""{ "settingsVersion": 2, "ui": { "workspace": { "treeButtons": { "rename": "no" } } } }""")]
    [InlineData("""{ "settingsVersion": 2, "ui": { "workspace": { "contentButtons": [ "checkAll" ] } } }""")]
    public async Task TB_S11_WrongTypes_CountAsUnreadable_ForBothSaveKinds(string json)
    {
        WriteFile(json);
        var (service, store) = NewInstance();
        Assert.Equal(SettingsLoadStatus.InvalidFileUsingDefaults, store.LoadOrCreate().Status);

        Assert.False((await service.SaveWorkspaceToolbarAsync(WorkspaceToolbar.Selection, false)).Saved); // quick save refused
        Assert.False((await SaveButtons(service, (WorkspaceToolbar.Tree, "rename", false))).Saved);
        Assert.Equal(json, File.ReadAllText(File_));

        var dialog = await service.SaveUiPreferencesAsync(null, null, allowReplacingUnreadableFile: true,
            buttons: WorkspaceButtonChanges.For(WorkspaceToolbar.Tree, "rename", false));
        Assert.True(dialog.Saved, dialog.Error);
        Assert.Single(Directory.GetFiles(_root.Paths.ConfigDirectory, "settings.json.invalid-*")); // the hand-edited file is kept
    }

    // ---- Model -----------------------------------------------------------------------------------------------------------

    [Fact]
    public void Clone_CopiesTheButtonPreferences_AndDoesNotShareThem()
    {
        var settings = new AppSettings();
        settings.Ui.Workspace.TreeButtons = new Dictionary<string, bool> { ["Rename"] = false };

        var clone = settings.Clone();
        settings.Ui.Workspace.TreeButtons!["rename"] = true;

        Assert.False(clone.Ui.Workspace.IsButtonShown(WorkspaceToolbar.Tree, "rename"));
        Assert.Null(clone.Ui.Workspace.ContentButtons);
    }

    /// <summary>A service whose store records every edit it commits (the observation point for "only the changed pair").</summary>
    private sealed class RecordingService
    {
        public RecordingService(string file)
        {
            var store = new Recorder(new JsonSettingsStore(file), Edits);
            Service = new SettingsService(store, _ => true);
            Service.Initialize(store.LoadOrCreate());
        }

        public SettingsService Service { get; }

        public List<SettingsEdit> Edits { get; } = [];

        private sealed class Recorder(JsonSettingsStore inner, List<SettingsEdit> edits) : ISettingsStore
        {
            public SettingsLoadResult LoadOrCreate() => inner.LoadOrCreate();

            public void Save(AppSettings settings) => inner.Save(settings);

            public SettingsUpdateResult Update(SettingsEdit edit, AppSettings fallback)
            {
                edits.Add(edit);
                return inner.Update(edit, fallback);
            }
        }
    }
}
