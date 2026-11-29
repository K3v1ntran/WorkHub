using WorkHub.Core.Repositories;

namespace WorkHub.Core.Settings;

public interface ISettingsService
{
    /// <summary>Current saved settings. Treat as read-only; edit a clone and save it explicitly.</summary>
    AppSettings Current { get; }

    event EventHandler? Changed;
}

public sealed record SettingsSaveResult(bool Saved, IReadOnlyList<SettingsIssue> Issues, string? Error = null);

/// <summary>Phase 16: how a close-time window-state save ended. Every outcome but Saved wrote nothing.</summary>
public enum WindowStateSaveOutcome
{
    Saved,

    /// <summary>Another save in this process held the gate; dropped at once (no wait, no Update, no retry).</summary>
    GateBusy,

    /// <summary>Another WorkHub process held the settings lock past the lock ceiling.</summary>
    LockTimeout,

    /// <summary>The 3 s budget ran out before writing started.</summary>
    DeadlineExpired,

    /// <summary>settings.json could not be read; the window save never replaces it.</summary>
    FileUnreadable,

    /// <summary>An I/O or JSON error.</summary>
    Failed,
}

public sealed record WindowStateSaveResult(WindowStateSaveOutcome Outcome, string? Error = null)
{
    public bool Saved => Outcome == WindowStateSaveOutcome.Saved;
}

/// <summary>
/// Holds the in-memory settings snapshot and performs explicit Save. Editing happens on a draft copy,
/// so Cancel needs no undo: an unsaved draft simply never reaches <see cref="Current"/> or disk.
/// <para>
/// Phase 13A save rules: saves of one instance run one at a time (a gate); each save changes only its own members of the
/// file as it is on disk at that moment (the store merges under a cross-process lock); and after a successful save
/// <see cref="Current"/> is the document that was actually written, including what another process saved meanwhile. A failed
/// save changes neither the file nor <see cref="Current"/>. There is no file watching: another open WorkHub sees a change
/// at its next save or start.
/// </para>
/// </summary>
public sealed class SettingsService(ISettingsStore store, Func<string, bool>? fileExists = null) : ISettingsService
{
    private readonly Func<string, bool> _fileExists = fileExists ?? File.Exists;
    private readonly SemaphoreSlim _gate = new(1, 1);
    private AppSettings _current = AppSettings.CreateDefault();

    public AppSettings Current => Volatile.Read(ref _current);

    /// <summary>Raised after a successful save, on the context that awaited the save (the UI thread for UI callers).</summary>
    public event EventHandler? Changed;

    /// <summary>
    /// Sets the settings loaded at startup. Raises <see cref="Changed"/>: view models are created before startup finishes
    /// loading, and must re-read preferences (for example the Workspace toolbar) once the real settings are known.
    /// </summary>
    public void Initialize(SettingsLoadResult loaded)
    {
        Volatile.Write(ref _current, loaded.Settings);
        Changed?.Invoke(this, EventArgs.Empty);
    }

    public RepositorySettings CreateRepositoryDraft() => Current.Repository.Clone();

    public IReadOnlyList<SettingsIssue> ValidateRepository(RepositorySettings draft, RepositoryUsage usage) =>
        RepositorySettingsValidator.Validate(draft, usage, _fileExists);

    /// <summary>
    /// The Settings dialog's Save: validate (including the executable check) and write the Repository section and, when
    /// given, the Workspace toolbar preferences the user changed in the dialog. Nothing is written if any error exists. As
    /// before, this explicit save may replace an unreadable settings file (a copy of it is kept).
    /// </summary>
    /// <param name="notesAutoSave">Phase 18: "Save notes automatically" when the user changed it in the dialog; null = not written.</param>
    /// <param name="buttons">Phase 27: the per-button toolbar preferences the user changed in the dialog; null or empty = not written.</param>
    public async Task<SettingsSaveResult> SaveRepositoryAsync(RepositorySettings draft, RepositoryUsage usage, WorkspaceToolbarChanges? toolbars = null, bool? notesAutoSave = null, WorkspaceButtonChanges? buttons = null)
    {
        var trimmed = draft.Trimmed();
        var issues = await Task.Run(() => RepositorySettingsValidator.Validate(trimmed, usage, _fileExists));
        if (issues.Any(i => i.Severity == IssueSeverity.Error))
            return new SettingsSaveResult(false, issues);

        return await CommitAsync(
            new SettingsEdit
            {
                Repository = trimmed,
                Toolbars = toolbars is { IsEmpty: false } ? toolbars : null,
                Buttons = buttons is { IsEmpty: false } ? buttons : null,
                NotesAutoSave = notesAutoSave,
                AllowReplacingUnreadableFile = true,
            },
            issues);
    }

    /// <summary>
    /// Phase 18: saves only <c>ui.notes.autosave</c> (through the same merge as every save; nothing else in the file changes,
    /// in particular no Repository value). A quick save never replaces a settings file that cannot be read; the Settings
    /// dialog's Save passes <paramref name="allowReplacingUnreadableFile"/> = true, as its Repository save does.
    /// </summary>
    public Task<SettingsSaveResult> SaveNotesAutoSaveAsync(bool autoSave, bool allowReplacingUnreadableFile = false) =>
        SaveUiPreferencesAsync(toolbars: null, notesAutoSave: autoSave, allowReplacingUnreadableFile);

    /// <summary>
    /// The Settings dialog's Save when the user did not edit the Repository section: writes only the toolbar preferences that
    /// are set in <paramref name="toolbars"/> and, when not null, <c>ui.notes.autosave</c>, in <b>one</b> merge/commit. No
    /// Repository value is sent, so every member the dialog did not change (Repository, other toolbars, autosave, unknown
    /// members) keeps the value on disk at commit time. The dialog passes <paramref name="allowReplacingUnreadableFile"/> = true,
    /// as its Repository save does. Phase 27: <paramref name="buttons"/> (the per-button preferences the user changed) join the
    /// same commit.
    /// </summary>
    public Task<SettingsSaveResult> SaveUiPreferencesAsync(WorkspaceToolbarChanges? toolbars, bool? notesAutoSave, bool allowReplacingUnreadableFile = false, WorkspaceButtonChanges? buttons = null) =>
        CommitAsync(
            new SettingsEdit
            {
                Toolbars = toolbars is { IsEmpty: false } ? toolbars : null,
                Buttons = buttons is { IsEmpty: false } ? buttons : null,
                NotesAutoSave = notesAutoSave,
                AllowReplacingUnreadableFile = allowReplacingUnreadableFile,
            },
            []);

    /// <summary>
    /// The quick toolbar action (a toolbar's right-click menu): saves only that toolbar's preference; the other two stay as
    /// saved. It never replaces a settings file that cannot be read; that needs an explicit Save in Settings.
    /// </summary>
    public Task<SettingsSaveResult> SaveWorkspaceToolbarAsync(WorkspaceToolbar toolbar, bool show) =>
        CommitAsync(new SettingsEdit { Toolbars = WorkspaceToolbarChanges.For(toolbar, show) }, []);

    /// <summary>
    /// Phase 16 (§4.2, D12): the close-time save of the window placement and start tab. Synchronous, on the calling thread,
    /// so nothing can write <c>settings.json</c> after this returns.
    /// <list type="number">
    /// <item>The save gate is tried <b>once</b>, without waiting (<c>Wait(0)</c>). A toolbar save started from the UI releases
    /// the gate only after its continuation returns to the UI thread, so waiting for it here, on that thread, could delay
    /// the close and still not get the gate. Busy → <see cref="WindowStateSaveOutcome.GateBusy"/>: no <c>Update</c>, no
    /// background save, no retry.</item>
    /// <item>With the gate: <see cref="ISettingsStore.Update(SettingsEdit, AppSettings, SaveBudget)"/> with
    /// <paramref name="budget"/> (the 3 s before writing, started on the monotonic timestamp at the snapshot).</item>
    /// </list>
    /// <see cref="Changed"/> is not raised: no view observes the window state.
    /// </summary>
    public WindowStateSaveResult SaveWindowState(UiStateChanges ui, SaveBudget budget)
    {
        ArgumentNullException.ThrowIfNull(ui);
        ArgumentNullException.ThrowIfNull(budget);
        if (!_gate.Wait(0))
            return new WindowStateSaveResult(WindowStateSaveOutcome.GateBusy);
        try
        {
            var update = store.Update(new SettingsEdit { Ui = ui }, Current, budget);
            switch (update.Status)
            {
                case SettingsUpdateStatus.Saved:
                    Volatile.Write(ref _current, update.Settings!);
                    return new WindowStateSaveResult(WindowStateSaveOutcome.Saved);
                case SettingsUpdateStatus.FileUnreadable:
                    return new WindowStateSaveResult(WindowStateSaveOutcome.FileUnreadable);
                case SettingsUpdateStatus.DeadlineExpired:
                    return new WindowStateSaveResult(WindowStateSaveOutcome.DeadlineExpired);
                default:
                    return new WindowStateSaveResult(WindowStateSaveOutcome.LockTimeout);
            }
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException
                                       or System.Text.Json.JsonException)
        {
            return new WindowStateSaveResult(WindowStateSaveOutcome.Failed, ex.Message);
        }
        finally
        {
            _gate.Release();
        }
    }

    private async Task<SettingsSaveResult> CommitAsync(SettingsEdit edit, IReadOnlyList<SettingsIssue> issues)
    {
        SettingsSaveResult result;
        await _gate.WaitAsync();
        try
        {
            var fallback = Current; // read inside the gate: the latest saved state of this instance
            SettingsUpdateResult update;
            try
            {
                update = await Task.Run(() => store.Update(edit, fallback));
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or InvalidOperationException
                                           or System.Text.Json.JsonException)
            {
                return new SettingsSaveResult(false, issues, $"Settings could not be saved: {ex.Message}");
            }

            result = update.Status switch
            {
                SettingsUpdateStatus.Saved => new SettingsSaveResult(true, issues),
                SettingsUpdateStatus.FileUnreadable => new SettingsSaveResult(false, issues,
                    "settings.json could not be read, so this change was not saved. Open Settings and save there to replace the file (a copy of it is kept)."),
                _ => new SettingsSaveResult(false, issues,
                    "Settings are being saved by another WorkHub window. Nothing was changed; try again."),
            };
            if (result.Saved)
                Volatile.Write(ref _current, update.Settings!);
        }
        finally
        {
            _gate.Release();
        }

        if (result.Saved)
            Changed?.Invoke(this, EventArgs.Empty);
        return result;
    }
}
