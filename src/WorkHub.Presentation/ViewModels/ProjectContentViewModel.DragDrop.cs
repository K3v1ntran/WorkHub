using WorkHub.Core.Workspace.Content;

namespace WorkHub.Presentation.ViewModels;

/// <summary>
/// Phase 29 (proposal Revision 2 + R2a + R2b §5.3): one content drag, bound to the visit it started in. It holds data only (the view
/// instance, the Project, the dragged item's typed identity, the container it was listed in, the load version and a session number),
/// never a WPF container — the list recycles them.
/// </summary>
public sealed class ContentDragSession
{
    internal ContentDragSession(ProjectContentViewModel view, ProjectContentItemViewModel row, long? sourceContainerId, int loadVersion, int sessionId)
    {
        View = view;
        ProjectNodeId = view.ProjectNodeId;
        Kind = row.Kind;
        ItemId = row.Id;
        Item = row.Ref;
        Name = row.Name;
        SourceContainerId = sourceContainerId;
        LoadVersion = loadVersion;
        SessionId = sessionId;
    }

    /// <summary>The content view the drag started in (reference identity; a new instance is created per selected Project).</summary>
    public ProjectContentViewModel View { get; }

    public long ProjectNodeId { get; }

    public ProjectContentItemKind Kind { get; }

    public long ItemId { get; }

    internal ContentRef Item { get; }

    internal string Name { get; }

    /// <summary>The container the row was listed in (null = Project root): sent to the store as the expected container.</summary>
    public long? SourceContainerId { get; }

    /// <summary>The load version of the visit the drag started in.</summary>
    public int LoadVersion { get; }

    public int SessionId { get; }
}

/// <summary>Phase 29 drop result (tests and diagnostics).</summary>
public enum ContentDropOutcome
{
    /// <summary>Refused before the store (stale session or visit, invalid target, slot busy): nothing written, banner and Undo unchanged.</summary>
    Rejected,

    /// <summary>The store call threw: not committed; "Could not move … Nothing was changed."</summary>
    WriteFailed,

    /// <summary>The store refused with a typed reason; its text is the banner and the source row is reconciled.</summary>
    Refused,

    /// <summary>Already in the destination: nothing written, no banner change.</summary>
    AlreadyThere,

    /// <summary>Moved and the list was updated in place from a fresh read; the result banner auto-hides (Phase 26).</summary>
    Moved,

    /// <summary>
    /// R2b ReadFailed: moved (committed) but the re-read threw, or its listing could not be applied; persistent "… The list could not be
    /// updated."
    /// </summary>
    MovedListNotUpdated,

    /// <summary>R2b ContainerUnavailable: moved (committed) but the shown container can no longer be listed; persistent "Moved …".</summary>
    MovedContainerUnavailable,

    /// <summary>The store answered (or the re-read returned) after the source visit ended: nothing in any view was touched.</summary>
    Superseded,
}

/// <summary>
/// Phase 29 (proposal Revision 2 + R2a + R2b, P29-Q1–Q8 approved as recommended): drag and drop of a Folder, Link or Note row onto a
/// Folder row of the same list or onto an ancestor breadcrumb segment (the Project root included) moves it within the Project. The drop
/// is the existing Move without the dialog (<see cref="ProjectContentService.MoveFolderAsync"/> / Link / Note with the observed source
/// container); the store decides. No confirmation, no Undo, no hover-open; only the full success banner auto-hides.
/// <list type="bullet">
/// <item>§5.3: the session is re-validated at DragOver and at Drop against the view as it is now; the target is resolved from the data
/// under the pointer (a row or crumb of the CURRENT list).</item>
/// <item>§5.4 + R2a: the slot is taken synchronously in <see cref="Drop"/> before the first await and held through the store call AND
/// the re-read or reconcile after it; one finally releases it.</item>
/// <item>§5.5 + R2a/R2b: after <c>Moved</c> the current container is re-read in the same visit (no navigation, no load-version change,
/// the visit's cancellation token); a late result or failure for a visit that ended is discarded.</item>
/// </list>
/// </summary>
public sealed partial class ProjectContentViewModel
{
    private int _dragSessionCounter;
    private ContentDragSession? _dragSession;

    /// <summary>The most recent accepted drop; lets tests await it.</summary>
    internal Task<ContentDropOutcome> CurrentDrop { get; private set; } = Task.FromResult(ContentDropOutcome.Rejected);

    /// <summary>Tests: the load version of the visit shown now (the re-read after a drop never changes it).</summary>
    internal int LoadVersion => _loadVersion;

    /// <summary>Tests: the most recent in-visit re-read is running (between its store call and its outcome).</summary>
    internal bool IsDropRefreshRunning { get; private set; }

    /// <summary>§5.2 step 6 / §5.3: a row of the current listing, while the view is ready, active, the Trash closed and the slot free.</summary>
    public bool CanStartDrag(ProjectContentItemViewModel? row) =>
        row is not null && !_isDeactivated && !Trash.IsOpen && IsReady && !IsWriteBusy && ContainsRow(row);

    /// <summary>Starts a drag session of <paramref name="row"/>; null when it cannot be dragged now. A new session retires the previous one.</summary>
    public ContentDragSession? BeginDrag(ProjectContentItemViewModel? row)
    {
        if (!CanStartDrag(row))
            return null;
        return _dragSession = new ContentDragSession(this, row!, CurrentFolderId, _loadVersion, ++_dragSessionCounter);
    }

    /// <summary>Ends the session (drop done, drag cancelled or left the window); any later use of it is stale.</summary>
    public void EndDrag(ContentDragSession? session)
    {
        if (session is not null && ReferenceEquals(session, _dragSession))
            _dragSession = null;
    }

    /// <summary>
    /// DragOver: the pointer shows Move only when <paramref name="target"/> (the data under the pointer: a
    /// <see cref="ProjectContentItemViewModel"/> or a <see cref="ContentCrumbViewModel"/>) is a valid target now and the slot is free.
    /// </summary>
    public bool CanDrop(ContentDragSession? session, object? target) => !IsWriteBusy && TryResolveDrop(session, target, out _, out _);

    /// <summary>
    /// §5.4: the drop as the window performs it. Synchronously, on the UI thread, in ONE step: re-validate (§5.3) and check the slot; only
    /// when all hold take the slot (<see cref="BeginWrite"/>, which also withdraws the current Undo) and start the write, whose first await
    /// comes after. Returns <see cref="WorkspaceDropEffect.Move"/> exactly when the drop was accepted and the slot taken; a refused drop
    /// returns <see cref="WorkspaceDropEffect.None"/> and changes nothing (no store call, banner and Undo unchanged).
    /// </summary>
    public WorkspaceDropEffect Drop(ContentDragSession? session, object? target)
    {
        if (IsWriteBusy || !TryResolveDrop(session, target, out var targetFolderId, out var targetName))
            return WorkspaceDropEffect.None;
        BeginWrite(); // the slot, before the first await (this method never suspends)
        CurrentDrop = DropCoreAsync(session!, targetFolderId, targetName, CaptureToken());
        return WorkspaceDropEffect.Move;
    }

    /// <summary>Tests: <see cref="Drop"/> and the drop's outcome (<see cref="ContentDropOutcome.Rejected"/> when not accepted).</summary>
    internal Task<ContentDropOutcome> DropAsync(ContentDragSession? session, object? target) =>
        Drop(session, target) == WorkspaceDropEffect.Move ? CurrentDrop : Task.FromResult(ContentDropOutcome.Rejected);

    /// <summary>
    /// §5.3 re-validation against the view as it is now: the session is the current one of THIS view; the view is in the same visit (active,
    /// Trash closed, ready, same load version and container); the dragged item is still a row of the current list; the target is a Folder row
    /// of the current list other than the item, or an ancestor crumb of the current breadcrumb (not the current container's own crumb).
    /// </summary>
    private bool TryResolveDrop(ContentDragSession? session, object? target, out long? targetFolderId, out string targetName)
    {
        targetFolderId = null;
        targetName = string.Empty;
        if (session is null || !ReferenceEquals(session, _dragSession) || session.SessionId != _dragSession.SessionId)
            return false;
        if (!ReferenceEquals(session.View, this) || session.ProjectNodeId != ProjectNodeId)
            return false;
        if (_isDeactivated || Trash.IsOpen || !IsReady || session.LoadVersion != _loadVersion || session.SourceContainerId != CurrentFolderId)
            return false;
        if (!Items.Any(i => i.Ref == session.Item))
            return false; // the dragged item is no longer listed here

        switch (target)
        {
            case ProjectContentItemViewModel { IsFolder: true } row when ContainsRow(row) && row.Ref != session.Item:
                targetFolderId = row.Id;
                targetName = row.Name;
                return true;
            case ContentCrumbViewModel crumb:
                var index = IndexOfCrumb(crumb);
                if (index < 0 || index >= Breadcrumb.Count - 1)
                    return false; // not a crumb of this visit, or the current container's own crumb
                targetFolderId = crumb.FolderId;
                targetName = crumb.Name;
                return true;
            default:
                return false;
        }
    }

    private bool ContainsRow(ProjectContentItemViewModel row) => Items.Any(i => ReferenceEquals(i, row));

    private int IndexOfCrumb(ContentCrumbViewModel crumb)
    {
        for (var i = 0; i < Breadcrumb.Count; i++)
        {
            if (ReferenceEquals(Breadcrumb[i], crumb))
                return i;
        }

        return -1;
    }

    /// <summary>
    /// §5.5: one store call with expected = the observed source container; its result is final. Then, only while the source visit is
    /// still current: the in-visit re-read after <c>Moved</c> (R2a/R2b) or the source reconcile after a typed refusal. The slot is held
    /// throughout and released in the single finally, after that step's outcome has been applied or discarded.
    /// </summary>
    private async Task<ContentDropOutcome> DropCoreAsync(ContentDragSession session, long? targetFolderId, string targetName, ContentViewToken token)
    {
        var name = session.Name;
        try
        {
            ContentMoveResult result;
            try
            {
                result = session.Kind switch
                {
                    ProjectContentItemKind.Folder => await _content.MoveFolderAsync(session.ItemId, session.SourceContainerId, targetFolderId),
                    ProjectContentItemKind.Link => await _content.MoveLinkAsync(session.ItemId, session.SourceContainerId, targetFolderId),
                    _ => await _content.MoveNoteAsync(session.ItemId, session.SourceContainerId, targetFolderId),
                };
            }
            catch (Exception ex)
            {
                _log.Error("A drag-and-drop content move failed before it was committed.", ex); // no names
                if (!IsEligible(token))
                    return ContentDropOutcome.Superseded;
                BannerMessage = CouldNotMoveText(name);
                return ContentDropOutcome.WriteFailed;
            }

            if (!IsEligible(token))
                return ContentDropOutcome.Superseded; // a committed Move stands; the new visit is untouched

            switch (result.Outcome)
            {
                case ContentMoveOutcome.AlreadyThere:
                    return ContentDropOutcome.AlreadyThere; // nothing written, no banner change
                case ContentMoveOutcome.Moved:
                    return await RefreshAfterDropAsync(session, token, MovedText(name, targetName));
                default:
                    var refusal = RefusalText(result);
                    BannerMessage = refusal;
                    try
                    {
                        await ReconcileSourceAsync(session.Item, token); // logs its own read failure; the refusal text stays
                    }
                    catch (Exception ex)
                    {
                        _log.Error("The item could not be reconciled after a refused drag-and-drop move.", ex); // no names
                        if (IsEligible(token))
                            BannerMessage = refusal;
                    }

                    return ContentDropOutcome.Refused;
            }
        }
        finally
        {
            EndWrite(); // every branch, after the re-read or the reconcile has ended (R2a)
        }
    }

    /// <summary>
    /// R2a/R2b §5.5 step 3: the current container is read again IN THE SAME VISIT — no navigation, no load-version change, nothing cleared
    /// when it starts — with the visit's cancellation token (any navigation cancels it). The visit is checked before the read and again
    /// after its await, before anything in the view changes; a late result or failure for a visit that ended is discarded.
    /// </summary>
    private async Task<ContentDropOutcome> RefreshAfterDropAsync(ContentDragSession session, ContentViewToken token, string movedText)
    {
        if (!IsEligible(token))
            return ContentDropOutcome.Superseded;

        var cancellation = _loadCts?.Token ?? CancellationToken.None;
        ProjectContentListResult result;
        IsDropRefreshRunning = true;
        try
        {
            result = await _content.ListAsync(ProjectNodeId, CurrentFolderId, cancellation);
        }
        catch (Exception ex)
        {
            if (!IsEligible(token))
                return ContentDropOutcome.Superseded; // a late failure (or the cancellation) never shows against a newer visit

            // R2b ReadFailed: the remaining rows and the selection stay; only the moved row leaves. The Move stands and is never repeated.
            _log.Error("The content list could not be updated after a committed drag-and-drop move.", ex); // no names
            RemoveRow(session.Item);
            ShowBanner(movedText + ListNotUpdatedNote, BannerKind.Persistent);
            return ContentDropOutcome.MovedListNotUpdated;
        }
        finally
        {
            IsDropRefreshRunning = false;
        }

        if (!IsEligible(token))
            return ContentDropOutcome.Superseded;

        if (result.Listing is not { } listing)
        {
            // R2b ContainerUnavailable: the load flow's container state, applied in place; the Move is reported as done.
            ApplyContainerUnavailable(result.Problem);
            ShowBanner(movedText, BannerKind.Persistent);
            if (result.Problem == ContentContainerProblem.ProjectTrashed)
                ObserveProjectTrashed(); // the LAST action on the source visit: the Workspace area reconciles the Project
            return ContentDropOutcome.MovedContainerUnavailable;
        }

        try
        {
            ApplyListingInPlace(listing);
        }
        catch (Exception ex)
        {
            // The read succeeded but applying it failed, possibly part way. The Move is committed and is never repeated; the update that
            // just failed is not run again. Only the moved row is taken out (if it is still shown), and the result is a partial one.
            _log.Error("The content list could not be updated after a committed drag-and-drop move.", ex); // no names
            if (!IsEligible(token))
                return ContentDropOutcome.Superseded; // never touch a newer visit
            try
            {
                RemoveRow(session.Item);
            }
            catch (Exception removeFailure)
            {
                _log.Error("The moved row could not be removed after a failed list update.", removeFailure); // no names
            }

            ShowBanner(movedText + ListNotUpdatedNote, BannerKind.Persistent);
            return ContentDropOutcome.MovedListNotUpdated;
        }

        ShowBanner(movedText, BannerKind.AutoDismiss); // Phase 26: the full success result hides after 5 s
        return ContentDropOutcome.Moved;
    }

    /// <summary>
    /// R2b: the state <see cref="LoadAsync"/> gives a container that cannot be listed — no rows, no selection, not ready, the container
    /// message — without a navigation (the breadcrumb, load version, <see cref="LoadError"/> and <see cref="IsLoading"/> stay). With no rows
    /// and <see cref="IsReady"/> false no write command can execute and no drag can start from an old row.
    /// </summary>
    private void ApplyContainerUnavailable(ContentContainerProblem? problem)
    {
        CancelChecks(); // a check still in flight finds no row and is discarded
        SelectedItem = null;
        Items.Clear();
        _isLoaded = false;
        ContainerMessage = ContainerProblemText(problem);
        OnPropertyChanged(nameof(IsFolderMissing));
        OnPropertyChanged(nameof(IsReady));
        OnPropertyChanged(nameof(IsEmpty));
        RaiseCommands();
    }

    /// <summary>
    /// R2a §5.5 step 3 (Updated): <see cref="Items"/> follows the fresh listing in place. Rows still listed keep their instance (updated with
    /// the fresh data), so the selection stays when its row stays; rows no longer listed leave (a selected one clears the selection); new
    /// rows are added in the listing's order.
    /// </summary>
    private void ApplyListingInPlace(ProjectContentListing listing)
    {
        var existing = Items.ToDictionary(i => i.Ref);
        var desired = new List<ProjectContentItemViewModel>();
        foreach (var folder in listing.Folders)
            desired.Add(Reuse(existing, new ContentRef(ContentKind.Folder, folder.Id), row => row.ApplyFolder(folder)) ?? new ProjectContentItemViewModel(folder));
        foreach (var link in listing.Links)
            desired.Add(Reuse(existing, new ContentRef(ContentKind.Link, link.Id), row => row.ApplyLink(link)) ?? CreateLinkRow(link));
        foreach (var note in listing.Notes)
            desired.Add(Reuse(existing, new ContentRef(ContentKind.Note, note.Id), row => row.ApplyNote(note)) ?? new ProjectContentItemViewModel(note));

        var keep = desired.ToHashSet();
        foreach (var gone in Items.Where(i => !keep.Contains(i)).ToList())
            RemoveMovedAway(gone);

        for (var index = 0; index < desired.Count; index++)
        {
            var row = desired[index];
            var current = Items.IndexOf(row);
            if (current < 0)
                Items.Insert(index, row);
            else if (current != index)
                Items.Move(current, index);
        }

        RaiseCheckCommands();
    }

    private static ProjectContentItemViewModel? Reuse(Dictionary<ContentRef, ProjectContentItemViewModel> existing, ContentRef key, Action<ProjectContentItemViewModel> apply)
    {
        if (!existing.TryGetValue(key, out var row))
            return null;
        apply(row);
        return row;
    }

    /// <summary>The typed refusal as the banner. "Moved meanwhile" drops the Move dialog's "close this window" advice (there is no window).</summary>
    private static string RefusalText(ContentMoveResult result) =>
        result.Outcome == ContentMoveOutcome.MovedMeanwhile ? MovedMeanwhileText : result.Error ?? "The item could not be moved.";

    internal const string MovedMeanwhileText = "This item was moved meanwhile. Nothing was moved.";

    internal const string ListNotUpdatedNote = " The list could not be updated.";

    internal static string CouldNotMoveText(string name) => $"Could not move “{name}”. Nothing was changed.";

    /// <summary>The result banner: "Moved “X” to “F”." (F = the target folder, or the Project's name for the root).</summary>
    internal static string MovedText(string name, string targetName) => $"Moved “{name}” to “{targetName}”.";
}
