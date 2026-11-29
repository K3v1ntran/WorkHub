using WorkHub.Core.Settings;
using WorkHub.Presentation.Mvvm;

namespace WorkHub.Presentation.ViewModels;

/// <summary>
/// Phase 27 (proposal §3.3): one checkbox of a toolbar's "Buttons" list on Settings → Workspace. A draft value: nothing is
/// saved until Save, Cancel discards it. <see cref="IsEnabled"/> follows the toolbar's switch in the dialog; a disabled
/// checkbox keeps its value.
/// </summary>
public sealed class ToolbarButtonOption : ObservableObject
{
    private readonly Action _changed;
    private bool _isShown;
    private bool _isEnabled;

    internal ToolbarButtonOption(WorkspaceToolbarButton button, bool openedShown, bool isEnabled, Action changed)
    {
        Button = button;
        OpenedShown = _isShown = openedShown;
        _isEnabled = isEnabled;
        _changed = changed;
    }

    public WorkspaceToolbarButton Button { get; }

    public string Id => Button.Id;

    public string Label => Button.Label;

    /// <summary>"Show Rename on the tree toolbar" — the checkbox's accessible name.</summary>
    public string AutomationName => $"Show {Button.Label} on the {(Button.Toolbar == WorkspaceToolbar.Tree ? "tree" : "content")} toolbar";

    /// <summary>The value when the dialog opened: the baseline that decides whether the user changed this button.</summary>
    public bool OpenedShown { get; }

    /// <summary>The draft value (saved with Save).</summary>
    public bool IsShown
    {
        get => _isShown;
        set
        {
            if (SetProperty(ref _isShown, value))
                _changed();
        }
    }

    /// <summary>False while the toolbar's own switch is off in the dialog (the value is kept, not changed).</summary>
    public bool IsEnabled
    {
        get => _isEnabled;
        internal set => SetProperty(ref _isEnabled, value);
    }

    internal bool IsChanged => _isShown != OpenedShown;
}
