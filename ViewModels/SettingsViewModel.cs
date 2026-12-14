using FlowRoute.Infrastructure;

namespace FlowRoute.ViewModels;

public sealed class SettingsViewModel : ObservableObject
{
    private bool _autoStart;
    public bool AutoStart
    {
        get => _autoStart;
        set => SetProperty(ref _autoStart, value);
    }
}