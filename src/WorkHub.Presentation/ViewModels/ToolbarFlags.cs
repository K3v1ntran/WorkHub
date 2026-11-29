using System.ComponentModel;

namespace WorkHub.Presentation.ViewModels;

/// <summary>
/// Phase 27: a read-only set of named flags for XAML (<c>{Binding TreeButtonVisible[rename]}</c>). The value is computed on
/// every read; <see cref="Refresh"/> tells bindings that every entry may have changed.
/// </summary>
public sealed class ToolbarFlags(Func<string, bool> read) : INotifyPropertyChanged
{
    /// <summary>The indexer's change notification name, as WPF expects it (<c>Binding.IndexerName</c>).</summary>
    public const string IndexerName = "Item[]";

    public event PropertyChangedEventHandler? PropertyChanged;

    public bool this[string key] => read(key);

    public void Refresh() => PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(IndexerName));
}
