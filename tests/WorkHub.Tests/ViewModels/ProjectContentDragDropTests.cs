using System.Reflection;
using WorkHub.Core.Diagnostics;
using WorkHub.Core.Workspace;
using WorkHub.Core.Workspace.Content;
using WorkHub.Infrastructure.Launching;
using WorkHub.Infrastructure.Persistence;
using WorkHub.Presentation.ViewModels;
using WorkHub.Tests.TestSupport;

namespace WorkHub.Tests.ViewModels;

/// <summary>
/// Phase 29 acceptance, view model level (proposal Revision 2 + R2a + R2b §6.1: CD-1–CD-16, CD-6a/6b, CD-13a/13b). The content view runs
/// on a gated content store (every move counted; "moveFolder" / "moveLink" / "moveNote", "list:{id}", "contentState" and "moveTargets" can
/// be held, held commit-first, failed or scripted); a second service on the same SQLite test database plays the other window. A drop is
/// driven through the drag-session API exactly as the window's handlers call it (<see cref="ProjectContentViewModel.BeginDrag"/>,
/// <see cref="ProjectContentViewModel.CanDrop"/>, <see cref="ProjectContentViewModel.Drop"/>). Gates and awaited tasks only, no sleeps;
/// the banner clock is fired by hand. Fake names only. WPF event delivery, cursor and effects: GUI GT29-1–6 (not run here).
/// <para>Every body runs on a <see cref="SingleThreadContext"/>; teardown follows <see cref="ContextTeardown"/>.</para>
/// </summary>
public sealed class ProjectContentDragDropTests : IDisposable
{
    private static readonly TimeSpan BodyTimeout = TimeSpan.FromSeconds(60);
    private static readonly TimeSpan TeardownBound = TimeSpan.FromSeconds(30);

    private readonly TempWorkHubRoot _root = new();
    private readonly FakeDialogs _dialogs = new();
    private readonly SqliteConnectionFactory _connections;
    private readonly GatedProjectContentStore _store;
    private readonly ProjectContentService _content;
    private readonly ProjectContentService _seed;
    private readonly WorkspaceService _workspace;
    private readonly ScriptedLinkChecker _checker = new();
    private readonly TestBannerClock _clock = new();
    private readonly NameFreeLog _log = new();
    private readonly SingleThreadContext _context = new();
    private readonly List<ProjectContentViewModel> _views = [];
    private readonly List<WorkspaceAreaViewModel> _areas = [];
    private readonly long _alpha;
    private int _moveDialogs;

    public ProjectContentDragDropTests()
    {
        _root.CreateInitializer().Initialize();
        _connections = new SqliteConnectionFactory(_root.Paths.DatabaseFile);
        var launcher = new ProcessProjectLinkLauncher(new RecordingProcessStarter(), _ => true, _ => true);
        _store = new GatedProjectContentStore(new SqliteProjectContentStore(_connections));
        _content = new ProjectContentService(_store, launcher);
        _seed = new ProjectContentService(new SqliteProjectContentStore(new SqliteConnectionFactory(_root.Paths.DatabaseFile)), launcher);
        _workspace = new WorkspaceService(new SqliteWorkspaceStore(_connections));
        _alpha = _workspace.CreateProjectAsync(null, new ProjectDraft("Alpha", ProjectStatus.Active)).Result.Value!.Id;
        _dialogs.OnProjectContentMove = _ =>
        {
            _moveDialogs++;
            return false;
        };
    }

    public void Dispose() =>
        ContextTeardown.Run(_context, _store.ReleaseAll,
            [.. _views.Select((view, i) => (ContextTeardown.TrackedSet)(() => Tracked(view, $"view{i}."))),
             .. _areas.Select((area, i) => (ContextTeardown.TrackedSet)(() => TrackedArea(area, $"area{i}.")))],
            _root.Dispose, _root.Paths.Root, TeardownBound);

    private Task InContext(Func<Task> body) => _context.RunAsync(body, BodyTimeout);

    private static IReadOnlyList<(string Name, Task Task)> Tracked(ProjectContentViewModel view, string prefix) =>
    [
        (prefix + "CurrentLoad", view.CurrentLoad), (prefix + "CurrentDrop", view.CurrentDrop), (prefix + "CurrentReconciliation", view.CurrentReconciliation),
        (prefix + "CurrentTrashOperation", view.CurrentTrashOperation), (prefix + "CurrentPreviewLoad", view.CurrentPreviewLoad),
    ];

    private static IReadOnlyList<(string Name, Task Task)> TrackedArea(WorkspaceAreaViewModel area, string prefix) =>
    [
        (prefix + "CurrentDetailsLoad", area.CurrentDetailsLoad), (prefix + "CurrentReconciliation", area.CurrentReconciliation),
        (prefix + "CurrentLifecycleOperation", area.CurrentLifecycleOperation),
    ];

    // ---- Fixture ------------------------------------------------------------------------------------------------------------------

    private async Task<ProjectContentViewModel> Opened(long? folder = null)
    {
        var vm = new ProjectContentViewModel(_content, _checker, _dialogs, _log, new LinkCheckCache(), _alpha, "Alpha") { BannerClock = _clock };
        _views.Add(vm);
        vm.ReportBannerView(visible: true, pointerOver: false, focusWithin: false);
        await vm.ActivateAsync();
        if (folder is not null)
            await vm.NavigateAsync(folder);
        return vm;
    }

    /// <summary>A Workspace area showing <paramref name="projectName"/>'s content (the window's composition).</summary>
    private async Task<(WorkspaceAreaViewModel Area, ProjectContentViewModel View)> AreaOn(string projectName)
    {
        var area = new WorkspaceAreaViewModel(_workspace, _dialogs, _log, _content, _checker) { BannerClock = _clock };
        _areas.Add(area);
        area.IsTabSelected = true;
        await area.RootLoad;
        return (area, await Show(area, projectName));
    }

    private async Task<ProjectContentViewModel> Show(WorkspaceAreaViewModel area, string projectName)
    {
        area.SelectedNode = area.Roots.Single(n => !n.IsPlaceholder && n.Name == projectName);
        var view = area.SelectedContent!;
        _views.Add(view);
        view.ReportBannerView(visible: true, pointerOver: false, focusWithin: false);
        await view.CurrentLoad;
        return view;
    }

    private async Task<ProjectFolder> Folder(string name, long? parent = null, long? project = null) =>
        (await _seed.CreateFolderAsync(project ?? _alpha, parent, name)).Value!;

    private async Task<ProjectLink> Link(string name, long? folder = null, long? project = null) =>
        (await _seed.CreateLinkAsync(project ?? _alpha, folder, new ProjectLinkDraft(name, ProjectLinkType.Folder, $@"C:\Work\{name}"))).Value!;

    private async Task<ProjectNote> Note(string title, long? folder = null) =>
        (await _seed.CreateNoteAsync(_alpha, folder, new ProjectNoteDraft(title, "text"))).Note!;

    private async Task<long?> ContainerOf(ContentKind kind, long id) => (await _seed.GetContentStateAsync(new ContentRef(kind, id)))!.ContainerFolderId;

    private static ProjectContentItemViewModel Row(ProjectContentViewModel vm, string name) => vm.Items.Single(i => i.Name == name);

    private static List<string> Names(ProjectContentViewModel vm) => vm.Items.Select(i => i.Name).ToList();

    private static ContentDragSession Session(ProjectContentViewModel vm, string name) =>
        vm.BeginDrag(Row(vm, name)) ?? throw new InvalidOperationException("the row could not be dragged");

    private int Moves => _store.MoveCalls;

    /// <summary>A direct call of the private Move to… body, bypassing the command's CanExecute (the in-method guard).</summary>
    private static Task InvokeMoveDirectly(ProjectContentViewModel vm) =>
        (Task)typeof(ProjectContentViewModel).GetMethod("MoveAsync", BindingFlags.NonPublic | BindingFlags.Instance)!.Invoke(vm, null)!;

    /// <summary>Records, at every list / banner / container-message change, whether the slot was still held.</summary>
    private static List<string> RecordBusy(ProjectContentViewModel vm)
    {
        var log = new List<string>();
        vm.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName is nameof(ProjectContentViewModel.BannerMessage) or nameof(ProjectContentViewModel.ContainerMessage))
                log.Add($"{e.PropertyName}:{vm.IsWriteBusy}");
        };
        vm.Items.CollectionChanged += (_, _) => log.Add($"Items:{vm.IsWriteBusy}");
        return log;
    }

    /// <summary>Fires every banner timer ever scheduled (stale ones are ignored by the schedule's own checks).</summary>
    private void FireAllTimers()
    {
        for (var i = 0; i < _clock.Scheduled.Count; i++)
            _clock.Fire(i);
    }

    /// <summary>Gives the view an Undo offer by trashing <paramref name="name"/> (confirmed).</summary>
    private static async Task OfferUndo(ProjectContentViewModel vm, string name)
    {
        vm.SelectedItem = Row(vm, name);
        await vm.MoveToTrashCommand.ExecuteAsync();
        Assert.True(vm.HasUndo);
    }

    // ---- CD-1, CD-2: accepted drops -----------------------------------------------------------------------------------------------

    [Fact]
    public Task CD1_LinkOntoASiblingFolderRow_OneMoveWithTheObservedContainer_RowLeaves_SuccessAutoHides_SlotReleased() => InContext(async () =>
    {
        var f = await Folder("F");
        var l = await Link("L");
        var vm = await Opened();
        var s = Session(vm, "L");
        Assert.Equal(_alpha, s.ProjectNodeId);
        Assert.Null(s.SourceContainerId);

        Assert.True(vm.CanDrop(s, Row(vm, "F")));
        Assert.Equal(ContentDropOutcome.Moved, await vm.DropAsync(s, Row(vm, "F")));

        Assert.Equal(1, Moves);
        Assert.Equal(f.Id, await ContainerOf(ContentKind.Link, l.Id));
        Assert.Equal(["F"], Names(vm));
        Assert.Equal("Moved “L” to “F”.", vm.BannerMessage);
        Assert.True(vm.BannerAutoDismiss.IsArmed);
        _clock.Fire(_clock.Scheduled.Count - 1);
        Assert.Null(vm.BannerMessage);                                                                       // Phase 26: hidden after 5 s
        Assert.False(vm.IsWriteBusy);
    });

    [Fact]
    public Task CD2_BreadcrumbTargets_RootAndAParentFolder_MoveUp() => InContext(async () =>
    {
        var f = await Folder("F");
        var g = await Folder("G", f.Id);
        var n = await Note("N", g.Id);
        var sub = await Folder("Sub", g.Id);
        var vm = await Opened(g.Id);
        Assert.Equal(["Alpha", "F", "G"], vm.Breadcrumb.Select(c => c.Name));

        Assert.Equal(ContentDropOutcome.Moved, await vm.DropAsync(Session(vm, "N"), vm.Breadcrumb[0]));      // the Project root
        Assert.Null(await ContainerOf(ContentKind.Note, n.Id));
        Assert.Equal("Moved “N” to “Alpha”.", vm.BannerMessage);

        Assert.Equal(ContentDropOutcome.Moved, await vm.DropAsync(Session(vm, "Sub"), vm.Breadcrumb[1]));    // a parent folder
        Assert.Equal(f.Id, await ContainerOf(ContentKind.Folder, sub.Id));
        Assert.Equal("Moved “Sub” to “F”.", vm.BannerMessage);

        Assert.Empty(vm.Items);
        Assert.Equal(2, Moves);
        Assert.False(vm.IsWriteBusy);
    });

    // ---- CD-3, CD-15: targets that are never accepted -------------------------------------------------------------------------------

    [Fact]
    public Task CD3_InvalidTargets_NoStoreCall_BannerAndUndoKept_ADescendantIsRefusedByTheStore() => InContext(async () =>
    {
        var a = await Folder("A");
        var b = await Folder("B");
        await Link("L");
        await Note("N");
        await Link("T");
        var vm = await Opened();
        await OfferUndo(vm, "T");
        var undo = vm.UndoMessage;
        var s = Session(vm, "A");

        foreach (var target in new object?[] { Row(vm, "A"), Row(vm, "L"), Row(vm, "N"), vm.Breadcrumb[0], null, "text" })
        {
            Assert.False(vm.CanDrop(s, target));
            Assert.Equal(WorkspaceDropEffect.None, vm.Drop(s, target));
        }

        Assert.Equal(0, Moves);
        Assert.Equal(undo, vm.UndoMessage);
        Assert.Null(vm.BannerMessage);
        Assert.False(vm.IsWriteBusy);

        // B moved into A by the other window: the list still shows B beside A, so the drop is accepted and the store refuses the cycle.
        Assert.Equal(ContentMoveOutcome.Moved, (await _seed.MoveFolderAsync(b.Id, null, a.Id)).Outcome);
        Assert.Equal(ContentDropOutcome.Refused, await vm.DropAsync(s, Row(vm, "B")));
        Assert.Equal("A folder cannot be moved into itself or into one of its own subfolders.", vm.BannerMessage);
        Assert.Contains("A", Names(vm));
        Assert.Null(await ContainerOf(ContentKind.Folder, a.Id));
        Assert.Equal(1, Moves);
        Assert.False(vm.IsWriteBusy);
    });

    [Fact]
    public Task CD15_TargetsOfAPreviousVisit_AreRefused() => InContext(async () =>
    {
        var f = await Folder("F");
        await Folder("G", f.Id);
        await Link("L", f.Id);
        var vm = await Opened(f.Id);
        var oldRow = Row(vm, "G");
        var oldCrumb = vm.Breadcrumb[0];

        await vm.GoUpCommand.ExecuteAsync();
        await vm.NavigateAsync(f.Id);
        var s = Session(vm, "L");

        Assert.Equal(WorkspaceDropEffect.None, vm.Drop(s, oldRow));
        Assert.Equal(WorkspaceDropEffect.None, vm.Drop(s, oldCrumb));
        Assert.Equal(0, Moves);
        Assert.True(vm.CanDrop(s, Row(vm, "G")));                                                            // this visit's row is a target
        Assert.True(vm.CanDrop(s, vm.Breadcrumb[0]));
    });

    // ---- CD-4, CD-7, CD-8: store outcomes -------------------------------------------------------------------------------------------

    [Fact]
    public Task CD4_MovedMeanwhile_RefusalText_SourceReconciledOnce_NothingWritten() => InContext(async () =>
    {
        await Folder("F");
        var g = await Folder("G");
        var l = await Link("L");
        var vm = await Opened();
        Assert.Equal(ContentMoveOutcome.Moved, (await _seed.MoveLinkAsync(l.Id, null, g.Id)).Outcome);     // the other window, first

        Assert.Equal(ContentDropOutcome.Refused, await vm.DropAsync(Session(vm, "L"), Row(vm, "F")));

        Assert.Equal(ProjectContentViewModel.MovedMeanwhileText, vm.BannerMessage);
        Assert.Equal(1, _store.ContentStateCalls);
        Assert.DoesNotContain("L", Names(vm));                                                               // active elsewhere: the row leaves
        Assert.Equal(g.Id, await ContainerOf(ContentKind.Link, l.Id));
        Assert.Equal(1, Moves);
        Assert.False(vm.IsWriteBusy);
    });

    [Fact]
    public Task CD7_AlreadyThere_NoWrite_NoMessageChange() => InContext(async () =>
    {
        // A drop cannot target the item's own container (the view refuses it), so the store outcome is scripted.
        await Folder("F");
        var l = await Link("L");
        var vm = await Opened();
        _store.ScriptNextMove(ContentMoveOutcome.AlreadyThere);

        Assert.Equal(ContentDropOutcome.AlreadyThere, await vm.DropAsync(Session(vm, "L"), Row(vm, "F")));

        Assert.Null(vm.BannerMessage);
        Assert.False(vm.BannerAutoDismiss.IsArmed);
        Assert.Equal(["F", "L"], Names(vm));
        Assert.Null(await ContainerOf(ContentKind.Link, l.Id));
        Assert.Equal(1, Moves);
        Assert.False(vm.IsWriteBusy);
    });

    [Fact]
    public Task CD8_NameClash_Duplicate_TheExistingRefusalText() => InContext(async () =>
    {
        var docs = await Folder("Docs");
        var box = await Folder("Box");
        await Folder("Docs", box.Id);
        var vm = await Opened();

        Assert.Equal(ContentDropOutcome.Refused, await vm.DropAsync(Session(vm, "Docs"), Row(vm, "Box")));

        Assert.Equal("The destination already contains a folder with this name.", vm.BannerMessage);
        Assert.Null(await ContainerOf(ContentKind.Folder, docs.Id));
        Assert.Equal(["Box", "Docs"], Names(vm));
        Assert.False(vm.IsWriteBusy);
    });

    // ---- CD-5, CD-9, CD-10, CD-11: drags and drops refused before the store ---------------------------------------------------------

    [Fact]
    public Task CD5a_SlotBusyAtDragStart_NoSession() => InContext(async () =>
    {
        await Link("L");
        await Link("T");
        var vm = await Opened();
        var count = _store.Hold("countTrash");
        vm.SelectedItem = Row(vm, "T");
        var trashing = vm.MoveToTrashCommand.ExecuteAsync();
        count.WaitEntered();
        Assert.True(vm.IsWriteBusy);

        Assert.False(vm.CanStartDrag(Row(vm, "L")));
        Assert.Null(vm.BeginDrag(Row(vm, "L")));

        _dialogs.ConfirmAnswer = false;
        count.Release();
        await trashing;
        Assert.Equal(0, Moves);
    });

    [Fact]
    public Task CD5b_TrashOpen_NoSession() => InContext(async () =>
    {
        await Link("L");
        var vm = await Opened();
        var row = Row(vm, "L");
        await vm.OpenTrashCommand.ExecuteAsync();

        Assert.Null(vm.BeginDrag(row));
        Assert.Equal(0, Moves);
    });

    [Fact]
    public Task CD5c_ProjectInTheWorkspaceTrash_NoSession() => InContext(async () =>
    {
        await Link("L");
        var vm = await Opened();
        var row = Row(vm, "L");
        Assert.Equal(ProjectTrashOutcome.Trashed, (await _workspace.TrashProjectAsync(_alpha)).Outcome);
        await vm.NavigateAsync(null);                                                                        // the load reports the Trash

        Assert.False(vm.IsReady);
        Assert.Null(vm.BeginDrag(row));
        Assert.Equal(0, Moves);
    });

    [Fact]
    public Task CD9_LeavingAndReturningToTheSameFolder_IsANewVisit_TheDropIsRefused() => InContext(async () =>
    {
        var f = await Folder("F");
        await Folder("G", f.Id);
        await Link("L", f.Id);
        var vm = await Opened(f.Id);
        var s = Session(vm, "L");

        await vm.GoUpCommand.ExecuteAsync();
        await vm.NavigateAsync(f.Id);                                                                        // the same folder, a new load

        Assert.False(vm.CanDrop(s, Row(vm, "G")));
        Assert.Equal(WorkspaceDropEffect.None, vm.Drop(s, Row(vm, "G")));
        Assert.Equal(0, Moves);
        Assert.Null(vm.BannerMessage);
        Assert.False(vm.HasUndo);
        Assert.False(vm.IsWriteBusy);
    });

    [Fact]
    public Task CD10_AnotherProjectShown_TheSessionIsStale_NeitherViewMoves() => InContext(async () =>
    {
        await Folder("F");
        await Link("L");
        var beta = (await _workspace.CreateProjectAsync(null, new ProjectDraft("Beta", ProjectStatus.Active))).Value!.Id;
        await Folder("BF", project: beta);
        var (area, alpha) = await AreaOn("Alpha");
        var oldTarget = Row(alpha, "F");
        var s = Session(alpha, "L");

        var betaView = await Show(area, "Beta");
        Assert.True(alpha.IsDeactivated);

        Assert.False(betaView.CanDrop(s, Row(betaView, "BF")));
        Assert.Equal(WorkspaceDropEffect.None, betaView.Drop(s, Row(betaView, "BF")));
        Assert.Equal(WorkspaceDropEffect.None, alpha.Drop(s, oldTarget));
        Assert.Equal(0, Moves);
        Assert.Null(betaView.BannerMessage);
        Assert.False(betaView.HasUndo);
    });

    [Fact]
    public Task CD11_SlotTakenBetweenAValidDragOverAndTheDrop_None_BannerAndUndoKept() => InContext(async () =>
    {
        await Folder("F");
        await Link("L");
        await Link("T");
        await Link("T2");
        var vm = await Opened();
        await OfferUndo(vm, "T");
        var s = Session(vm, "L");
        Assert.True(vm.CanDrop(s, Row(vm, "F")));                                                            // a valid DragOver

        var count = _store.Hold("countTrash");                                                               // another content write starts
        vm.SelectedItem = Row(vm, "T2");
        var trashing = vm.MoveToTrashCommand.ExecuteAsync();
        count.WaitEntered();

        Assert.False(vm.CanDrop(s, Row(vm, "F")));
        Assert.Equal(WorkspaceDropEffect.None, vm.Drop(s, Row(vm, "F")));
        Assert.Equal(0, Moves);
        Assert.True(vm.HasUndo);
        Assert.Null(vm.BannerMessage);

        _dialogs.ConfirmAnswer = false;
        count.Release();
        await trashing;
    });

    // ---- CD-6a, CD-6b: navigation while the drop runs ---------------------------------------------------------------------------------

    [Fact]
    public Task CD6a_NavigationWhileTheStoreWriteIsHeld_TheMoveStands_TheNewVisitIsUntouched() => InContext(async () =>
    {
        var f = await Folder("F");
        var g = await Folder("G");
        await Link("GL", g.Id);
        var l = await Link("L");
        var vm = await Opened();
        var move = _store.Hold("moveLink");
        Assert.Equal(WorkspaceDropEffect.Move, vm.Drop(Session(vm, "L"), Row(vm, "F")));
        move.WaitEntered();

        await vm.NavigateAsync(g.Id);
        vm.SelectedItem = Row(vm, "GL");
        var (items, selected, banner) = (Names(vm), vm.SelectedItem, vm.BannerMessage);
        Assert.True(vm.IsWriteBusy);

        move.Release();
        Assert.Equal(ContentDropOutcome.Superseded, await vm.CurrentDrop);

        Assert.Equal(f.Id, await ContainerOf(ContentKind.Link, l.Id));
        Assert.Equal(items, Names(vm));
        Assert.Same(selected, vm.SelectedItem);
        Assert.Equal(banner, vm.BannerMessage);
        Assert.Equal(1, Moves);
        Assert.False(vm.IsWriteBusy);
    });

    [Fact]
    public Task CD6a_AnotherProjectWhileTheStoreWriteIsHeld_TheMoveStands_TheNewProjectIsUntouched() => InContext(async () =>
    {
        var f = await Folder("F");
        var l = await Link("L");
        var beta = (await _workspace.CreateProjectAsync(null, new ProjectDraft("Beta", ProjectStatus.Active))).Value!.Id;
        await Link("BL", project: beta);
        var (area, alpha) = await AreaOn("Alpha");
        var move = _store.Hold("moveLink");
        Assert.Equal(WorkspaceDropEffect.Move, alpha.Drop(Session(alpha, "L"), Row(alpha, "F")));
        move.WaitEntered();

        var betaView = await Show(area, "Beta");
        betaView.SelectedItem = Row(betaView, "BL");
        var (items, selected, banner) = (Names(betaView), betaView.SelectedItem, betaView.BannerMessage);

        move.Release();
        Assert.Equal(ContentDropOutcome.Superseded, await alpha.CurrentDrop);

        Assert.Equal(f.Id, await ContainerOf(ContentKind.Link, l.Id));
        Assert.Equal(items, Names(betaView));
        Assert.Same(selected, betaView.SelectedItem);
        Assert.Equal(banner, betaView.BannerMessage);
        Assert.Equal(1, Moves);
        Assert.False(alpha.IsWriteBusy);
    });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task CD6b_NavigationAfterTheCommit_WhileTheReReadIsHeld_ALateResultOrFailureIsDiscarded(bool readFails) => InContext(async () =>
    {
        var f = await Folder("F");
        var g = await Folder("G");
        await Link("GL", g.Id);
        var l = await Link("L");
        var vm = await Opened();
        var reread = _store.Hold(GatedProjectContentStore.List(null));
        Assert.Equal(WorkspaceDropEffect.Move, vm.Drop(Session(vm, "L"), Row(vm, "F")));
        reread.WaitEntered();
        Assert.Equal(f.Id, await ContainerOf(ContentKind.Link, l.Id));                                      // committed before the re-read

        await vm.NavigateAsync(g.Id);
        vm.SelectedItem = Row(vm, "GL");
        var (items, selected, banner) = (Names(vm), vm.SelectedItem, vm.BannerMessage);
        Assert.True(vm.IsWriteBusy);                                                                         // held until the old re-read returns

        if (readFails)
            reread.Fail(new InvalidOperationException("read failed"));
        else
            reread.Release();
        Assert.Equal(ContentDropOutcome.Superseded, await vm.CurrentDrop);

        Assert.Equal(items, Names(vm));
        Assert.Same(selected, vm.SelectedItem);
        Assert.Equal(banner, vm.BannerMessage);
        Assert.Equal(f.Id, await ContainerOf(ContentKind.Link, l.Id));
        Assert.Equal(1, Moves);
        Assert.False(vm.IsWriteBusy);
        Assert.Empty(_log.Errors);                                                                           // a discarded failure is not a list failure
    });

    // ---- CD-12, CD-16: the slot while the store call and the re-read are held -----------------------------------------------------------

    [Theory]
    [InlineData("Moved")]
    [InlineData("MovedMeanwhile")]
    [InlineData("Exception")]
    public Task CD12_WhileTheStoreCallIsHeld_NoSecondDrop_NoMoveTo_ReleasedAfterTheFollowingStep(string variant) => InContext(async () =>
    {
        var f = await Folder("F");
        var g = await Folder("G");
        var l = await Link("L");
        var vm = await Opened();
        var move = _store.Hold("moveLink");
        var s = Session(vm, "L");
        Assert.Equal(WorkspaceDropEffect.Move, vm.Drop(s, Row(vm, "F")));
        move.WaitEntered();

        // (a) a second drop is refused; no new drag starts.
        Assert.Equal(WorkspaceDropEffect.None, vm.Drop(s, Row(vm, "G")));
        Assert.Null(vm.BeginDrag(Row(vm, "G")));
        Assert.Equal(1, Moves);

        // (b) Move to… cannot execute; neither the command nor a direct call opens the dialog.
        vm.SelectedItem = Row(vm, "L");
        Assert.False(vm.MoveCommand.CanExecute(null));
        await vm.MoveCommand.ExecuteAsync();
        await InvokeMoveDirectly(vm);
        Assert.Equal(0, _moveDialogs);

        // (c) released after the call and the step that follows it.
        var expected = variant switch
        {
            "Moved" => ContentDropOutcome.Moved,
            "MovedMeanwhile" => ContentDropOutcome.Refused,
            _ => ContentDropOutcome.WriteFailed,
        };
        if (variant == "MovedMeanwhile")
            Assert.Equal(ContentMoveOutcome.Moved, (await _seed.MoveLinkAsync(l.Id, null, g.Id)).Outcome);
        if (variant == "Exception")
            move.Fail(new InvalidOperationException("write failed"));
        else
            move.Release();
        Assert.Equal(expected, await vm.CurrentDrop);

        Assert.False(vm.IsWriteBusy);
        Assert.Equal(1, Moves);
        if (variant == "Exception")
            Assert.Equal("Could not move “L”. Nothing was changed.", vm.BannerMessage);
        vm.SelectedItem = Row(vm, "F");
        Assert.True(vm.MoveCommand.CanExecute(null));
        await vm.MoveCommand.ExecuteAsync();                                                                 // with the slot free: as today
        Assert.Equal(1, _moveDialogs);
    });

    [Fact]
    public Task CD12d_ADropDuringMoveTosTargetRead_MoveToOpensNoDialog() => InContext(async () =>
    {
        await Folder("F");
        await Link("L");
        await Link("K");
        var vm = await Opened();
        vm.SelectedItem = Row(vm, "K");
        var targets = _store.Hold("moveTargets");
        var moveTo = vm.MoveCommand.ExecuteAsync();
        targets.WaitEntered();

        var move = _store.Hold("moveLink");
        Assert.Equal(WorkspaceDropEffect.Move, vm.Drop(Session(vm, "L"), Row(vm, "F")));
        move.WaitEntered();
        targets.Release();
        await moveTo;
        Assert.Equal(0, _moveDialogs);                                                                       // checked again after the target read

        move.Release();
        Assert.Equal(ContentDropOutcome.Moved, await vm.CurrentDrop);
        Assert.Equal(1, Moves);
    });

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task CD16_GateAfterCommit_SlotHeldThroughTheReRead_NoNavigation_ReleasedAfterTheResult(bool readFails) => InContext(async () =>
    {
        var f = await Folder("F");
        var l = await Link("L");
        await Link("K");
        var vm = await Opened();
        var k = Row(vm, "K");
        vm.SelectedItem = k;
        var version = vm.LoadVersion;
        var reread = _store.Hold(GatedProjectContentStore.List(null));
        var s = Session(vm, "L");
        Assert.Equal(WorkspaceDropEffect.Move, vm.Drop(s, Row(vm, "F")));
        reread.WaitEntered();

        Assert.Equal(f.Id, await ContainerOf(ContentKind.Link, l.Id));
        Assert.True(vm.IsWriteBusy);
        Assert.True(vm.IsDropRefreshRunning);
        Assert.Equal(WorkspaceDropEffect.None, vm.Drop(s, Row(vm, "F")));
        Assert.Null(vm.BeginDrag(k));
        Assert.False(vm.MoveCommand.CanExecute(null));
        await vm.MoveCommand.ExecuteAsync();
        await InvokeMoveDirectly(vm);
        Assert.Equal(0, _moveDialogs);
        Assert.Equal(1, Moves);
        Assert.Equal(version, vm.LoadVersion);                                                               // not a navigation
        Assert.Equal(["F", "K", "L"], Names(vm));                                                            // nothing cleared at its start (listing order)
        Assert.Same(k, vm.SelectedItem);
        var busy = RecordBusy(vm);

        if (readFails)
            reread.Fail(new InvalidOperationException("read failed"));
        else
            reread.Release();
        var outcome = await vm.CurrentDrop;

        if (readFails)
        {
            Assert.Equal(ContentDropOutcome.MovedListNotUpdated, outcome);
            Assert.Equal("Moved “L” to “F”. The list could not be updated.", vm.BannerMessage);
            Assert.False(vm.BannerAutoDismiss.IsArmed);
        }
        else
        {
            Assert.Equal(ContentDropOutcome.Moved, outcome);
            Assert.Equal("Moved “L” to “F”.", vm.BannerMessage);
            Assert.True(vm.BannerAutoDismiss.IsArmed);
        }

        Assert.DoesNotContain("Nothing was changed", vm.BannerMessage, StringComparison.Ordinal);
        Assert.Equal(["F", "K"], Names(vm));
        Assert.Same(k, vm.SelectedItem);                                                                     // the row instance is kept
        Assert.Equal(1, Moves);
        Assert.NotEmpty(busy);
        Assert.All(busy, entry => Assert.EndsWith(":True", entry, StringComparison.Ordinal));               // released only after the result
        Assert.False(vm.IsWriteBusy);
        Assert.True(vm.MoveCommand.CanExecute(null));
    });

    // ---- CD-13a, CD-13b: the re-read gives no listing after a committed Move ------------------------------------------------------------

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public Task CD13a_ReadFailureAfterCommit_ListAndSelectionKept_PersistentPartialBanner_OneMove(bool movedRowSelected) => InContext(async () =>
    {
        var f = await Folder("F");
        var l = await Link("L");
        await Link("K");
        var vm = await Opened();
        var k = Row(vm, "K");
        vm.SelectedItem = movedRowSelected ? Row(vm, "L") : k;
        var move = _store.HoldCommitted("moveLink");
        var reread = _store.Hold(GatedProjectContentStore.List(null));
        Assert.Equal(WorkspaceDropEffect.Move, vm.Drop(Session(vm, "L"), Row(vm, "F")));
        move.WaitEntered();
        Assert.Equal(f.Id, await ContainerOf(ContentKind.Link, l.Id));                                      // committed while held
        move.Release();
        reread.WaitEntered();
        Assert.True(vm.IsWriteBusy);
        Assert.Equal(f.Id, await ContainerOf(ContentKind.Link, l.Id));
        var busy = RecordBusy(vm);

        reread.Fail(new InvalidOperationException("read failed"));
        Assert.Equal(ContentDropOutcome.MovedListNotUpdated, await vm.CurrentDrop);

        Assert.Equal(["F", "K"], Names(vm));
        if (movedRowSelected)
            Assert.Null(vm.SelectedItem);
        else
            Assert.Same(k, vm.SelectedItem);
        Assert.Equal("Moved “L” to “F”. The list could not be updated.", vm.BannerMessage);
        FireAllTimers();
        Assert.Equal("Moved “L” to “F”. The list could not be updated.", vm.BannerMessage);                // persistent
        Assert.Equal(f.Id, await ContainerOf(ContentKind.Link, l.Id));
        Assert.Equal(1, Moves);
        Assert.Contains(busy, entry => entry.StartsWith("BannerMessage:", StringComparison.Ordinal));
        Assert.All(busy, entry => Assert.EndsWith(":True", entry, StringComparison.Ordinal));
        Assert.False(vm.IsWriteBusy);
        vm.SelectedItem = k;                                                                                 // the remaining rows stay usable
        Assert.True(vm.MoveCommand.CanExecute(null));
        Assert.Single(_log.Errors);
    });

    [Fact]
    public Task CD13c_ApplyFailureAfterASuccessfulRead_MoveKept_PersistentPartialBanner_OneMove_SlotHeldUntilHandled() => InContext(async () =>
    {
        var f = await Folder("F");
        var l = await Link("L");
        await Link("K");
        var vm = await Opened();
        var move = _store.HoldCommitted("moveLink");
        var reread = _store.Hold(GatedProjectContentStore.List(null));
        Assert.Equal(WorkspaceDropEffect.Move, vm.Drop(Session(vm, "L"), Row(vm, "F")));
        move.WaitEntered();
        Assert.Equal(f.Id, await ContainerOf(ContentKind.Link, l.Id));                                      // committed while held
        move.Release();
        reread.WaitEntered();
        Assert.True(vm.IsWriteBusy);
        Assert.Equal(f.Id, await ContainerOf(ContentKind.Link, l.Id));
        var busy = RecordBusy(vm);

        // A controlled failure in the apply step: the first list change the apply makes throws once (the read itself succeeds).
        var armed = true;
        vm.Items.CollectionChanged += (_, _) =>
        {
            if (!armed)
                return;
            armed = false;
            throw new InvalidOperationException("apply failed");
        };

        reread.Release();
        Assert.Equal(ContentDropOutcome.MovedListNotUpdated, await vm.CurrentDrop);                          // the Drop task does not fault

        Assert.False(armed);                                                                                 // the failure did happen
        Assert.Equal("Moved “L” to “F”. The list could not be updated.", vm.BannerMessage);
        Assert.DoesNotContain("Nothing was changed", vm.BannerMessage, StringComparison.Ordinal);
        Assert.False(vm.BannerAutoDismiss.IsArmed);
        FireAllTimers();                                                                                     // past the 5-second mark
        Assert.Equal("Moved “L” to “F”. The list could not be updated.", vm.BannerMessage);
        Assert.DoesNotContain("L", Names(vm));
        Assert.Equal(f.Id, await ContainerOf(ContentKind.Link, l.Id));
        Assert.Equal(1, Moves);
        Assert.Contains(busy, entry => entry.StartsWith("BannerMessage:", StringComparison.Ordinal));
        Assert.All(busy, entry => Assert.EndsWith(":True", entry, StringComparison.Ordinal));               // held while handled
        Assert.False(vm.IsWriteBusy);                                                                        // released after
        Assert.Equal(["The content list could not be updated after a committed drag-and-drop move."], _log.Errors);
    });

    public static TheoryData<ContentContainerProblem, string> UnavailableContainers => new()
    {
        { ContentContainerProblem.FolderTrashed, "This folder is in the Trash." },                           // (i)
        { ContentContainerProblem.FolderNotFound, "This folder no longer exists." },                         // (ii)
        { ContentContainerProblem.ProjectNotFound, "This project no longer exists." },                       // (ii) further variant
        { ContentContainerProblem.WrongProject, "This folder no longer exists." },                           // (ii) separate variant
        { ContentContainerProblem.ProjectTrashed, WorkspaceService.ProjectInTrash },                         // (iii)
    };

    [Theory]
    [MemberData(nameof(UnavailableContainers))]
    public Task CD13b_ContainerUnavailableAfterCommit_LoadFlowState_OldRowsBlocked_PersistentMoved_OneMove(ContentContainerProblem problem, string message) => InContext(async () =>
    {
        var p = await Folder("P");
        var f = await Folder("F", p.Id);
        var l = await Link("L", p.Id);
        await Link("K", p.Id);
        var vm = await Opened(p.Id);
        var observed = new List<(int Items, string? Container, string? Banner, bool Busy)>();
        vm.ProjectTrashedObserved = () => observed.Add((vm.Items.Count, vm.ContainerMessage, vm.BannerMessage, vm.IsWriteBusy));
        var oldK = Row(vm, "K");
        var oldF = Row(vm, "F");
        vm.SelectedItem = oldK;
        var version = vm.LoadVersion;
        var move = _store.HoldCommitted("moveLink");
        var reread = _store.Hold(GatedProjectContentStore.List(p.Id));
        var s = Session(vm, "L");
        Assert.Equal(WorkspaceDropEffect.Move, vm.Drop(s, oldF));
        move.WaitEntered();
        Assert.Equal(f.Id, await ContainerOf(ContentKind.Link, l.Id));
        move.Release();
        reread.WaitEntered();
        Assert.True(vm.IsWriteBusy);
        Assert.Equal(f.Id, await ContainerOf(ContentKind.Link, l.Id));

        _store.ScriptNextList(p.Id, ProjectContentListResult.Failed(problem));
        reread.Release();
        Assert.Equal(ContentDropOutcome.MovedContainerUnavailable, await vm.CurrentDrop);

        // The load flow's state, in place.
        Assert.Empty(vm.Items);
        Assert.Null(vm.SelectedItem);
        Assert.False(vm.IsReady);
        Assert.Equal(message, vm.ContainerMessage);
        Assert.Equal(version, vm.LoadVersion);
        Assert.Equal(p.Id, vm.CurrentFolderId);
        Assert.Equal("Moved “L” to “F”.", vm.BannerMessage);
        Assert.False(vm.BannerAutoDismiss.IsArmed);                                                          // persistent
        FireAllTimers();
        Assert.Equal("Moved “L” to “F”.", vm.BannerMessage);

        // Old rows start no drag and no write.
        Assert.False(vm.CanStartDrag(oldK));
        Assert.Null(vm.BeginDrag(oldK));
        Assert.Equal(WorkspaceDropEffect.None, vm.Drop(s, oldF));
        vm.SelectedItem = oldK;
        Assert.False(vm.MoveCommand.CanExecute(null));
        Assert.False(vm.MoveToTrashCommand.CanExecute(null));
        Assert.False(vm.CopyToProjectCommand.CanExecute(null));
        Assert.False(vm.MoveToProjectCommand.CanExecute(null));
        await vm.MoveCommand.ExecuteAsync();
        await InvokeMoveDirectly(vm);
        await vm.MoveToTrashCommand.ExecuteAsync();
        Assert.Equal(0, _moveDialogs);
        Assert.Equal(0, _store.TrashCalls);
        vm.SelectedItem = null;

        Assert.Equal(f.Id, await ContainerOf(ContentKind.Link, l.Id));
        Assert.Equal(1, Moves);
        Assert.False(vm.IsWriteBusy);
        if (problem == ContentContainerProblem.ProjectTrashed)
        {
            var call = Assert.Single(observed);                                                              // once, last, after the state
            Assert.Equal(0, call.Items);
            Assert.Equal(message, call.Container);
            Assert.Equal("Moved “L” to “F”.", call.Banner);
            Assert.True(call.Busy);
        }
        else
        {
            Assert.Empty(observed);
        }
    });

    [Fact]
    public Task CD13b_iii_ProjectTrashedAfterCommit_TheWorkspaceReconciles_TheOldDropWritesNothingIntoTheNewView() => InContext(async () =>
    {
        var p = await Folder("P");
        var f = await Folder("F", p.Id);
        var l = await Link("L", p.Id);
        var (area, view) = await AreaOn("Alpha");
        await view.NavigateAsync(p.Id);
        var move = _store.HoldCommitted("moveLink");
        var reread = _store.Hold(GatedProjectContentStore.List(p.Id));
        Assert.Equal(WorkspaceDropEffect.Move, view.Drop(Session(view, "L"), Row(view, "F")));
        move.WaitEntered();
        Assert.Equal(f.Id, await ContainerOf(ContentKind.Link, l.Id));
        move.Release();
        reread.WaitEntered();
        Assert.Equal(ProjectTrashOutcome.Trashed, (await _workspace.TrashProjectAsync(_alpha)).Outcome);  // the other window
        _store.ScriptNextList(p.Id, ProjectContentListResult.Failed(ContentContainerProblem.ProjectTrashed));

        reread.Release();
        Assert.Equal(ContentDropOutcome.MovedContainerUnavailable, await view.CurrentDrop);
        await area.CurrentReconciliation;

        Assert.True(view.IsDeactivated);                                                                     // the area reconciled the Project
        Assert.NotSame(view, area.SelectedContent);
        if (area.SelectedContent is { } shown)
        {
            Assert.NotEqual("Moved “L” to “F”.", shown.BannerMessage);
            Assert.Null(shown.SelectedItem);
        }

        Assert.Equal(f.Id, await ContainerOf(ContentKind.Link, l.Id));
        Assert.Equal(1, Moves);
        Assert.False(view.IsWriteBusy);
    });

    // ---- CD-14: typed refusal, then the reconcile fails ----------------------------------------------------------------------------------

    [Fact]
    public Task CD14_TypedRefusal_ReconcileFails_RefusalTextStays_LoggedWithoutNames_SlotReleasedAfterTheReconcile() => InContext(async () =>
    {
        await Folder("F");
        var g = await Folder("G");
        var l = await Link("Secret plan");
        var vm = await Opened();
        Assert.Equal(ContentMoveOutcome.Moved, (await _seed.MoveLinkAsync(l.Id, null, g.Id)).Outcome);
        var state = _store.Hold("contentState");
        Assert.Equal(WorkspaceDropEffect.Move, vm.Drop(Session(vm, "Secret plan"), Row(vm, "F")));
        state.WaitEntered();

        Assert.True(vm.IsWriteBusy);                                                                         // held through the reconcile
        Assert.Equal(ProjectContentViewModel.MovedMeanwhileText, vm.BannerMessage);
        state.Fail(new InvalidOperationException("read failed"));
        Assert.Equal(ContentDropOutcome.Refused, await vm.CurrentDrop);

        Assert.Equal(ProjectContentViewModel.MovedMeanwhileText, vm.BannerMessage);
        Assert.Contains("Secret plan", Names(vm));                                                           // unchanged: the reconcile failed
        Assert.Single(_log.Errors);
        Assert.DoesNotContain(_log.Errors, e => e.Contains("Secret", StringComparison.Ordinal));
        Assert.False(vm.IsWriteBusy);
        Assert.Equal(1, Moves);
    });

    /// <summary>Collects error messages (the operation only; the tests check that no item name is logged).</summary>
    private sealed class NameFreeLog : IAppLog
    {
        public List<string> Errors { get; } = [];

        public void Info(string message)
        {
        }

        public void Warn(string message)
        {
        }

        public void Error(string message, Exception? exception = null) => Errors.Add(message);
    }
}
