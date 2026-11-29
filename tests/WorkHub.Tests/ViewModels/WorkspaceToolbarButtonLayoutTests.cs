using WorkHub.Core.Diagnostics;
using WorkHub.Core.Settings;
using WorkHub.Core.Workspace;
using WorkHub.Infrastructure.Persistence;
using WorkHub.Infrastructure.Settings;
using WorkHub.Presentation.ViewModels;
using WorkHub.Tests.TestSupport;

namespace WorkHub.Tests.ViewModels;

/// <summary>
/// Phase 27 (proposal Revision 2 §3.4, §3.4.1, §6.3 TB-V1–V6): the toolbar / More matrix for both toolbars, each button's own
/// visibility, the content separators (rule 2), command access with hidden buttons, and refresh after a save or start-up load.
/// The project-Trash and "no Project" rules of the content toolbar live in the view (TG27-C5).
/// </summary>
public sealed class WorkspaceToolbarButtonLayoutTests : IDisposable
{
    private static readonly WorkspaceToolbar[] Both = [WorkspaceToolbar.Tree, WorkspaceToolbar.Content];

    private readonly TempWorkHubRoot _root = new();
    private readonly FakeDialogs _dialogs = new();
    private readonly WorkspaceService _workspace;

    public WorkspaceToolbarButtonLayoutTests()
    {
        _root.CreateInitializer().Initialize();
        _workspace = new WorkspaceService(new SqliteWorkspaceStore(new SqliteConnectionFactory(_root.Paths.DatabaseFile)));
    }

    public void Dispose() => _root.Dispose();

    private SettingsService Settings()
    {
        var store = new JsonSettingsStore(_root.Paths.SettingsFile);
        var service = new SettingsService(store, _ => true);
        service.Initialize(store.LoadOrCreate());
        return service;
    }

    private async Task<WorkspaceAreaViewModel> Area(SettingsService? settings)
    {
        var area = new WorkspaceAreaViewModel(_workspace, _dialogs, NullAppLog.Instance, settings: settings);
        area.IsTabSelected = true;
        await area.RootLoad;
        return area;
    }

    private static IReadOnlyList<WorkspaceToolbarButton> Buttons(WorkspaceToolbar toolbar) => WorkspaceToolbarButtons.For(toolbar);

    private static async Task Hide(SettingsService settings, WorkspaceToolbar toolbar, IEnumerable<string> ids)
    {
        var changes = new WorkspaceButtonChanges(ids.Select(id => new KeyValuePair<WorkspaceButtonKey, bool>(new WorkspaceButtonKey(toolbar, id), false)));
        if (changes.IsEmpty)
            return;
        var result = await settings.SaveUiPreferencesAsync(null, null, buttons: changes);
        Assert.True(result.Saved, result.Error);
    }

    private static bool ToolbarVisible(WorkspaceAreaViewModel area, WorkspaceToolbar toolbar) =>
        toolbar == WorkspaceToolbar.Tree ? area.IsTreeToolbarVisible : area.IsContentToolbarVisible;

    private static bool MoreVisible(WorkspaceAreaViewModel area, WorkspaceToolbar toolbar) =>
        toolbar == WorkspaceToolbar.Tree ? area.IsTreeMoreVisible || area.IsTreeToolbarMoreVisible : area.IsContentMoreVisible; // either tree More

    private static ToolbarFlags ButtonFlags(WorkspaceAreaViewModel area, WorkspaceToolbar toolbar) =>
        toolbar == WorkspaceToolbar.Tree ? area.TreeButtonVisible : area.ContentButtonVisible;

    private async Task<long> Project(string name) =>
        (await _workspace.CreateProjectAsync(null, new ProjectDraft(name, ProjectStatus.Active, $"About {name}", null, $"PM of {name}"))).Value!.Id;

    // ---- TB-V1 / TB-V3: the matrix, for both toolbars ----------------------------------------------------------------------------

    public static TheoryData<WorkspaceToolbar, string> Matrix()
    {
        var data = new TheoryData<WorkspaceToolbar, string>();
        foreach (var toolbar in Both)
        {
            foreach (var state in new[] { "none hidden", "one hidden", "all but one hidden", "all hidden", "switch off", "switch off with hidden buttons" })
                data.Add(toolbar, state);
        }
        return data;
    }

    [Theory]
    [MemberData(nameof(Matrix))]
    public async Task TB_V3_ToolbarAndMore_FollowTheMatrix(WorkspaceToolbar toolbar, string state)
    {
        var settings = Settings();
        var ids = Buttons(toolbar).Select(b => b.Id).ToList();
        var hidden = state switch
        {
            "one hidden" => ids.Take(1).ToList(),
            "all but one hidden" => ids.Skip(1).ToList(),
            "all hidden" => ids,
            "switch off with hidden buttons" => ids.Take(2).ToList(),
            _ => [],
        };
        await Hide(settings, toolbar, hidden);
        if (state.StartsWith("switch off", StringComparison.Ordinal))
            Assert.True((await settings.SaveWorkspaceToolbarAsync(toolbar, false)).Saved);
        var savedBefore = new JsonSettingsStore(_root.Paths.SettingsFile).LoadOrCreate().Settings.Ui.Workspace;
        var area = await Area(settings);

        var (expectToolbar, expectMore) = state switch
        {
            "none hidden" => (true, false),
            "one hidden" or "all but one hidden" => (true, true),
            _ => (false, true), // all hidden, switch off: collapsed, More stays
        };
        Assert.Equal(expectToolbar, ToolbarVisible(area, toolbar));
        if (toolbar == WorkspaceToolbar.Tree)
        {
            // Review fix: exactly one active tree More — at the end of the toolbar while some buttons are hidden, beside search
            // while the toolbar is collapsed; none when nothing is hidden.
            var (expectInline, expectBeside) = state switch
            {
                "none hidden" => (false, false),
                "one hidden" or "all but one hidden" => (true, false),
                _ => (false, true),
            };
            Assert.Equal(expectInline, area.IsTreeToolbarMoreVisible);
            Assert.Equal(expectBeside, area.IsTreeMoreVisible);
            Assert.False(area.IsTreeToolbarMoreVisible && area.IsTreeMoreVisible);
            Assert.Equal(expectMore, area.IsTreeToolbarMoreVisible || area.IsTreeMoreVisible); // together: the approved matrix
        }
        else
        {
            Assert.Equal(expectMore, MoreVisible(area, toolbar)); // the content toolbar keeps its single More
        }
        // TB-V1: each button follows its own saved value (the toolbar collapse covers the switch).
        Assert.All(ids, id => Assert.Equal(!hidden.Contains(id), ButtonFlags(area, toolbar)[id]));
        // The other toolbar is untouched.
        var other = toolbar == WorkspaceToolbar.Tree ? WorkspaceToolbar.Content : WorkspaceToolbar.Tree;
        Assert.True(ToolbarVisible(area, other));
        Assert.False(MoreVisible(area, other));
        // Nothing was rewritten: an emptied toolbar keeps its switch on (Q5(a)); a switched-off toolbar keeps its per-button values.
        var saved = new JsonSettingsStore(_root.Paths.SettingsFile).LoadOrCreate().Settings.Ui.Workspace;
        Assert.Equal(!state.StartsWith("switch off", StringComparison.Ordinal), saved.IsShown(toolbar));
        Assert.All(ids, id => Assert.Equal(savedBefore.IsButtonShown(toolbar, id), saved.IsButtonShown(toolbar, id)));
    }

    [Fact]
    public async Task TB_V3_WithoutSettings_EveryToolbarAndButtonIsShown_AndNoMore()
    {
        var area = await Area(null);

        Assert.True(area.IsTreeToolbarVisible && area.IsContentToolbarVisible);
        Assert.False(area.IsTreeMoreVisible || area.IsTreeToolbarMoreVisible || area.IsContentMoreVisible);
        Assert.All(Buttons(WorkspaceToolbar.Tree), b => Assert.True(area.TreeButtonVisible[b.Id]));
        Assert.All(Buttons(WorkspaceToolbar.Content), b => Assert.True(area.ContentButtonVisible[b.Id]));
        Assert.False(area.CustomizeAvailable());
    }

    // ---- TB-V2: commands stay usable ------------------------------------------------------------------------------------------------

    [Fact]
    public async Task TB_V2_HidingEveryTreeButton_KeepsEveryTreeCommandUsable()
    {
        await Project("Alpha");
        var settings = Settings();
        await Hide(settings, WorkspaceToolbar.Tree, Buttons(WorkspaceToolbar.Tree).Select(b => b.Id));
        var area = await Area(settings);

        Assert.True(area.NewFolderCommand.CanExecute(null));
        Assert.True(area.NewProjectCommand.CanExecute(null));
        area.SelectedNode = area.Roots.Single(n => n.Name == "Alpha");
        Assert.True(area.RenameCommand.CanExecute(null));
        Assert.True(area.MoveCommand.CanExecute(null));
        Assert.True(area.ArchiveProjectCommand.CanExecute(null));
        Assert.True(area.TrashProjectCommand.CanExecute(null));
        Assert.True(area.IsTreeMoreVisible); // collapsed: the More beside search (WorkspaceSelectionMenu) reaches them all (TG27-C2)
        Assert.False(area.IsTreeToolbarMoreVisible);
    }

    // ---- TB-V4: content separators (rule 2) ------------------------------------------------------------------------------------------

    public static TheoryData<string, string> SeparatorCases() => new()
    {
        // hidden groups → the expected strip: groups in order with "|" for each visible separator
        { "", "navigate|item|check|trash" },
        { "check", "navigate|item|trash" },        // Check fully hidden, Item and Trash visible: exactly one separator between them
        { "navigate", "item|check|trash" },        // none at the start
        { "trash", "navigate|item|check" },        // none at the end
        { "navigate,check,trash", "item" },        // only one group: no separator
        { "navigate,item", "check|trash" },
        { "item,check", "navigate|trash" },
    };

    [Theory]
    [MemberData(nameof(SeparatorCases))]
    public async Task TB_V4_ContentSeparators_ExactlyOneBetweenConsecutiveVisibleGroups(string hiddenGroups, string expected)
    {
        var settings = Settings();
        var groups = hiddenGroups.Split(',', StringSplitOptions.RemoveEmptyEntries);
        await Hide(settings, WorkspaceToolbar.Content, Buttons(WorkspaceToolbar.Content).Where(b => groups.Contains(b.Group)).Select(b => b.Id));
        var area = await Area(settings);

        var strip = string.Concat(WorkspaceToolbarButtons.ContentGroups
            .Where(g => !groups.Contains(g))
            .Select(g => (area.ContentSeparatorBefore[g] ? "|" : string.Empty) + g));
        Assert.Equal(expected, strip);
        Assert.False(area.ContentSeparatorBefore[WorkspaceToolbarButtons.ContentNavigate]); // the first group never has one
        foreach (var hiddenGroup in groups)
            Assert.False(area.ContentSeparatorBefore[hiddenGroup]); // a hidden group draws no separator
    }

    [Fact]
    public async Task TB_V4_APartlyHiddenGroup_KeepsItsSeparators()
    {
        var settings = Settings();
        await Hide(settings, WorkspaceToolbar.Content, ["check", "checkAll"]); // Stop checking still visible
        var area = await Area(settings);

        Assert.True(area.ContentSeparatorBefore[WorkspaceToolbarButtons.ContentCheck]);
        Assert.True(area.ContentSeparatorBefore[WorkspaceToolbarButtons.ContentTrash]);
    }

    // ---- TB-V5 / TB-V6: refresh -----------------------------------------------------------------------------------------------------

    [Fact]
    public async Task TB_V5_ASaveRefreshesTheFlags_AndRaisesTheirNotifications()
    {
        // The area lives on a UI-like context (as in the main window); the three notifications are awaited there with a timeout,
        // because the preferences view model delivers its change on the context it was created on.
        var settings = Settings();
        var context = new SingleThreadContext();
        var moreNotified = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var toolbarNotified = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        var indexerNotified = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        WorkspaceAreaViewModel? area = null;
        try
        {
            await context.RunAsync(async () =>
            {
                area = await Area(settings); // created on the context: its preferences capture it
                area.PropertyChanged += (_, e) =>
                {
                    if (e.PropertyName == nameof(WorkspaceAreaViewModel.IsContentMoreVisible))
                        moreNotified.TrySetResult(context.IsCurrentThread);
                    if (e.PropertyName == nameof(WorkspaceAreaViewModel.IsContentToolbarVisible))
                        toolbarNotified.TrySetResult(context.IsCurrentThread);
                };
                area.ContentButtonVisible.PropertyChanged += (_, e) =>
                {
                    if (e.PropertyName == ToolbarFlags.IndexerName)
                        indexerNotified.TrySetResult(context.IsCurrentThread);
                };

                await Hide(settings, WorkspaceToolbar.Content, ["openTrash"]); // the save, started on the context
            }, TimeSpan.FromSeconds(20));

            var onContext = await Task.WhenAll(moreNotified.Task, toolbarNotified.Task, indexerNotified.Task).WaitAsync(TimeSpan.FromSeconds(10));
            Assert.Equal([true, true, true], onContext); // all three arrived, each on the area's context

            var (buttonShown, moreVisible) = (true, false);
            await context.RunAsync(() =>
            {
                (buttonShown, moreVisible) = (area!.ContentButtonVisible["openTrash"], area.IsContentMoreVisible);
                return Task.CompletedTask;
            }, TimeSpan.FromSeconds(10));
            Assert.False(buttonShown);
            Assert.True(moreVisible);
        }
        finally
        {
            Assert.True(context.Stop(TimeSpan.FromSeconds(5)));
        }
    }

    [Fact]
    public async Task TB_V5_ChangedRaisedOffTheUiThread_ReachesTheAreaOnItsContext()
    {
        var settings = Settings();
        var context = new SingleThreadContext();
        var notifiedOnContext = new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
        await context.RunAsync(async () =>
        {
            var area = await Area(settings); // created on the context: its preferences capture it
            area.PropertyChanged += (_, e) =>
            {
                if (e.PropertyName == nameof(WorkspaceAreaViewModel.IsTreeToolbarMoreVisible))
                    notifiedOnContext.TrySetResult(context.IsCurrentThread);
            };
        }, TimeSpan.FromSeconds(20));

        Assert.True((await Task.Run(() => settings.SaveUiPreferencesAsync(null, null, buttons: WorkspaceButtonChanges.For(WorkspaceToolbar.Tree, "rename", false)))).Saved);

        Assert.True(await notifiedOnContext.Task.WaitAsync(TimeSpan.FromSeconds(10)));
        Assert.True(context.Stop(TimeSpan.FromSeconds(5)));
    }

    [Fact]
    public async Task TB_V6_PreferencesLoadedAfterTheViewModelWasCreated_AreApplied()
    {
        var saved = Settings();
        await Hide(saved, WorkspaceToolbar.Tree, ["rename"]);

        var store = new JsonSettingsStore(_root.Paths.SettingsFile);
        var startup = new SettingsService(store, _ => true); // not initialized yet: defaults
        var area = await Area(startup);
        Assert.True(area.TreeButtonVisible["rename"]);
        Assert.False(area.IsTreeMoreVisible || area.IsTreeToolbarMoreVisible);

        startup.Initialize(store.LoadOrCreate()); // what MainViewModel.InitializeAsync does

        Assert.False(area.TreeButtonVisible["rename"]);
        Assert.True(area.IsTreeToolbarMoreVisible); // one button hidden: the More at the end of the toolbar
        Assert.False(area.IsTreeMoreVisible);
        Assert.True(area.IsTreeToolbarVisible);
    }

    // ---- Customize buttons… (Q3(a)) -----------------------------------------------------------------------------------------------

    [Fact]
    public async Task CustomizeButtons_IsEnabledOnlyOnceWired_AndOpensTheWorkspaceSettings()
    {
        var area = await Area(Settings());
        var preferences = area.Preferences!;
        Assert.False(preferences.CustomizeButtonsCommand.CanExecute(null));

        var opened = 0;
        preferences.OpenWorkspaceSettings = () => { opened++; return Task.CompletedTask; };
        Assert.True(preferences.CustomizeButtonsCommand.CanExecute(null));
        await preferences.CustomizeButtonsCommand.ExecuteAsync();

        Assert.Equal(1, opened);
    }
}

internal static class WorkspaceAreaTestExtensions
{
    /// <summary>"Customize buttons…" needs wired preferences.</summary>
    public static bool CustomizeAvailable(this WorkspaceAreaViewModel area) => area.Preferences?.CustomizeButtonsCommand.CanExecute(null) ?? false;
}
