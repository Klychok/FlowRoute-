using System.Collections.ObjectModel;
using System.Windows.Input;
using FlowRoute.Infrastructure;
using FlowRoute.Models;

namespace FlowRoute.ViewModels;

public sealed class SplitTunnelViewModel : ObservableObject
{
    public ObservableCollection<ProcessModel> TunneledApps { get; }
    public ObservableCollection<ProcessModel> ExcludedApps { get; }

    public ICommand AddPresetCommand { get; }
    public ICommand RemoveCommand { get; }

    public SplitTunnelViewModel()
    {
        TunneledApps = new ObservableCollection<ProcessModel>
        {
            new() { Name = "Discord.exe", Path = @"C:\Users\AppData\Local\Discord\app\Discord.exe" },
            new() { Name = "chrome.exe", Path = @"C:\Program Files\Google\Chrome\Application\chrome.exe" }
        };

        ExcludedApps = new ObservableCollection<ProcessModel>
        {
            new() { Name = "cs2.exe", Path = @"D:\SteamLibrary\steamapps\common\Counter-Strike Global Offensive\game\bin\win64\cs2.exe" }
        };

        AddPresetCommand = new RelayCommand(AddPreset);
        RemoveCommand = new RelayCommand(param => RemoveApp(param as ProcessModel));
    }

    private void AddPreset()
    {
        TunneledApps.Add(new ProcessModel { Name = "firefox.exe", Path = @"C:\Program Files\Mozilla Firefox\firefox.exe" });
    }

    private void RemoveApp(ProcessModel? app)
    {
        if (app == null) return;
        if (TunneledApps.Contains(app)) TunneledApps.Remove(app);
        if (ExcludedApps.Contains(app)) ExcludedApps.Remove(app);
    }
}