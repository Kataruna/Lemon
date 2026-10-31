using Microsoft.UI.Xaml.Controls;

namespace Lemon.App.Views;

/// <summary>
/// What the main window shows while it's hidden in the tray, so the real page (and the GPU memory behind its text,
/// icons and lists) is let go. <see cref="MainWindow"/> puts the real page back before the window is shown again.
/// </summary>
public sealed partial class BlankPage : Page
{
    public BlankPage() => InitializeComponent();
}
