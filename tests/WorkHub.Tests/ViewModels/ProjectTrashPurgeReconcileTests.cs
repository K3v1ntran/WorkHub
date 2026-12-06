using WorkHub.Core.Diagnostics;
using WorkHub.Core.Workspace;
using WorkHub.Presentation.ViewModels;
using WorkHub.Tests.TestSupport;
using WorkHub.Infrastructure.Persistence;

namespace WorkHub.Tests.ViewModels;

/// <summary>
/// Phase 30 follow-up (Phase 14 GUI case d): a permanent deletion refused because the Project went to the Trash in another
/// window. The Workspace area still reconciles the Project and closes its content view (the Trash panel with its notice goes with
/// it); the refusal ("This project is in the Trash. Nothing was deleted.") must stay visible afterwards, as the Workspace banner.
/// Real SQLite through <see cref="PurgeWorld"/>; a second <see cref="WorkspaceService"/> on the same database plays the other window.
/// </summary>
public sealed class ProjectTrashPurgeReconcileTests : IDisposable
{
    private const string Refused = "This project is in the Trash. Nothing was deleted.";
    private static readonly TimeSpan BodyTimeout = TimeSpan.FromSeconds(60);
    private static readonly TimeSpan TeardownBound = TimeSpan.FromSeconds(30);

    private readonly PurgeWorld _w = new();
    private readonly FakeDialogs _dialogs = new();
    private readonly SingleThreadContext _context = new();
    private readonly List<WorkspaceAreaViewModel> _areas = [];
    private readonly List<ProjectContentViewModel> _views = [];
    private readonly WorkspaceService _otherWindow;

    public ProjectTrashPurgeReconcileTests() =>
        _otherWindow = new WorkspaceService(new SqliteWorkspaceStore(new SqliteConnectionFactory(_w.Root.Paths.DatabaseFile)));

    public void Dispose() =>
        ContextTeardown.Run(_context, () => { },
            [.. _areas.Select((area, i) => (ContextTeardown.TrackedSet)(() => TrackedArea(area, $"area{i}."))),
             .. _views.Select((view, i) => (ContextTeardown.TrackedSet)(() => TrackedView(view, $"view{i}.")))],
            _w.Dispose, _w.Root.Paths.Root, TeardownBound);

    private Task InContext(Func<Task> body) => _context.RunAsync(body, BodyTimeout);

    private static IReadOnlyList<(string Name, Task Task)> TrackedArea(WorkspaceAreaViewModel area, string prefix) =>
    [
        (prefix + "CurrentDetailsLoad", area.CurrentDetailsLoad), (prefix + "CurrentReconciliation", area.CurrentReconciliation),
        (prefix + "CurrentLifecycleOperation", area.CurrentLifecycleOperation),
    ];

    private static IReadOnlyList<(string Name, Task Task)> TrackedView(ProjectContentViewModel view, string prefix) =>
    [
        (prefix + "CurrentLoad", view.CurrentLoad), (prefix + "CurrentReconciliation", view.CurrentReconciliation),
        (prefix + "Trash.CurrentLoad", view.Trash.CurrentLoad), (prefix + "Trash.CurrentPurge", view.Trash.CurrentPurge),
        (prefix + "Trash.CurrentCountReconciliation", view.Trash.CurrentCountReconciliation),
    ];

    /// <summary>The Workspace area with Project P (inside Workspace Folder WF) selected and its Trash open, root link L1 selected.</summary>
    private async Task<(WorkspaceAreaViewModel Area, ProjectContentViewModel View, ProjectTrashViewModel Trash)> TrashOfP(WorkspaceService? workspace = null, Func<Task>? beforeArea = null)
    {
        await _w.BuildAsync();
        if (beforeArea is not null)
            await beforeArea();
        var area = new WorkspaceAreaViewModel(workspace ?? _w.Workspace, _dialogs, NullAppLog.Instance, _w.Content, new ScriptedLinkChecker());
        _areas.Add(area);
        area.IsTabSelected = true;
        await area.RootLoad;
        var wf = area.Roots.Single(n => !n.IsPlaceholder && n.Name == "WF");
        wf.IsExpanded = true;
        Assert.True(await area.EnsureChildrenLoadedAsync(wf));
        area.SelectedNode = wf.Children.Single(n => !n.IsPlaceholder && n.Name == "Project P");
        await area.CurrentDetailsLoad;
        var view = area.SelectedContent!;
        _views.Add(view);
        await view.CurrentLoad;
        await view.OpenTrashCommand.ExecuteAsync();
        await view.Trash.CurrentLoad;
        view.Trash.UpdateSelection([view.Trash.Entries.Single(e => e.Id == _w.E_L1)]);
        return (area, view, view.Trash);
    }

    private async Task OtherWindowTrashes(string what)
    {
        if (what == "project")
        {
            await _otherWindow.TrashProjectAsync(_w.P);
            return;
        }

        var preview = await _otherWindow.PrepareFolderLifecycleAsync(_w.WF, FolderLifecycleKind.Trash);
        Assert.Equal(FolderLifecycleOutcome.Committed, (await _otherWindow.MarkFolderAsync(_w.WF, FolderLifecycleKind.Trash, preview.Confirmation!.Token)).Outcome);
    }

    [Theory]
    [InlineData("ancestor")]
    [InlineData("project")]
    public Task D_TrashedElsewhereWhileTheConfirmationIsOpen_TheRefusalStaysVisible_AfterTheReconcileClosesTheView(string what) => InContext(async () =>
    {
        var (area, view, trash) = await TrashOfP();
        Dictionary<string, List<string>>? atConfirm = null;
        _dialogs.OnPurgeConfirmation = _ =>
        {
            _dialogs.WaitModal(OtherWindowTrashes(what), TimeSpan.FromSeconds(10)); // window B, while A's confirmation is open
            atConfirm = _w.Dump();
            return true; // A clicks Delete permanently
        };

        await trash.DeletePermanentlyCommand.ExecuteAsync();
        await trash.CurrentPurge;
        await area.CurrentReconciliation;

        Assert.Single(_dialogs.PurgeConfirmations);
        Assert.True(view.IsDeactivated); // the reconcile still closes the content view ...
        Assert.Null(area.SelectedContent);
        Assert.DoesNotContain(area.Roots.SelectMany(n => n.Children.Prepend(n)), n => !n.IsPlaceholder && n.Id == _w.P); // ... and removes the Project
        Assert.Equal(Refused, area.BannerMessage); // the result outlives the view
        Assert.Empty(_w.PreDeleteFiles()); // refused before any backup
        var after = _w.Dump();
        Assert.All(atConfirm!.Keys, table => Assert.Equal(atConfirm[table], after[table])); // nothing written by Confirm

        await area.CurrentReconciliation; // settled: nothing replaces the banner later
        Assert.Equal(Refused, area.BannerMessage);
    });

    [Fact]
    public Task D_TrashedElsewhereBeforeDeleteIsClicked_ThePreviewRefusal_StaysVisible_AfterTheReconcileClosesTheView() => InContext(async () =>
    {
        var (area, view, trash) = await TrashOfP();
        await OtherWindowTrashes("ancestor");
        var before = _w.Dump();

        await trash.DeletePermanentlyCommand.ExecuteAsync();
        await trash.CurrentPurge;
        await area.CurrentReconciliation;

        Assert.Empty(_dialogs.PurgeConfirmations); // no confirmation for a refused preview
        Assert.True(view.IsDeactivated);
        Assert.Equal(Refused, area.BannerMessage);
        Assert.Empty(_w.PreDeleteFiles());
        var after = _w.Dump();
        Assert.All(before.Keys, table => Assert.Equal(before[table], after[table]));
    });

    /// <summary>
    /// Phase 30 (Codex review of 98ecde6): the reconcile read after the refusal is held by a gate. Meanwhile the user selects another
    /// Project, archives it (a banner with Undo) and selects a third Project. When the read is released the trashed Project still
    /// leaves the tree, but neither the old purge result nor the generic Trash banner replaces the newer banner, its Undo or the
    /// selection.
    /// </summary>
    [Theory]
    [InlineData("preview")]
    [InlineData("confirm")]
    public Task D_TheViewIsReplacedWhileTheReconcileReadIsHeld_TheNewerBannerUndoAndSelectionStay(string when)
    {
        var store = new GatedWorkspaceStore(new SqliteWorkspaceStore(_w.Connections));
        return InContext(async () =>
        {
            try
            {
                var (area, view, trash) = await TrashOfP(new WorkspaceService(store));
                Dictionary<string, List<string>>? afterB = null;
                if (when == "preview")
                {
                    await OtherWindowTrashes("ancestor");
                    afterB = _w.Dump();
                }
                else
                {
                    _dialogs.OnPurgeConfirmation = _ =>
                    {
                        _dialogs.WaitModal(OtherWindowTrashes("ancestor"), TimeSpan.FromSeconds(10)); // window B, while A's confirmation is open
                        afterB = _w.Dump();
                        return true;
                    };
                }

                var read = store.Hold("nodeState"); // the reconcile's read of Project P
                await trash.DeletePermanentlyCommand.ExecuteAsync();
                await trash.CurrentPurge;
                read.WaitEntered();
                var reconcile = area.CurrentReconciliation;
                Assert.False(reconcile.IsCompleted);
                Assert.Equal(Refused, trash.Notice); // the view still shows the refusal while the read is held

                // The user moves on while the read is in flight: Project Q is archived (a banner with Undo), then Project R is selected.
                area.SelectedNode = area.Roots.Single(n => !n.IsPlaceholder && n.Name == "Project Q");
                await area.CurrentDetailsLoad;
                Assert.True(view.IsDeactivated); // the view that produced the result is gone before the read returns
                await area.ArchiveProjectCommand.ExecuteAsync();
                Assert.True(area.IsUndoAvailable);
                var newer = area.BannerMessage;
                Assert.Equal("Archived “Project Q”.", newer);
                var wg = area.Roots.Single(n => !n.IsPlaceholder && n.Name == "WG");
                wg.IsExpanded = true;
                Assert.True(await area.EnsureChildrenLoadedAsync(wg));
                var r = wg.Children.Single(n => !n.IsPlaceholder && n.Name == "Project R");
                area.SelectedNode = r;
                await area.CurrentDetailsLoad;
                var rView = area.SelectedContent!;
                _views.Add(rView);

                read.Release();
                await reconcile;
                await area.CurrentReconciliation;
                await area.CurrentConfirmation;

                Assert.Same(r, area.SelectedNode); // the selection stays
                Assert.Same(rView, area.SelectedContent);
                Assert.False(rView.IsDeactivated);
                Assert.Equal(newer, area.BannerMessage); // neither the purge result nor "This item's folder is in the Trash."
                Assert.True(area.IsUndoAvailable); // the Undo of the newer banner stays
                Assert.DoesNotContain(area.Roots, n => !n.IsPlaceholder && n.Name == "WF"); // the read is still applied to the tree
                Assert.Empty(_w.PreDeleteFiles()); // refused before any backup
                var after = _w.Dump();
                foreach (var table in new[] { "ProjectFolders", "ProjectLinks", "ProjectNotes", "ProjectTrashEntries" })
                    Assert.Equal(afterB![table], after[table]); // no content deleted since window B's change (only Q's archive was written)
            }
            finally
            {
                store.ReleaseAll();
            }
        });
    }

    /// <summary>
    /// Phase 30 (review of 732eb67): the reconcile's own read is held back for a rule C confirmation, and the confirmation read is
    /// held by a gate. Window 2 moved Project P into the top-level folder WH and moved WH to the Trash; the purge is refused at
    /// preview. While the reconcile read (snapshot: P not live under WH) is held, expanding WH in this window removes WH by a
    /// read-derived update. That stamps a node of P's chain, so the reconcile's result is not applied and exactly one confirmation
    /// read is requested.
    /// </summary>
    private async Task<(WorkspaceAreaViewModel Area, ProjectContentViewModel View, ProjectTrashViewModel Trash, StoreGate Confirm, Dictionary<string, List<string>> AfterB)>
        RefusedPurgeWaitingForConfirmation(GatedWorkspaceStore store)
    {
        long wh = 0;
        var (area, view, trash) = await TrashOfP(new WorkspaceService(store), async () => wh = (await _w.Workspace.CreateFolderAsync(null, "WH")).Value!.Id);
        Assert.True((await _otherWindow.MoveAsync(_w.P, wh)).Value); // window 2
        var preview = await _otherWindow.PrepareFolderLifecycleAsync(wh, FolderLifecycleKind.Trash);
        Assert.Equal(FolderLifecycleOutcome.Committed, (await _otherWindow.MarkFolderAsync(wh, FolderLifecycleKind.Trash, preview.Confirmation!.Token)).Outcome);
        var afterB = _w.Dump();

        var first = store.Hold("nodeState"); // the reconcile's own read of P
        await trash.DeletePermanentlyCommand.ExecuteAsync();
        await trash.CurrentPurge;
        first.WaitEntered();
        Assert.Equal(Refused, trash.Notice); // refused at preview, shown in the view while the read is held
        var whNode = area.Roots.Single(n => !n.IsPlaceholder && n.Id == wh);
        await area.EnsureChildrenLoadedAsync(whNode); // a read-derived update of P's chain after the reconcile read started
        Assert.DoesNotContain(area.Roots, n => !n.IsPlaceholder && n.Id == wh);

        var confirm = store.Hold("nodeState"); // the confirmation read
        first.Release();
        confirm.WaitEntered();
        Assert.Equal(1, area.ConfirmationsStarted); // the first read was held back (rule C) ...
        Assert.False(view.IsDeactivated); // ... and applied nothing: the view and P's row are still shown
        Assert.Same(view, area.SelectedContent);
        Assert.Contains(area.Roots.Single(n => !n.IsPlaceholder && n.Name == "WF").Children, n => !n.IsPlaceholder && n.Id == _w.P);
        return (area, view, trash, confirm, afterB);
    }

    private void AssertNothingDeletedSince(Dictionary<string, List<string>> afterB)
    {
        Assert.Empty(_w.PreDeleteFiles()); // refused before any backup
        var after = _w.Dump();
        foreach (var table in new[] { "ProjectFolders", "ProjectLinks", "ProjectNotes", "ProjectTrashEntries" })
            Assert.Equal(afterB[table], after[table]); // content unchanged since window 2's change
    }

    [Fact]
    public Task D_TheConfirmationReadAppliesTheReconcile_WhileThePurgeViewIsShown_ItClosesThatView_AndShowsTheRefusal()
    {
        var store = new GatedWorkspaceStore(new SqliteWorkspaceStore(_w.Connections));
        return InContext(async () =>
        {
            try
            {
                var (area, view, _, confirm, afterB) = await RefusedPurgeWaitingForConfirmation(store);

                confirm.Release(); // the user is still on Project P
                await area.CurrentReconciliation;
                await area.CurrentConfirmation;

                Assert.Equal(2, store.Calls("nodeState")); // the reconcile's read + one confirmation
                Assert.True(view.IsDeactivated); // the confirmation closed the purge view ...
                Assert.Null(area.SelectedContent);
                Assert.DoesNotContain(area.Roots.SelectMany(n => n.Children.Prepend(n)), n => !n.IsPlaceholder && n.Id == _w.P); // ... and removed P
                Assert.Equal(Refused, area.BannerMessage); // the whole purge result, not "This item's folder is in the Trash."
                AssertNothingDeletedSince(afterB);
            }
            finally
            {
                store.ReleaseAll();
            }
        });
    }

    [Fact]
    public Task D_TheConfirmationReadAppliesTheReconcile_AfterTheUserMovedOn_TheNewerBannerUndoAndSelectionStay()
    {
        var store = new GatedWorkspaceStore(new SqliteWorkspaceStore(_w.Connections));
        return InContext(async () =>
        {
            try
            {
                var (area, view, _, confirm, afterB) = await RefusedPurgeWaitingForConfirmation(store);

                // While the confirmation read is held: Project Q is archived (a banner with Undo), then Project R is selected.
                area.SelectedNode = area.Roots.Single(n => !n.IsPlaceholder && n.Name == "Project Q");
                await area.CurrentDetailsLoad;
                Assert.True(view.IsDeactivated);
                await area.ArchiveProjectCommand.ExecuteAsync();
                Assert.True(area.IsUndoAvailable);
                var newer = area.BannerMessage;
                Assert.Equal("Archived “Project Q”.", newer);
                var wg = area.Roots.Single(n => !n.IsPlaceholder && n.Name == "WG");
                wg.IsExpanded = true;
                Assert.True(await area.EnsureChildrenLoadedAsync(wg));
                var r = wg.Children.Single(n => !n.IsPlaceholder && n.Name == "Project R");
                area.SelectedNode = r;
                await area.CurrentDetailsLoad;
                var rView = area.SelectedContent!;
                _views.Add(rView);

                confirm.Release();
                await area.CurrentReconciliation;
                await area.CurrentConfirmation;

                Assert.Equal(2, store.Calls("nodeState"));
                var wf = area.Roots.Single(n => !n.IsPlaceholder && n.Name == "WF");
                Assert.DoesNotContain(wf.Children, n => !n.IsPlaceholder && n.Id == _w.P); // the tree is still reconciled: P's stale row leaves
                Assert.Contains(wg.Children, n => ReferenceEquals(n, r)); // nothing outside P's chain is touched
                Assert.Same(r, area.SelectedNode); // the selection stays
                Assert.Same(rView, area.SelectedContent);
                Assert.False(rView.IsDeactivated);
                Assert.Equal(newer, area.BannerMessage); // neither the purge result nor the generic Trash banner
                Assert.True(area.IsUndoAvailable); // the newer banner's Undo stays
                AssertNothingDeletedSince(afterB);
            }
            finally
            {
                store.ReleaseAll();
            }
        });
    }

    [Fact]
    public Task D_AReconcileOfAnotherCause_KeepsItsOwnBanner() => InContext(async () =>
    {
        var (area, view, _) = await TrashOfP();
        await OtherWindowTrashes("ancestor");

        view.ObserveProjectTrashed(); // a path that hands over no outcome (for example a refreshed listing)
        await area.CurrentReconciliation;

        Assert.True(view.IsDeactivated);
        Assert.Equal("This item's folder is in the Trash.", area.BannerMessage); // unchanged behaviour
    });
}
