namespace WorkHub.Core.Settings;

/// <summary>Phase 27: one customizable button of the tree or content toolbar (proposal §2.2).</summary>
/// <param name="Id">The settings key under <c>ui.workspace.treeButtons</c> / <c>contentButtons</c> (camelCase).</param>
/// <param name="Label">The button's accessible name in the main window; also the Settings checkbox label.</param>
/// <param name="Group">The group the button belongs to (content separators are drawn between visible groups).</param>
/// <param name="Icon">
/// The key of the button's icon in the app's icon dictionary (<c>Img.*</c>), the same image the toolbar button shows; null for a
/// button that shows text only. The Settings list draws it next to the checkbox.
/// </param>
public sealed record WorkspaceToolbarButton(WorkspaceToolbar Toolbar, string Id, string Label, string Group, string? Icon);

/// <summary>
/// Phase 27 (proposal Revision 2, Q1(a)): the catalogue of the buttons that can be shown or hidden one by one — the nine tree
/// toolbar buttons (left) and the fourteen content toolbar buttons (right), in toolbar order. The selection strip, the Owner and
/// the Repository toolbars are not customizable.
/// </summary>
public static class WorkspaceToolbarButtons
{
    public const string TreeCreate = "create";
    public const string TreeEdit = "edit";
    public const string TreeProjectLifecycle = "projectLifecycle";
    public const string TreeFolderLifecycle = "folderLifecycle";

    public const string ContentNavigate = "navigate";
    public const string ContentItem = "item";
    public const string ContentCheck = "check";
    public const string ContentTrash = "trash";

    public static IReadOnlyList<WorkspaceToolbarButton> Tree { get; } =
    [
        new(WorkspaceToolbar.Tree, "newFolder", "New Folder", TreeCreate, "Img.FolderAdd"),
        new(WorkspaceToolbar.Tree, "newProject", "New Project", TreeCreate, "Img.ProjectAdd"),
        new(WorkspaceToolbar.Tree, "rename", "Rename", TreeEdit, "Img.Rename"),
        new(WorkspaceToolbar.Tree, "moveTo", "Move to", TreeEdit, "Img.Move"),
        new(WorkspaceToolbar.Tree, "archiveProject", "Archive project", TreeProjectLifecycle, "Img.Archive"),
        new(WorkspaceToolbar.Tree, "trashProject", "Move project to Trash", TreeProjectLifecycle, "Img.Trash"),
        new(WorkspaceToolbar.Tree, "archiveFolder", "Archive folder", TreeFolderLifecycle, "Img.Archive"),
        new(WorkspaceToolbar.Tree, "trashFolder", "Move folder to Trash", TreeFolderLifecycle, "Img.Trash"),
        new(WorkspaceToolbar.Tree, "removeFolder", "Remove empty folder", TreeFolderLifecycle, "Img.FolderRemove"),
    ];

    public static IReadOnlyList<WorkspaceToolbarButton> Content { get; } =
    [
        new(WorkspaceToolbar.Content, "up", "Up one level", ContentNavigate, "Img.Up"),
        new(WorkspaceToolbar.Content, "newFolder", "New content folder", ContentNavigate, "Img.FolderAdd"),
        new(WorkspaceToolbar.Content, "newLink", "New link", ContentNavigate, "Img.LinkAdd"),
        new(WorkspaceToolbar.Content, "newNote", "New note", ContentNavigate, "Img.NoteAdd"),
        new(WorkspaceToolbar.Content, "open", "Open", ContentItem, "Img.Open"),
        new(WorkspaceToolbar.Content, "edit", "Edit content item", ContentItem, "Img.Edit"),
        new(WorkspaceToolbar.Content, "move", "Move content item", ContentItem, "Img.Move"),
        new(WorkspaceToolbar.Content, "copyToProject", "Copy to another project", ContentItem, null),
        new(WorkspaceToolbar.Content, "moveToProject", "Move to another project", ContentItem, null),
        new(WorkspaceToolbar.Content, "moveToTrash", "Move to Trash", ContentItem, "Img.Trash"),
        new(WorkspaceToolbar.Content, "check", "Check link", ContentCheck, "Img.Check"),
        new(WorkspaceToolbar.Content, "checkAll", "Check all links", ContentCheck, "Img.CheckAll"),
        new(WorkspaceToolbar.Content, "stopChecking", "Stop checking", ContentCheck, "Img.Stop"),
        new(WorkspaceToolbar.Content, "openTrash", "Open Trash", ContentTrash, null),
    ];

    /// <summary>The tree toolbar's groups in order (no separators on the tree toolbar; the Settings list is grouped by them).</summary>
    public static IReadOnlyList<string> TreeGroups { get; } = [TreeCreate, TreeEdit, TreeProjectLifecycle, TreeFolderLifecycle];

    /// <summary>The groups of <paramref name="toolbar"/> in toolbar order.</summary>
    public static IReadOnlyList<string> GroupsOf(WorkspaceToolbar toolbar) => toolbar switch
    {
        WorkspaceToolbar.Tree => TreeGroups,
        WorkspaceToolbar.Content => ContentGroups,
        _ => throw new ArgumentOutOfRangeException(nameof(toolbar), toolbar, "Only the tree and content toolbars have customizable buttons."),
    };

    /// <summary>The heading of a group in the Settings lists (proposal §2.2).</summary>
    public static string GroupTitle(string group) => group switch
    {
        TreeCreate => "Create",
        TreeEdit => "Edit",
        TreeProjectLifecycle => "Project lifecycle",
        TreeFolderLifecycle => "Folder lifecycle",
        ContentNavigate => "Navigate and create",
        ContentItem => "Item",
        ContentCheck => "Check",
        ContentTrash => "Trash",
        _ => throw new ArgumentOutOfRangeException(nameof(group), group, "Unknown toolbar group."),
    };

    /// <summary>The content toolbar's groups in order (separators are drawn between consecutive visible groups).</summary>
    public static IReadOnlyList<string> ContentGroups { get; } = [ContentNavigate, ContentItem, ContentCheck, ContentTrash];

    /// <summary>The buttons of <paramref name="toolbar"/> (only the tree and content toolbars have customizable buttons).</summary>
    public static IReadOnlyList<WorkspaceToolbarButton> For(WorkspaceToolbar toolbar) => toolbar switch
    {
        WorkspaceToolbar.Tree => Tree,
        WorkspaceToolbar.Content => Content,
        _ => throw new ArgumentOutOfRangeException(nameof(toolbar), toolbar, "Only the tree and content toolbars have customizable buttons."),
    };

    /// <summary>The catalogue entry for <paramref name="id"/> (case-insensitive), or null when this build does not know it.</summary>
    public static WorkspaceToolbarButton? Find(WorkspaceToolbar toolbar, string? id) =>
        id is null ? null : For(toolbar).FirstOrDefault(b => string.Equals(b.Id, id, StringComparison.OrdinalIgnoreCase));
}

/// <summary>
/// Phase 27 (proposal §3.4, §3.4.1): what the saved preferences mean on screen. Pure functions of <see cref="WorkspaceUiSettings"/>
/// so the view model, the tests and the contract agree on one rule (Q4(a), Q5(a)).
/// </summary>
public static class WorkspaceToolbarLayout
{
    /// <summary>The toolbar is drawn: its switch is on and at least one of its buttons is not hidden.</summary>
    public static bool IsToolbarVisible(WorkspaceUiSettings settings, WorkspaceToolbar toolbar) =>
        settings.IsShown(toolbar) && WorkspaceToolbarButtons.For(toolbar).Any(b => settings.IsButtonShown(toolbar, b.Id));

    /// <summary>
    /// That toolbar's compact More (⋯) is shown: the switch is off, or at least one of its buttons is hidden (which includes
    /// "every button hidden"). Where the area itself is not shown (no Project, project Trash open) the view hides it as well.
    /// </summary>
    public static bool IsMoreVisible(WorkspaceUiSettings settings, WorkspaceToolbar toolbar) =>
        !settings.IsShown(toolbar) || WorkspaceToolbarButtons.For(toolbar).Any(b => !settings.IsButtonShown(toolbar, b.Id));

    /// <summary>
    /// Review fix (tree toolbar): the More (⋯) at the <b>end of the toolbar</b>, after the remaining buttons — the toolbar is drawn
    /// and at least one of its buttons is hidden. Never together with <see cref="IsCollapsedMoreVisible"/>.
    /// </summary>
    public static bool IsInlineMoreVisible(WorkspaceUiSettings settings, WorkspaceToolbar toolbar) =>
        IsToolbarVisible(settings, toolbar) && WorkspaceToolbarButtons.For(toolbar).Any(b => !settings.IsButtonShown(toolbar, b.Id));

    /// <summary>
    /// Review fix (tree toolbar): the compact More (⋯) that stands in for a collapsed toolbar (beside search) — the switch is off or
    /// every button is hidden. Never together with <see cref="IsInlineMoreVisible"/>; together they cover exactly
    /// <see cref="IsMoreVisible"/>.
    /// </summary>
    public static bool IsCollapsedMoreVisible(WorkspaceUiSettings settings, WorkspaceToolbar toolbar) => !IsToolbarVisible(settings, toolbar);

    /// <summary>A content group has at least one visible button.</summary>
    public static bool IsContentGroupVisible(WorkspaceUiSettings settings, string group) =>
        WorkspaceToolbarButtons.Content.Any(b => b.Group == group && settings.IsButtonShown(WorkspaceToolbar.Content, b.Id));

    /// <summary>
    /// Rule 2 (§3.4): the separator drawn just before <paramref name="group"/> is visible when that group is visible and an
    /// earlier group is visible. This gives exactly one separator between each pair of consecutive visible groups (an empty
    /// group in between is skipped), none at the start or end, and none when only one group is left. The first group has no
    /// separator before it.
    /// </summary>
    public static bool IsContentSeparatorBeforeVisible(WorkspaceUiSettings settings, string group)
    {
        var index = IndexOf(group);
        if (index <= 0 || !IsContentGroupVisible(settings, group))
            return false;
        for (var i = 0; i < index; i++)
        {
            if (IsContentGroupVisible(settings, WorkspaceToolbarButtons.ContentGroups[i]))
                return true;
        }
        return false;
    }

    private static int IndexOf(string group)
    {
        for (var i = 0; i < WorkspaceToolbarButtons.ContentGroups.Count; i++)
        {
            if (WorkspaceToolbarButtons.ContentGroups[i] == group)
                return i;
        }
        throw new ArgumentOutOfRangeException(nameof(group), group, "Unknown content toolbar group.");
    }
}

/// <summary>One button preference: which toolbar and which catalogue id.</summary>
public readonly record struct WorkspaceButtonKey(WorkspaceToolbar Toolbar, string Id);

/// <summary>
/// Phase 27 (§3.5): the button preferences to save. Only these pairs are written
/// (<c>ui.workspace.treeButtons.&lt;id&gt;</c> / <c>contentButtons.&lt;id&gt;</c>); every other member keeps its on-disk value.
/// Ids that are not in the catalogue are refused here, before any lock is taken (a programming error).
/// </summary>
public sealed record WorkspaceButtonChanges
{
    private readonly Dictionary<WorkspaceButtonKey, bool> _changes = [];

    public WorkspaceButtonChanges(IEnumerable<KeyValuePair<WorkspaceButtonKey, bool>> changes)
    {
        ArgumentNullException.ThrowIfNull(changes);
        foreach (var (key, show) in changes)
        {
            var button = (key.Toolbar is WorkspaceToolbar.Tree or WorkspaceToolbar.Content ? WorkspaceToolbarButtons.Find(key.Toolbar, key.Id) : null)
                ?? throw new ArgumentException($"'{key.Id}' is not a customizable {key.Toolbar} toolbar button.", nameof(changes));
            _changes[new WorkspaceButtonKey(button.Toolbar, button.Id)] = show; // the catalogue spelling
        }
    }

    public static WorkspaceButtonChanges Empty { get; } = new([]);

    public static WorkspaceButtonChanges For(WorkspaceToolbar toolbar, string id, bool show) =>
        new([new KeyValuePair<WorkspaceButtonKey, bool>(new WorkspaceButtonKey(toolbar, id), show)]);

    /// <summary>The pairs to write, keyed by toolbar and catalogue id.</summary>
    public IReadOnlyDictionary<WorkspaceButtonKey, bool> Changes => _changes;

    public bool IsEmpty => _changes.Count == 0;

    public bool Equals(WorkspaceButtonChanges? other) =>
        other is not null && other._changes.Count == _changes.Count
        && _changes.All(p => other._changes.TryGetValue(p.Key, out var v) && v == p.Value);

    public override int GetHashCode() => _changes.Count;
}
