using System.Collections.Concurrent;
using WorkHub.Core.Workspace;
using WorkHub.Core.Workspace.Content;

namespace WorkHub.Tests.TestSupport;

/// <summary>
/// Wraps a real <see cref="IProjectContentStore"/> and can hold the next call for a key until the test releases or fails it.
/// A held listing reads the database when CALLED and delivers that snapshot only when released (a slow query).
/// Keys: "list:root", "list:{folderId}", "createFolder", "renameFolder", "createLink", "updateLink", "moveFolder", "moveLink", "containerPath", the note keys and the Trash keys below.
/// </summary>
internal sealed class GatedProjectContentStore(IProjectContentStore inner) : IProjectContentStore
{
    private readonly ConcurrentDictionary<string, StoreGate> _gates = new();
    private readonly ConcurrentQueue<StoreGate> _issued = new();

    public StoreGate Hold(string key)
    {
        var gate = _gates[key] = new StoreGate();
        _issued.Enqueue(gate);
        return gate;
    }

    /// <summary>Phase 29: holds only the RESULT of the next write for <paramref name="key"/>: the write itself commits when called.</summary>
    public StoreGate HoldCommitted(string key)
    {
        var gate = _gates[key] = new StoreGate { CommitFirst = true };
        _issued.Enqueue(gate);
        return gate;
    }

    private readonly ConcurrentDictionary<string, ProjectContentListResult> _scriptedLists = new();
    private readonly ConcurrentQueue<ContentMoveOutcome> _scriptedMoves = new();

    /// <summary>
    /// Phase 29 (R2b): the next listing of <paramref name="folderId"/> answers <paramref name="result"/> (a typed container problem) instead of
    /// the database's listing. Applied when the call returns, so it can be set while that call is held by a gate.
    /// </summary>
    public void ScriptNextList(long? folderId, ProjectContentListResult result) => _scriptedLists[List(folderId)] = result;

    /// <summary>Phase 29: the next move (folder, link or note) answers <paramref name="outcome"/> without writing (an outcome a drop cannot provoke).</summary>
    public void ScriptNextMove(ContentMoveOutcome outcome) => _scriptedMoves.Enqueue(outcome);

    private int _moveCalls;
    private int _contentStateCalls;

    /// <summary>Phase 29: move calls (folder, link and note) so far — exactly one per accepted drop.</summary>
    public int MoveCalls => Volatile.Read(ref _moveCalls);

    /// <summary>Phase 29: source reconcile reads ("contentState") so far.</summary>
    public int ContentStateCalls => Volatile.Read(ref _contentStateCalls);

    private Task<ContentMoveOutcome> Move(string key, Func<Task<ContentMoveOutcome>> call)
    {
        Interlocked.Increment(ref _moveCalls);
        return _scriptedMoves.TryDequeue(out var scripted)
            ? Gated(key, () => Task.FromResult(scripted), readFirst: false)
            : Gated(key, call, readFirst: false);
    }

    /// <summary>Teardown: releases every gate this store handed out that is still held.</summary>
    public void ReleaseAll()
    {
        foreach (var gate in _issued)
            gate.TryRelease();
    }

    public static string List(long? folderId) => folderId is { } id ? $"list:{id}" : "list:root";

    public async Task<ProjectContentListResult> ListAsync(long projectNodeId, long? folderId, CancellationToken cancellationToken = default)
    {
        var result = await Gated(List(folderId), () => inner.ListAsync(projectNodeId, folderId, CancellationToken.None));
        return _scriptedLists.TryRemove(List(folderId), out var scripted) ? scripted : result;
    }

    public Task<ProjectFolder> CreateFolderAsync(long projectNodeId, long? parentFolderId, string name, CancellationToken cancellationToken = default) =>
        Gated("createFolder", () => inner.CreateFolderAsync(projectNodeId, parentFolderId, name, cancellationToken), readFirst: false);

    public Task<ProjectFolder?> RenameFolderAsync(long folderId, string name, CancellationToken cancellationToken = default) =>
        Gated("renameFolder", () => inner.RenameFolderAsync(folderId, name, cancellationToken), readFirst: false);

    public Task<ProjectLink> CreateLinkAsync(long projectNodeId, long? folderId, ProjectLinkDraft draft, CancellationToken cancellationToken = default) =>
        Gated("createLink", () => inner.CreateLinkAsync(projectNodeId, folderId, draft, cancellationToken), readFirst: false);

    public Task<ProjectLink?> UpdateLinkAsync(long linkId, ProjectLinkDraft draft, CancellationToken cancellationToken = default) =>
        Gated("updateLink", () => inner.UpdateLinkAsync(linkId, draft, cancellationToken), readFirst: false);

    public Task<ProjectLink?> GetLinkAsync(long linkId, CancellationToken cancellationToken = default) =>
        inner.GetLinkAsync(linkId, cancellationToken);

    /// <summary>Phase 18 tests: when set, <see cref="SaveNoteAsync"/> calls this instead of the inner store (no gate).</summary>
    public Func<long, long, ProjectNoteDraft, Task<NoteStoreSaveResult>>? SaveNoteHandler { get; set; }

    /// <summary>Phase 18 tests: when set, <see cref="GetContainerPathAsync"/> calls this instead of the inner store (no gate).</summary>
    public Func<long, long?, Task<ProjectContainerPath?>>? ContainerPathHandler { get; set; }

    /// <summary>Key "containerPath": the note editor's location lookup.</summary>
    public Task<ProjectContainerPath?> GetContainerPathAsync(long projectNodeId, long? folderId, CancellationToken cancellationToken = default) =>
        ContainerPathHandler is { } handler
            ? handler(projectNodeId, folderId)
            : Gated("containerPath", () => inner.GetContainerPathAsync(projectNodeId, folderId, CancellationToken.None));

    /// <summary>Key "moveTargets" (Phase 29): Move to…'s destination read (snapshot when called, delivered on release).</summary>
    public Task<IReadOnlyList<WorkspaceFolderPath>> ListFolderMoveTargetsAsync(long projectNodeId, long? movingFolderId, CancellationToken cancellationToken = default) =>
        Gated("moveTargets", () => inner.ListFolderMoveTargetsAsync(projectNodeId, movingFolderId, CancellationToken.None));

    public Task<ContentMoveOutcome> MoveFolderAsync(long folderId, long? expectedParentFolderId, long? targetParentFolderId, CancellationToken cancellationToken = default) =>
        Move("moveFolder", () => inner.MoveFolderAsync(folderId, expectedParentFolderId, targetParentFolderId, cancellationToken));

    public Task<ContentMoveOutcome> MoveLinkAsync(long linkId, long? expectedFolderId, long? targetFolderId, CancellationToken cancellationToken = default) =>
        Move("moveLink", () => inner.MoveLinkAsync(linkId, expectedFolderId, targetFolderId, cancellationToken));

    public static string Note(long noteId) => $"getNote:{noteId}";

    public Task<ProjectNote?> GetNoteAsync(long noteId, CancellationToken cancellationToken = default) =>
        Gated(Note(noteId), () => inner.GetNoteAsync(noteId, CancellationToken.None));

    /// <summary>Key "getNotes": the reconciliation read (snapshot taken when called, delivered on release).</summary>
    public Task<IReadOnlyList<ProjectNote>> GetNotesAsync(IReadOnlyCollection<long> noteIds, CancellationToken cancellationToken = default) =>
        Gated("getNotes", () => inner.GetNotesAsync(noteIds, CancellationToken.None));

    public Task<ProjectNote> CreateNoteAsync(long projectNodeId, long? folderId, ProjectNoteDraft draft, CancellationToken cancellationToken = default) =>
        Gated("createNote", () => inner.CreateNoteAsync(projectNodeId, folderId, draft, cancellationToken), readFirst: false);

    public Task<NoteStoreSaveResult> SaveNoteAsync(long noteId, long expectedRevision, ProjectNoteDraft draft, CancellationToken cancellationToken = default) =>
        SaveNoteHandler is { } handler
            ? handler(noteId, expectedRevision, draft)
            : Gated("saveNote", () => inner.SaveNoteAsync(noteId, expectedRevision, draft, cancellationToken), readFirst: false);

    public Task<ProjectNote> SaveNoteAsNewAsync(long originalNoteId, long projectNodeId, long? lastKnownFolderId, ProjectNoteDraft draft, CancellationToken cancellationToken = default) =>
        Gated("saveNoteAsNew", () => inner.SaveNoteAsNewAsync(originalNoteId, projectNodeId, lastKnownFolderId, draft, cancellationToken), readFirst: false);

    public Task<ContentMoveOutcome> MoveNoteAsync(long noteId, long? expectedFolderId, long? targetFolderId, CancellationToken cancellationToken = default) =>
        Move("moveNote", () => inner.MoveNoteAsync(noteId, expectedFolderId, targetFolderId, cancellationToken));

    /// <summary>Key "contentState": the fresh read after a refused Rename / Edit / Move (snapshot taken when called, delivered on release).</summary>
    public Task<ContentState?> GetContentStateAsync(ContentRef item, CancellationToken cancellationToken = default)
    {
        Interlocked.Increment(ref _contentStateCalls);
        return Gated("contentState", () => inner.GetContentStateAsync(item, CancellationToken.None));
    }

    /// <summary>Key "countTrash": the confirmation count (snapshot taken when called, delivered on release).</summary>
    public Task<TrashCount> CountTrashSetAsync(ContentRef item, CancellationToken cancellationToken = default) =>
        Gated("countTrash", () => inner.CountTrashSetAsync(item, CancellationToken.None));

    /// <summary>Key "trash": the write runs only when released (a held write, as with the other write keys).</summary>
    public Task<TrashResult> TrashAsync(ContentRef item, CancellationToken cancellationToken = default)
    {
        Interlocked.Increment(ref _trashCalls);
        return Gated("trash", () => inner.TrashAsync(item, cancellationToken), readFirst: false);
    }

    /// <summary>Key "listTrash".</summary>
    public Task<IReadOnlyList<TrashEntry>> ListTrashAsync(long projectNodeId, CancellationToken cancellationToken = default) =>
        Gated("listTrash", () => inner.ListTrashAsync(projectNodeId, CancellationToken.None));

    /// <summary>Key "restore": Restore from the Trash view and Undo.</summary>
    public Task<RestoreResult> RestoreAsync(long entryId, CancellationToken cancellationToken = default)
    {
        Interlocked.Increment(ref _restoreCalls);
        return Gated("restore", () => inner.RestoreAsync(entryId, cancellationToken), readFirst: false);
    }

    /// <summary>Key "crossTargets": the destination Project list (snapshot when called, delivered on release).</summary>
    public Task<IReadOnlyList<CrossProjectTarget>> ListCrossProjectTargetsAsync(long sourceProjectNodeId, CancellationToken cancellationToken = default) =>
        Gated("crossTargets", () => inner.ListCrossProjectTargetsAsync(sourceProjectNodeId, CancellationToken.None));

    /// <summary>Key "crossPreview": the preview read (snapshot when called, delivered on release).</summary>
    public Task<CrossProjectPreview> PrepareCrossProjectAsync(CrossProjectRequest request, CancellationToken cancellationToken = default) =>
        Gated("crossPreview", () => inner.PrepareCrossProjectAsync(request, CancellationToken.None));

    /// <summary>Key "cross": the Copy/Move write runs only when released (a held write).</summary>
    public Task<CrossProjectResult> CrossProjectAsync(CrossProjectRequest request, string confirmedToken, CancellationToken cancellationToken = default)
    {
        Interlocked.Increment(ref _crossCalls);
        return Gated("cross", () => inner.CrossProjectAsync(request, confirmedToken, cancellationToken), readFirst: false);
    }

    private int _crossCalls;

    /// <summary>Store calls of Copy/Move so far (duplicate-prevention checks).</summary>
    public int CrossCalls => Volatile.Read(ref _crossCalls);

    private int _trashCalls;
    private int _restoreCalls;

    /// <summary>Store calls of Trash / Restore so far (duplicate-prevention checks).</summary>
    public int TrashCalls => Volatile.Read(ref _trashCalls);

    public int RestoreCalls => Volatile.Read(ref _restoreCalls);

    private async Task<T> Gated<T>(string key, Func<Task<T>> call, bool readFirst = true)
    {
        if (!_gates.TryRemove(key, out var gate))
            return await call();

        Task<T>? early = readFirst || gate.CommitFirst ? call() : null; // a CommitFirst write commits now; its result is delivered later
        if (early is not null)
            await Task.WhenAny(early);
        gate.Entered.Set();
        if (await gate.Released is { } failure)
            throw failure;
        return early is not null ? await early : await call();
    }
}
