using WorkHub.Core.Settings;

namespace WorkHub.Presentation.ViewModels;

/// <summary>
/// Phase 27 (proposal §2.2, §3.3): one group of a toolbar's "Buttons" list on Settings → Workspace — its heading and its draft
/// checkboxes in toolbar order. The options are the same instances as the flat <see cref="SettingsViewModel.TreeButtons"/> /
/// <see cref="SettingsViewModel.ContentButtons"/> lists, so grouping changes nothing about saving.
/// </summary>
public sealed class ToolbarButtonGroup(string group, IReadOnlyList<ToolbarButtonOption> options)
{
    /// <summary>The catalogue group id (<see cref="WorkspaceToolbarButtons.TreeCreate"/>, …).</summary>
    public string Group { get; } = group;

    /// <summary>The heading shown above the group's checkboxes.</summary>
    public string Title { get; } = WorkspaceToolbarButtons.GroupTitle(group);

    public IReadOnlyList<ToolbarButtonOption> Options { get; } = options;

    /// <summary>The groups of <paramref name="toolbar"/> in toolbar order, built from that toolbar's options.</summary>
    internal static IReadOnlyList<ToolbarButtonGroup> For(WorkspaceToolbar toolbar, IReadOnlyList<ToolbarButtonOption> options) =>
        WorkspaceToolbarButtons.GroupsOf(toolbar)
            .Select(g => new ToolbarButtonGroup(g, options.Where(o => o.Button.Group == g).ToList()))
            .ToList();
}
