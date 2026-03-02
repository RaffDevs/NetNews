using System;
using CommunityToolkit.Mvvm.ComponentModel;

namespace NetNews.ViewModels;

public partial class BaseViewModel : ObservableObject
{
    public INavigationService NavigationService { get; init;}

    public BaseViewModel(INavigationService navigationService)
    {
        NavigationService = navigationService;
    }
}
