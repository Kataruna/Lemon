using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using Windows.Graphics;

namespace Lemon.App.Views;

public sealed partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
        ApplyBackdrop();

        ExtendsContentIntoTitleBar = true;
        SetTitleBar(AppTitleBar);
        AppWindow.SetIcon(Path.Combine(AppContext.BaseDirectory, "Assets", "Lemon.ico"));

        var scale = Native.GetDpiForWindow(Handle) / 96.0;
        AppWindow.Resize(new SizeInt32((int)(1040 * scale), (int)(700 * scale)));
        if (AppWindow.Presenter is OverlappedPresenter presenter)
        {
            presenter.PreferredMinimumWidth = (int)(760 * scale);
            presenter.PreferredMinimumHeight = (int)(480 * scale);
        }

        if (App.Settings.WelcomeShown)
            Nav.SelectedItem = Nav.MenuItems[0];
        else
            ShowWelcome();
        AppWindow.Closing += OnClosing;
        VisibilityChanged += (_, e) => (ContentFrame.Content as WelcomePage)?.OnWindowVisibilityChanged(e.Visible);
    }

    private bool _closeConfirmed;
    private bool _quitting;

    /// <summary>Raised when the close button hid the window to the tray instead of quitting.</summary>
    public event Action? HiddenToTray;

    public nint Handle => WinRT.Interop.WindowNative.GetWindowHandle(this);

    public bool IsShown => AppWindow.IsVisible;

    public bool IsInForeground => AppWindow.IsVisible && Native.GetForegroundWindow() == Handle;

    private void OnClosing(AppWindow sender, AppWindowClosingEventArgs args)
    {
        if (_closeConfirmed)
            return;
        args.Cancel = true;

        if (App.Settings.KeepRunningInTray && !_quitting)
        {
            // Conversions and the wheel carry on; the tray icon brings the window back.
            AppWindow.Hide();
            Sleep();
            HiddenToTray?.Invoke();
            return;
        }
        Quit();
    }

    /// <summary>Quits Lemon, asking first if conversions are still running.</summary>
    public async void Quit()
    {
        // Already asking: only one dialog can be open at a time.
        if (_quitting)
            return;
        _quitting = true;
        if (App.Queue.IsBusy)
        {
            try
            {
                BringToFront();
                // Started in the tray, the window was never shown, and the dialog needs its content to have loaded.
                var content = (FrameworkElement)Content;
                if (!content.IsLoaded)
                {
                    var loaded = new TaskCompletionSource();
                    content.Loaded += (_, _) => loaded.TrySetResult();
                    await loaded.Task.WaitAsync(TimeSpan.FromSeconds(5));
                }
                var dialog = new ContentDialog
                {
                    XamlRoot = content.XamlRoot,
                    Title = "Conversions are still running",
                    Content = "If you quit now, files that haven't finished converting won't be saved.",
                    PrimaryButtonText = "Stop and quit",
                    CloseButtonText = "Keep converting",
                    DefaultButton = ContentDialogButton.Close,
                };
                if (await dialog.ShowAsync() != ContentDialogResult.Primary)
                {
                    _quitting = false;
                    return;
                }
            }
            catch (Exception ex)
            {
                // Another dialog is open, say. Quit has to keep working afterwards, or only Task Manager would end Lemon.
                ErrorLog.Write("Asking before quitting", ex);
                _quitting = false;
                return;
            }
            await App.Queue.CancelAllAndWaitAsync();
        }
        _closeConfirmed = true;
        Close();
    }

    public void ShowConvertPage() => Nav.SelectedItem = Nav.MenuItems[0];

    public void ShowSettingsPage() => Nav.SelectedItem = Nav.SettingsItem;

    public void ShowWheelPage() => Nav.SelectedItem = Nav.MenuItems[2];

    /// <summary>The first-run guide. It isn't one of the tabs, so none is selected while it's up.</summary>
    public void ShowWelcome()
    {
        Nav.SelectedItem = null;
        ContentFrame.Navigate(typeof(WelcomePage), null, new SuppressNavigationTransitionInfo());
    }

    /// <summary>Shows the window (from the tray, minimized, or never shown yet) and focuses it.</summary>
    public void BringToFront()
    {
        if (AppWindow.Presenter is OverlappedPresenter { State: OverlappedPresenterState.Minimized } presenter)
            presenter.Restore();
        Wake();
        AppWindow.Show();
        Activate();
        Native.SetForegroundWindow(Handle);
    }

    /// <summary>
    /// Hidden in the tray (where Lemon may sit for days), the window lets go of what it only needs on screen: Mica's
    /// blurred copy of the wallpaper, and the page with its text, icons and lists, which all live in GPU memory.
    /// Called for a window that is already hidden; <see cref="Wake"/> undoes it.
    /// </summary>
    public void Sleep()
    {
        SystemBackdrop = null;
        // The first-run guide keeps its place: it's only up once, and starting it over would be annoying.
        if (ContentFrame.Content is WelcomePage or BlankPage)
            return;
        // A dialog still open (editing a command, say) belongs to the page; keep both rather than strand it.
        if (Content.XamlRoot is { } root && VisualTreeHelper.GetOpenPopupsForXamlRoot(root).Count > 0)
            return;
        ContentFrame.Navigate(typeof(BlankPage), null, new SuppressNavigationTransitionInfo());
        ContentFrame.BackStack.Clear();
        // The old page's objects (and the GPU surfaces they hold) are only freed once collected.
        App.TrimMemoryLater();
    }

    /// <summary>Puts back what <see cref="Sleep"/> let go, before the window is shown: the tab that was open.</summary>
    private void Wake()
    {
        ApplyBackdrop();
        if (ContentFrame.Content is not BlankPage)
            return;
        ContentFrame.Navigate(PageFor(Nav.SelectedItem == Nav.SettingsItem, Nav.SelectedItem), null, new SuppressNavigationTransitionInfo());
        ContentFrame.BackStack.Clear();
    }

    /// <summary>Mica behind the window, or a plain background in low-end mode (Mica keeps a blurred wallpaper texture).</summary>
    public void ApplyBackdrop()
    {
        if (App.Settings.LowEndMode)
            SystemBackdrop = null;
        else
            SystemBackdrop ??= new MicaBackdrop();
    }

    private static Type PageFor(bool settings, object? item) =>
        settings ? typeof(SettingsPage)
        : (item as NavigationViewItem)?.Tag switch
        {
            "presets" => typeof(PresetsPage),
            "wheel" => typeof(WheelSettingsPage),
            _ => typeof(ConvertPage),
        };

    private void OnNavigationChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
    {
        // Cleared for the welcome guide, which navigates by itself.
        if (args.SelectedItem is null && !args.IsSettingsSelected)
            return;
        var page = PageFor(args.IsSettingsSelected, args.SelectedItem);
        // Hidden in the tray: the page loads when the window is shown again (see Wake).
        if (ContentFrame.Content is BlankPage && !AppWindow.IsVisible)
            return;
        if (ContentFrame.CurrentSourcePageType != page)
            ContentFrame.Navigate(page, null, new SuppressNavigationTransitionInfo());
    }
}
