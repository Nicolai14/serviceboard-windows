using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace DashboardFlowWin;

public partial class MainWindow : Window
{
    private readonly AppSettings _settings = AppSettings.Load();
    private RouteInfo _currentRoute = Catalog.Routes[0];
    private bool _webReady;
    private bool _initializing = true;

    public MainWindow()
    {
        InitializeComponent();

        RouteList.ItemsSource = Catalog.Routes;
        FlowStepsItems.ItemsSource = Catalog.FlowSteps;
        EnvCombo.ItemsSource = Catalog.Environments;

        // Gespeicherte Umgebung wiederherstellen (Default: Production).
        EnvCombo.SelectedValue = _settings.BaseUrl;
        if (EnvCombo.SelectedItem is null)
            EnvCombo.SelectedIndex = 0;

        RouteList.SelectedIndex = 0; // Flow Map
        UpdateEnvDisplay();

        Loaded += MainWindow_Loaded;
    }

    private string BaseUrl => (EnvCombo.SelectedValue as string) ?? AppConfig.ProductionBaseUrl;

    private async void MainWindow_Loaded(object sender, RoutedEventArgs e)
    {
        try
        {
            await Web.EnsureCoreWebView2Async();
            _webReady = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "WebView2 could not be initialized. Please install the WebView2 Runtime.\n\n" + ex.Message,
                "DashboardFlow", MessageBoxButton.OK, MessageBoxImage.Warning);
        }
        finally
        {
            _initializing = false;
            UpdateView();
        }
    }

    private void RouteList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (RouteList.SelectedItem is RouteInfo route)
        {
            _currentRoute = route;
            if (!_initializing)
                UpdateView();
        }
    }

    private void EnvCombo_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        UpdateEnvDisplay();
        if (_initializing)
            return;

        _settings.BaseUrl = BaseUrl;
        _settings.Save();
        UpdateView();
    }

    /// <summary>Zeigt Flow Map oder WebView und navigiert ggf. zur passenden Route.</summary>
    private void UpdateView()
    {
        var isFlowMap = _currentRoute.Route == DashboardRoute.FlowMap;
        FlowMapScroll.Visibility = isFlowMap ? Visibility.Visible : Visibility.Collapsed;
        Web.Visibility = isFlowMap ? Visibility.Collapsed : Visibility.Visible;

        if (!isFlowMap && _webReady)
            Web.Source = new Uri(TargetUrl(_currentRoute));
    }

    private string TargetUrl(RouteInfo route)
    {
        var baseUrl = BaseUrl.TrimEnd('/');
        return baseUrl + route.Path;
    }

    private void UpdateEnvDisplay()
    {
        var url = BaseUrl;
        EnvLabel.Text = url.Contains("127.0.0.1") ? "Local instance" : "Production instance";
        EnvUrl.Text = url;
    }

    private void Back_Click(object sender, RoutedEventArgs e)
    {
        if (_webReady && Web.CanGoBack) Web.GoBack();
    }

    private void Forward_Click(object sender, RoutedEventArgs e)
    {
        if (_webReady && Web.CanGoForward) Web.GoForward();
    }

    private void Reload_Click(object sender, RoutedEventArgs e)
    {
        if (_webReady) Web.Reload();
    }

    private void OpenDashboard_Click(object sender, RoutedEventArgs e)
    {
        RouteList.SelectedItem = Catalog.Routes.First(r => r.Route == DashboardRoute.Dashboard);
    }

    private void OpenInBrowser_Click(object sender, RoutedEventArgs e)
    {
        var url = TargetUrl(_currentRoute);
        Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
    }
}
