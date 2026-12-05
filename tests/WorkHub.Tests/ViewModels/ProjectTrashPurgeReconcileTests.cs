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
    private async Task<(WorkspaceAreaViewModel Area, ProjectContentViewModel View, ProjectTrashViewModel Trash)> TrashOfP()
    {
        await _w.BuildAsync();
        var area = new WorkspaceAreaViewModel(_w.Workspace, _dialogs, NullAppLog.Instance, _w.Content, new ScriptedLinkChecker());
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
