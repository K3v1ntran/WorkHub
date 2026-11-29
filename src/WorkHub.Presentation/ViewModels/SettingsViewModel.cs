using WorkHub.Presentation.Mvvm;
using WorkHub.Presentation.Services;
using WorkHub.Core.LegacyImport;
using WorkHub.Core.Repositories;
using WorkHub.Core.Settings;

namespace WorkHub.Presentation.ViewModels;

/// <summary>
/// Settings window, Repository category (SVN / Git pages). Works on a draft copy: nothing is persisted until Save,
/// and Cancel simply discards the draft. The preview uses <see cref="RepositoryTargetResolver"/>, the same code
/// that opens repositories.
/// </summary>
public sealed class SettingsViewModel : ObservableObject
{
    public const string DefaultSampleCode = "TEST001";

    private readonly SettingsService _settings;
    private readonly SystemService _systems;
    private readonly IDialogService _dialogs;
    private readonly Func<string?> _detectTortoise;
    private readonly RepositorySettings _draft;
    private readonly RepositorySettings _openedRepository;
    private RepositoryUsage _usage = RepositoryUsage.None;
    private SettingsPageItem _selectedPage;
    private string _sampleCode = DefaultSampleCode;
    private IReadOnlyList<TargetPreviewRow> _preview = [];
    private IReadOnlyList<SettingsIssue> _issues = [];
    private string? _saveError;
    private bool _isSaving;
    private readonly WorkspaceUiSettings _openedToolbars;
    private bool _showTreeToolbar;
    private bool _showSelectionToolbar;
    private bool _showContentToolbar;
    private readonly bool _openedNotesAutoSave;
    private bool _saveNotesAutomatically;

    public SettingsViewModel(
        SettingsService settings,
        SystemService systems,
        LegacyImportService legacyImport,
        IDialogService dialogs,
        Func<string?> detectTortoise,
        SettingsSection initialSection = SettingsSection.Svn,
        BackupsViewModel? backups = null,
        SettingsPage? initialPage = null)
    {
        _settings = settings;
        _systems = systems;
        _dialogs = dialogs;
        _detectTortoise = detectTortoise;
        _draft = settings.CreateRepositoryDraft();
        _openedRepository = _draft.Clone(); // the dialog's Repository baseline: decides whether the user edited it
        var opened = settings.Current.Ui.Workspace;
        _openedToolbars = new WorkspaceUiSettings
        {
            ShowTreeToolbar = _showTreeToolbar = opened.ShowTreeToolbar,
            ShowSelectionToolbar = _showSelectionToolbar = opened.ShowSelectionToolbar,
            ShowContentToolbar = _showContentToolbar = opened.ShowContentToolbar,
        };
        _openedNotesAutoSave = _saveNotesAutomatically = settings.Current.Ui.Notes.AutoSave;
        // Phase 27: one draft checkbox per catalogue button, with the value the dialog opened with as its baseline.
        TreeButtons = WorkspaceToolbarButtons.Tree
            .Select(b => new ToolbarButtonOption(b, opened.IsButtonShown(WorkspaceToolbar.Tree, b.Id), _showTreeToolbar, OnButtonDraftChanged))
            .ToList();
        ContentButtons = WorkspaceToolbarButtons.Content
            .Select(b => new ToolbarButtonOption(b, opened.IsButtonShown(WorkspaceToolbar.Content, b.Id), _showContentToolbar, OnButtonDraftChanged))
            .ToList();
        TreeButtonGroups = ToolbarButtonGroup.For(WorkspaceToolbar.Tree, TreeButtons);       // the same options, grouped (§2.2)
        ContentButtonGroups = ToolbarButtonGroup.For(WorkspaceToolbar.Content, ContentButtons);
        Backups = backups;
        Pages =
        [
            new SettingsPageItem(SettingsPage.Svn, "SVN", "REPOSITORY"),
            new SettingsPageItem(SettingsPage.Git, "Git", "REPOSITORY"),
            new SettingsPageItem(SettingsPage.Workspace, "Workspace", "WORKSPACE"),
            new SettingsPageItem(SettingsPage.LegacyImport, "Import Legacy XML", "DATA"),
            .. backups is null ? Array.Empty<SettingsPageItem>() : [new SettingsPageItem(SettingsPage.Backups, "Backups", "DATA")],
        ];
        _selectedPage = initialPage is { } page && Pages.FirstOrDefault(p => p.Page == page) is { } item ? item : PageFor(initialSection);
        LegacyImport = new LegacyImportViewModel(legacyImport, dialogs, () => !_isSaving);
        LegacyImport.PropertyChanged += (_, e) =>
        {
            if (e.PropertyName == nameof(LegacyImportViewModel.IsImporting))
                OnCanCloseChanged();
        };

        if (backups is not null)
            backups.BeforeConfirm = ResolveUnsavedBeforeRestoreAsync;

        SaveCommand = new AsyncRelayCommand(SaveAsync, () => CanClose, ex => SaveError = $"Could not save settings: {ex.Message}");
        CancelCommand = new RelayCommand(() => CloseRequested?.Invoke(this, false), () => CanClose);
        BrowseTortoiseCommand = new RelayCommand(BrowseTortoise);
        DetectTortoiseCommand = new RelayCommand(DetectTortoise);
        ShowAllTreeButtonsCommand = new RelayCommand(() => ShowAll(TreeButtons), () => _showTreeToolbar && TreeButtons.Any(b => !b.IsShown));
        ShowAllContentButtonsCommand = new RelayCommand(() => ShowAll(ContentButtons), () => _showContentToolbar && ContentButtons.Any(b => !b.IsShown));
        Refresh();
    }

    public event EventHandler<bool>? CloseRequested;

    /// <summary>Settings navigation: Repository (SVN, Git) and Data (legacy import, backups).</summary>
    public IReadOnlyList<SettingsPageItem> Pages { get; }

    public LegacyImportViewModel LegacyImport { get; }

    /// <summary>Read-only Backups page (Phase 9); null when not configured. Loads when the page is first shown.</summary>
    public BackupsViewModel? Backups { get; }

    /// <summary>True once a legacy import committed while this window was open (callers refresh their lists).</summary>
    public bool DataChanged => LegacyImport.ImportedAny;

    /// <summary>
    /// False while a legacy import is in flight. The window must not close then: the caller reads <see cref="DataChanged"/>
    /// right after the dialog returns, and the import's result or error is only shown in this window. Save, Cancel/Escape
    /// and the window's own close (title bar, Alt+F4) all honour it.
    /// </summary>
    public bool CanClose => !LegacyImport.IsImporting;

    public AsyncRelayCommand SaveCommand { get; }

    public RelayCommand CancelCommand { get; }

    public RelayCommand BrowseTortoiseCommand { get; }

    public RelayCommand DetectTortoiseCommand { get; }

    public SettingsPageItem SelectedPage
    {
        get => _selectedPage;
        set
        {
            if (value is null || !SetProperty(ref _selectedPage, value))
                return;

            OnPropertyChanged(nameof(SelectedSection));
            OnPropertyChanged(nameof(IsSvnSelected));
            OnPropertyChanged(nameof(IsGitSelected));
            OnPropertyChanged(nameof(IsLegacyImportSelected));
            OnPropertyChanged(nameof(IsBackupsSelected));
            OnPropertyChanged(nameof(IsWorkspaceSelected));
            OnPropertyChanged(nameof(IsRepositoryPageSelected));
            if (IsBackupsSelected)
                _ = Backups!.ActivateAsync();
        }
    }

    /// <summary>The Repository settings section shown (SVN when a non-repository page is selected).</summary>
    public SettingsSection SelectedSection
    {
        get => _selectedPage.Page == SettingsPage.Git ? SettingsSection.Git : SettingsSection.Svn;
        set => SelectedPage = PageFor(value);
    }

    public bool IsSvnSelected => _selectedPage.Page == SettingsPage.Svn;

    public bool IsGitSelected => _selectedPage.Page == SettingsPage.Git;

    public bool IsLegacyImportSelected => _selectedPage.Page == SettingsPage.LegacyImport;

    public bool IsBackupsSelected => _selectedPage.Page == SettingsPage.Backups;

    public bool IsWorkspaceSelected => _selectedPage.Page == SettingsPage.Workspace;

    /// <summary>Workspace page: "Show the tree toolbar" (draft; saved with Save).</summary>
    public bool ShowTreeToolbar
    {
        get => _showTreeToolbar;
        set
        {
            if (SetProperty(ref _showTreeToolbar, value))
            {
                SaveError = null;
                foreach (var option in TreeButtons)
                    option.IsEnabled = value; // Phase 27: disabled, value kept
                ShowAllTreeButtonsCommand.RaiseCanExecuteChanged();
            }
        }
    }

    /// <summary>Workspace page: "Show the selection toolbar" (draft; saved with Save).</summary>
    public bool ShowSelectionToolbar
    {
        get => _showSelectionToolbar;
        set
        {
            if (SetProperty(ref _showSelectionToolbar, value))
                SaveError = null;
        }
    }

    /// <summary>Workspace page: "Show the content toolbar" (draft; saved with Save).</summary>
    public bool ShowContentToolbar
    {
        get => _showContentToolbar;
        set
        {
            if (SetProperty(ref _showContentToolbar, value))
            {
                SaveError = null;
                foreach (var option in ContentButtons)
                    option.IsEnabled = value;
                ShowAllContentButtonsCommand.RaiseCanExecuteChanged();
            }
        }
    }

    /// <summary>
    /// The toolbar values to save: only those the user changed in this dialog (Phase 13A §6.1 S3), each on its own. An
    /// unchanged toggle never overwrites a value saved meanwhile from a toolbar's menu in the main window.
    /// </summary>
    internal WorkspaceToolbarChanges ChangedToolbars => new()
    {
        Tree = _showTreeToolbar != _openedToolbars.ShowTreeToolbar ? _showTreeToolbar : null,
        Selection = _showSelectionToolbar != _openedToolbars.ShowSelectionToolbar ? _showSelectionToolbar : null,
        Content = _showContentToolbar != _openedToolbars.ShowContentToolbar ? _showContentToolbar : null,
    };

    /// <summary>Phase 27 Workspace page: the tree toolbar's "Buttons" list (draft; saved with Save).</summary>
    public IReadOnlyList<ToolbarButtonOption> TreeButtons { get; }

    /// <summary>Phase 27 Workspace page: the content toolbar's "Buttons" list (draft; saved with Save).</summary>
    public IReadOnlyList<ToolbarButtonOption> ContentButtons { get; }

    /// <summary>The tree toolbar's "Buttons" list as shown: grouped as in the proposal's §2.2, buttons in toolbar order.</summary>
    public IReadOnlyList<ToolbarButtonGroup> TreeButtonGroups { get; }

    /// <summary>The content toolbar's "Buttons" list as shown, grouped (Navigate and create, Item, Check, Trash).</summary>
    public IReadOnlyList<ToolbarButtonGroup> ContentButtonGroups { get; }

    /// <summary>"Show all buttons" under the tree toolbar: ticks every tree button in the draft only (Save writes, Cancel discards).</summary>
    public RelayCommand ShowAllTreeButtonsCommand { get; }

    /// <summary>"Show all buttons" under the content toolbar (draft only).</summary>
    public RelayCommand ShowAllContentButtonsCommand { get; }

    /// <summary>
    /// Phase 27 (§3.5): the button values to save — only the pairs the user changed against the values the dialog opened with,
    /// never against the settings at save time, so a button another WorkHub saved meanwhile is not written back.
    /// </summary>
    internal WorkspaceButtonChanges ChangedButtons => new(
        TreeButtons.Concat(ContentButtons)
            .Where(b => b.IsChanged)
            .Select(b => new KeyValuePair<WorkspaceButtonKey, bool>(new WorkspaceButtonKey(b.Button.Toolbar, b.Id), b.IsShown)));

    private static void ShowAll(IEnumerable<ToolbarButtonOption> options)
    {
        foreach (var option in options)
            option.IsShown = true;
    }

    private void OnButtonDraftChanged()
    {
        SaveError = null;
        ShowAllTreeButtonsCommand?.RaiseCanExecuteChanged();
        ShowAllContentButtonsCommand?.RaiseCanExecuteChanged();
    }

    /// <summary>
    /// Phase 18 Workspace page: "Save notes automatically" (draft; saved with Save; default off). Note editors opened after the
    /// save use the new value.
    /// </summary>
    public bool SaveNotesAutomatically
    {
        get => _saveNotesAutomatically;
        set
        {
            if (SetProperty(ref _saveNotesAutomatically, value))
                SaveError = null;
        }
    }

    /// <summary>The autosave value to save: only when the user changed it in this dialog (like <see cref="ChangedToolbars"/>).</summary>
    internal bool? ChangedNotesAutoSave => _saveNotesAutomatically != _openedNotesAutoSave ? _saveNotesAutomatically : null;

    public bool IsRepositoryPageSelected => IsSvnSelected || IsGitSelected;

    private SettingsPageItem PageFor(SettingsSection section) =>
        Pages.First(p => p.Page == (section == SettingsSection.Git ? SettingsPage.Git : SettingsPage.Svn));

    public string SvnHost { get => _draft.Svn.Host; set => Edit(() => _draft.Svn.Host = value); }

    public string SvnSystemPrefix { get => _draft.Svn.SystemPrefix; set => Edit(() => _draft.Svn.SystemPrefix = value); }

    public string SvnOraclePrefix { get => _draft.Svn.OraclePrefix; set => Edit(() => _draft.Svn.OraclePrefix = value); }

    public string ReleasePrefix { get => _draft.Svn.ReleasePrefix; set => Edit(() => _draft.Svn.ReleasePrefix = value); }

    public string TortoiseProcPath { get => _draft.Svn.TortoiseProcPath; set => Edit(() => _draft.Svn.TortoiseProcPath = value); }

    public string GitHost { get => _draft.Git.Host; set => Edit(() => _draft.Git.Host = value); }

    public string GitSystemPrefix { get => _draft.Git.SystemPrefix; set => Edit(() => _draft.Git.SystemPrefix = value); }

    public string GitOraclePrefix { get => _draft.Git.OraclePrefix; set => Edit(() => _draft.Git.OraclePrefix = value); }

    public string SampleCode
    {
        get => _sampleCode;
        set
        {
            if (SetProperty(ref _sampleCode, value))
                RefreshPreview();
        }
    }

    public IReadOnlyList<TargetPreviewRow> Preview { get => _preview; private set => SetProperty(ref _preview, value); }

    /// <summary>Errors block Save; warnings describe values needed by repository types currently in use.</summary>
    public IReadOnlyList<SettingsIssue> Issues
    {
        get => _issues;
        private set
        {
            if (SetProperty(ref _issues, value))
                OnPropertyChanged(nameof(HasIssues));
        }
    }

    public bool HasIssues => Issues.Count > 0;

    public string? SaveError { get => _saveError; private set => SetProperty(ref _saveError, value); }

    /// <summary>The draft as it would be saved (for tests and diagnostics).</summary>
    public RepositorySettings Draft => _draft.Clone();

    /// <summary>Loads which repository types are in use, so warnings only mention settings that matter.</summary>
    public async Task LoadUsageAsync()
    {
        _usage = await _systems.GetUsageAsync();
        Refresh();
    }

    private void Edit(Action apply, [System.Runtime.CompilerServices.CallerMemberName] string? property = null)
    {
        apply();
        OnPropertyChanged(property);
        SaveError = null;
        Refresh();
    }

    private void Refresh()
    {
        // Live check is pure string validation (no disk access on the UI thread); the executable's existence is checked on Save.
        Issues = RepositorySettingsValidator.Validate(_draft, _usage, fileExists: _ => true);
        RefreshPreview();
    }

    private void RefreshPreview()
    {
        var settings = _draft.Trimmed();
        if (!SystemCode.TryNormalize(SampleCode, out var code, out var error))
        {
            Preview = RepositoryCatalog.All.Select(i => new TargetPreviewRow(i.DisplayName, $"Sample code: {error}", true)).ToList();
            return;
        }

        Preview = RepositoryCatalog.All.Select(info =>
        {
            var target = RepositoryTargetResolver.Resolve(info.Type, code, customTarget: null, settings);
            return new TargetPreviewRow(info.DisplayName, target.Target ?? target.Problem!.Message, !target.IsResolved);
        }).ToList();
    }

    private void SetSaving(bool saving)
    {
        _isSaving = saving;
        LegacyImport.RaiseCommands();
    }

    private void OnCanCloseChanged()
    {
        OnPropertyChanged(nameof(CanClose));
        SaveCommand.RaiseCanExecuteChanged();
        CancelCommand.RaiseCanExecuteChanged();
    }

    /// <summary>
    /// True when the user edited the Repository section in this dialog: the draft differs from the Repository values the
    /// dialog opened with (compared after trimming). A Repository saved meanwhile by another WorkHub is not an edit.
    /// </summary>
    internal bool IsRepositoryEdited => Differs(_draft, _openedRepository);

    /// <summary>
    /// Phase 18: the only change in this dialog is "Save notes automatically" (a case of <see cref="IsRepositoryEdited"/> = false,
    /// which saves through <see cref="SettingsService.SaveUiPreferencesAsync"/>).
    /// </summary>
    internal bool ChangesOnlyNotesAutoSave => ChangedNotesAutoSave is not null && ChangedToolbars.IsEmpty && ChangedButtons.IsEmpty && !IsRepositoryEdited;

    private async Task SaveAsync()
    {
        SaveError = null;
        SettingsSaveResult result;
        // Without a Repository edit, Save sends no Repository draft: only the toolbar / button values and autosave the user changed, in
        // one commit, so values another WorkHub saved after this dialog opened (Repository, other toolbars, autosave) are kept.
        var uiOnly = !IsRepositoryEdited;
        var toolbars = ChangedToolbars;
        var notesAutoSave = ChangedNotesAutoSave;
        var buttons = ChangedButtons; // Phase 27: only the pairs changed in this dialog
        // While Save runs, Import cannot start: a successful Save closes the window, which must not happen mid-import.
        SetSaving(true);
        try
        {
            result = uiOnly
                ? await _settings.SaveUiPreferencesAsync(toolbars, notesAutoSave, allowReplacingUnreadableFile: true, buttons: buttons)
                : await _settings.SaveRepositoryAsync(_draft, _usage, toolbars, notesAutoSave, buttons);
        }
        finally
        {
            SetSaving(false);
        }

        if (uiOnly)
        {
            if (result.Saved)
                CloseRequested?.Invoke(this, true);
            else
                SaveError = result.Error; // the live Repository Issues are left as they are
            return;
        }

        Issues = result.Issues;
        if (result.Saved)
        {
            CloseRequested?.Invoke(this, true);
            return;
        }

        SaveError = result.Error ?? "Fix the errors below before saving.";
        var firstError = result.Issues.FirstOrDefault(i => i.Severity == IssueSeverity.Error);
        if (firstError is not null)
            SelectedSection = firstError.Section;
    }

    /// <summary>True when the Repository draft differs from the saved settings (values compared after trimming).</summary>
    public bool HasUnsavedRepositoryChanges => Differs(_draft, _settings.Current.Repository);

    private static bool Differs(RepositorySettings left, RepositorySettings right)
    {
        var draft = left.Trimmed();
        var saved = right.Trimmed();
        return draft.Svn.Host != saved.Svn.Host || draft.Svn.SystemPrefix != saved.Svn.SystemPrefix
            || draft.Svn.OraclePrefix != saved.Svn.OraclePrefix || draft.Svn.ReleasePrefix != saved.Svn.ReleasePrefix
            || draft.Svn.TortoiseProcPath != saved.Svn.TortoiseProcPath || draft.Git.Host != saved.Git.Host
            || draft.Git.SystemPrefix != saved.Git.SystemPrefix || draft.Git.OraclePrefix != saved.Git.OraclePrefix;
    }

    /// <summary>
    /// Phase 10 Q5b: before a confirmed restore restarts WorkHub, unsaved Repository settings are saved, discarded or the
    /// restore is cancelled. Returns false to cancel the restore.
    /// </summary>
    public async Task<bool> ResolveUnsavedBeforeRestoreAsync()
    {
        if (!HasUnsavedRepositoryChanges)
            return true;

        switch (_dialogs.AskUnsavedChanges("Unsaved settings", "WorkHub restarts for the restore. Save your Repository settings first?"))
        {
            case UnsavedChangesChoice.Discard:
                return true;
            case UnsavedChangesChoice.Save:
                var result = await _settings.SaveRepositoryAsync(_draft, _usage, ChangedToolbars, ChangedNotesAutoSave, ChangedButtons);
                if (result.Saved)
                    return true;
                Issues = result.Issues;
                SaveError = result.Error ?? "Fix the errors below before saving.";
                return false;
            default:
                return false;
        }
    }

    private void BrowseTortoise()
    {
        var path = _dialogs.PickExecutable("Select TortoiseProc.exe", TortoiseProcPath);
        if (path is not null)
            TortoiseProcPath = path;
    }

    private void DetectTortoise()
    {
        var path = _detectTortoise();
        if (path is not null)
            TortoiseProcPath = path;
        else
            SaveError = "TortoiseProc.exe was not found in the standard install locations. Use Browse to select it.";
    }
}

public sealed record TargetPreviewRow(string DisplayName, string Text, bool IsProblem);

public enum SettingsPage
{
    Svn,
    Git,
    Workspace,
    LegacyImport,
    Backups,
}

/// <summary>One entry of the Settings navigation, grouped under <see cref="Group"/> (REPOSITORY, DATA).</summary>
public sealed record SettingsPageItem(SettingsPage Page, string Title, string Group)
{
    public override string ToString() => Title;
}
