using System.Windows;
using System.Windows.Input;
using FlowRoute.Infrastructure;
using FlowRoute.Services;

namespace FlowRoute.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    private readonly LanguageService _languageService;
    private ObservableObject _currentViewModel;
    private string _currentPageKey = "Nav.Dashboard";

    private readonly DashboardViewModel _dashboardVm;
    private readonly StrategiesViewModel _strategiesVm;
    private readonly SplitTunnelViewModel _splitTunnelVm;
    private readonly DomainsViewModel _domainsVm;
    private readonly DiagnosticViewModel _diagnosticVm;
    private readonly SettingsViewModel _settingsVm;
    private readonly LogsViewModel _logsVm;

    public MainViewModel()
    {
        _languageService = LanguageService.Instance;

        _dashboardVm = new DashboardViewModel();
        _strategiesVm = new StrategiesViewModel();
        _splitTunnelVm = new SplitTunnelViewModel();
        _domainsVm = new DomainsViewModel();
        _diagnosticVm = new DiagnosticViewModel();
        _settingsVm = new SettingsViewModel();
        _logsVm = new LogsViewModel();

        _currentViewModel = _dashboardVm;

        NavigateCommand = new RelayCommand(param => Navigate(param as string));
        SwitchLanguageCommand = new RelayCommand(SwitchLanguage);
        MinimizeCommand = new RelayCommand(() => Application.Current.MainWindow.WindowState = WindowState.Minimized);
        MaximizeCommand = new RelayCommand(ToggleMaximize);
        CloseCommand = new RelayCommand(() => Application.Current.Shutdown());
    }

    public ObservableObject CurrentViewModel
    {
        get => _currentViewModel;
        set => SetProperty(ref _currentViewModel, value);
    }

    public string CurrentPageKey
    {
        get => _currentPageKey;
        set => SetProperty(ref _currentPageKey, value);
    }

    public ICommand NavigateCommand { get; }
    public ICommand SwitchLanguageCommand { get; }
    public ICommand MinimizeCommand { get; }
    public ICommand MaximizeCommand { get; }
    public ICommand CloseCommand { get; }

    private void Navigate(string? pageKey)
    {
        if (string.IsNullOrEmpty(pageKey)) return;
        CurrentPageKey = pageKey;

        CurrentViewModel = pageKey switch
        {
            "Nav.Dashboard" => _dashboardVm,
            "Nav.Strategies" => _strategiesVm,
            "Nav.SplitTunnel" => _splitTunnelVm,
            "Nav.Domains" => _domainsVm,
            "Nav.Diagnostic" => _diagnosticVm,
            "Nav.Settings" => _settingsVm,
            "Nav.Logs" => _logsVm,
            _ => _dashboardVm
        };
    }

    private void SwitchLanguage()
    {
        var newLang = _languageService.CurrentLanguage == "ru" ? "en" : "ru";
        _languageService.ApplyLanguage(newLang);
    }

    private void ToggleMaximize()
    {
        var window = Application.Current.MainWindow;
        window.WindowState = window.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
    }
}