using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows.Data;
using System.Windows.Input;
using FlowRoute.Infrastructure;
using FlowRoute.Services;

namespace FlowRoute.ViewModels;

public sealed class LogsViewModel : ObservableObject
{
    private string _searchText = string.Empty;

    public LogsViewModel()
    {
        Logs = new ObservableCollection<string>();
        LogsView = CollectionViewSource.GetDefaultView(Logs);
        LogsView.Filter = FilterLogs;

        Logger.Instance.MessageWritten += (_, line) =>
        {
            System.Windows.Application.Current.Dispatcher.Invoke(() =>
            {
                Logs.Add(line);
                if (Logs.Count > 1000) Logs.RemoveAt(0);
            });
        };

        ClearCommand = new RelayCommand(() => Logs.Clear());
        CopyCommand = new RelayCommand(CopyLogs);
    }

    public ObservableCollection<string> Logs { get; }
    public ICollectionView LogsView { get; }

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                LogsView.Refresh();
            }
        }
    }

    public ICommand ClearCommand { get; }
    public ICommand CopyCommand { get; }

    private bool FilterLogs(object item)
    {
        if (string.IsNullOrWhiteSpace(SearchText)) return true;
        return item is string log && log.Contains(SearchText, StringComparison.OrdinalIgnoreCase);
    }

    private void CopyLogs()
    {
        var text = string.Join(Environment.NewLine, Logs);
        System.Windows.Clipboard.SetText(text);
    }
}