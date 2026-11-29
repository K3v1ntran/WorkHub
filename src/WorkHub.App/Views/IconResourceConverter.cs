using System.Globalization;
using System.Windows;
using System.Windows.Data;
using System.Windows.Media;

namespace WorkHub.App.Views;

/// <summary>
/// Phase 27: an icon key from the button catalogue (<c>Img.FolderAdd</c>, …) → that image from the app's icon dictionary, so the
/// Settings "Buttons" list shows the same icon as the toolbar button. No key (a text-only button) → no image.
/// </summary>
public sealed class IconResourceConverter : IValueConverter
{
    public object? Convert(object value, Type targetType, object parameter, CultureInfo culture) =>
        value is string key && key.Length > 0 ? Application.Current?.TryFindResource(key) as ImageSource : null;

    public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) =>
        throw new NotSupportedException();
}
