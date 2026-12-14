using System;
using FlowRoute.Infrastructure;

namespace FlowRoute.ViewModels;

public sealed class DomainsViewModel : ObservableObject
{
    private string _hostList = "youtube.com\ndiscord.com\ncloudflare.com";
    private string _excludeList = "192.168.0.0/16\n10.0.0.0/8";

    public string HostList
    {
        get => _hostList;
        set
        {
            if (SetProperty(ref _hostList, value))
            {
                OnPropertyChanged(nameof(HostListCount));
            }
        }
    }

    public string ExcludeList
    {
        get => _excludeList;
        set
        {
            if (SetProperty(ref _excludeList, value))
            {
                OnPropertyChanged(nameof(ExcludeListCount));
            }
        }
    }

    public int HostListCount => HostList.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length;
    public int ExcludeListCount => ExcludeList.Split('\n', StringSplitOptions.RemoveEmptyEntries).Length;
}